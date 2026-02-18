using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IceBerg_LED_Effects
{
    public partial class DualCirclePulse : UserControl
    {
        private Color? pulseColor = null;
        private Color? backgroundColor = null;

        public DualCirclePulse()
        {
            InitializeComponent();
        }

        private void pulseColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = pulseColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                pulseColor_pictureBox.BackColor = pulseColor_colorDialog.Color;
                pulseColor = pulseColor_colorDialog.Color;
            }
        }

        private void backgroundColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = backgroundColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                backgroundColor_pictureBox.BackColor = backgroundColor_colorDialog.Color;
                backgroundColor = backgroundColor_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\DualCirclePulse-Effect\";
                string outputVideo = GetOutputVideoPath();

                ResetProgressBar("Deleting old frames...");
                await DeleteOldFramesAsync(outputPath);

                ResetProgressBar("Generating frames...");
                await GenerateFramesAsync(outputPath);

                ResetProgressBar("Generating video...");
                await GenerateVideoAsync(outputPath, outputVideo);

                lblStatus.Text = "Video generation complete!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetOutputVideoPath()
        {
            string basePath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\";

            if (pulseColor.HasValue && backgroundColor.HasValue)
            {
                string videoName = $"{pulseColor.Value.ToKnownColor()}DualCirclePulseOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "DualCirclePulse.mp4");
        }

        private void ResetProgressBar(string message)
        {
            progressBar1.Value = 0;
            lblStatus.Text = message;
        }

        private async Task DeleteOldFramesAsync(string outputPath)
        {
            ImageDeleter imageDeleter = new ImageDeleter();
            var progress = new Progress<int>(value => UpdateProgress(value, "Deleting old frames..."));
            await imageDeleter.DeleteAllImagesAsync(outputPath, progress);
        }

        private void UpdateProgress(int value, string message)
        {
            progressBar1.Value = value;
            lblStatus.Text = $"{message} {value}%";
        }

        private async Task GenerateVideoAsync(string outputPath, string outputVideo)
        {
            int frameRate = 30;
            GenerateVideoFromFrames videoGenerator = new GenerateVideoFromFrames();
            var progress = new Progress<int>(value => UpdateProgress(value, "Generating video..."));
            await videoGenerator.RunFFmpegCommandAsync(outputPath, outputVideo, frameRate, progress);
        }

        private async Task GenerateFramesAsync(string outputPath)
        {
            int numStrings = int.Parse(width_textBox.Text);
            int ledsPerString = int.Parse(height_textBox.Text);
            int totalFrames = int.Parse(frameCount_textBox.Text);
            int ringWidth = int.Parse(ringWidth_textBox.Text);
            float speed = float.Parse(speed_textBox.Text);
            int pauseFrames = int.Parse(pause_textBox.Text);

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            SKColor skBgColor = new SKColor(
                backgroundColor_pictureBox.BackColor.R,
                backgroundColor_pictureBox.BackColor.G,
                backgroundColor_pictureBox.BackColor.B
            );

            SKColor skPulseColor = new SKColor(
                pulseColor_pictureBox.BackColor.R,
                pulseColor_pictureBox.BackColor.G,
                pulseColor_pictureBox.BackColor.B
            );

            // Centers of the two halves
            float centerX = numStrings / 2f;
            float topCenterY = ledsPerString / 4f;
            float bottomCenterY = 3f * ledsPerString / 4f;

            // Max radius: distance from center of a half to the farthest corner within its half
            float halfHeight = ledsPerString / 2f;
            float maxDy = MathF.Max(topCenterY, halfHeight - topCenterY);
            float maxRadius = MathF.Sqrt(centerX * centerX + maxDy * maxDy) + ringWidth;

            // Frames for one expansion cycle
            int animFrames = (int)(maxRadius / speed) + 1;
            int framesPerCycle = animFrames + pauseFrames;

            Directory.CreateDirectory(outputPath);

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating dual circle pulse..."));

            await Task.Run(() =>
            {
                var paint = new SKPaint { IsAntialias = false };

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    canvas.Clear(skBgColor);

                    int cycleFrame = frame % framesPerCycle;

                    // During pause, just background
                    if (cycleFrame >= animFrames)
                    {
                        string blankPath = Path.Combine(outputPath, $"frame_{frame:D4}.png");
                        using var blankImage = SKImage.FromBitmap(bitmap);
                        using var blankData = blankImage.Encode(SKEncodedImageFormat.Png, 100);
                        File.WriteAllBytes(blankPath, blankData.ToArray());

                        int blankProgress = (int)(((double)(frame + 1) / totalFrames) * 100);
                        progress.Report(blankProgress);
                        continue;
                    }

                    float currentRadius = cycleFrame * speed;

                    int halfRow = ledsPerString / 2;

                    for (int col = 0; col < numStrings; col++)
                    {
                        for (int row = 0; row < ledsPerString; row++)
                        {
                            // Distance from top half center
                            float dxTop = col - centerX;
                            float dyTop = row - topCenterY;
                            float distTop = MathF.Sqrt(dxTop * dxTop + dyTop * dyTop);

                            // Distance from bottom half center
                            float dxBot = col - centerX;
                            float dyBot = row - bottomCenterY;
                            float distBot = MathF.Sqrt(dxBot * dxBot + dyBot * dyBot);

                            // Each ring is clamped to its own half
                            bool inTopRing = row < halfRow && distTop >= currentRadius && distTop < currentRadius + ringWidth;
                            bool inBottomRing = row >= halfRow && distBot >= currentRadius && distBot < currentRadius + ringWidth;

                            if (inTopRing || inBottomRing)
                            {
                                paint.Color = skPulseColor;
                                canvas.DrawRect(col * ledSize, row * ledSize, ledSize, ledSize, paint);
                            }
                        }
                    }

                    string filePath = Path.Combine(outputPath, $"frame_{frame:D4}.png");
                    using var image = SKImage.FromBitmap(bitmap);
                    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                    File.WriteAllBytes(filePath, data.ToArray());

                    int progressPercentage = (int)(((double)(frame + 1) / totalFrames) * 100);
                    progress.Report(progressPercentage);
                }

                paint.Dispose();
            });
        }
    }
}
