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
    public partial class ChampagneSparks : UserControl
    {
        private Color? backgroundColor = null;
        private Color? sparkleColor = null;

        public ChampagneSparks()
        {
            InitializeComponent();
        }

        private void background_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = background_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                background_pictureBox.BackColor = background_colorDialog.Color;
                backgroundColor = background_colorDialog.Color;
            }
        }

        private void sparkleColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = sparkleColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                sparkleColor_pictureBox.BackColor = sparkleColor_colorDialog.Color;
                sparkleColor = sparkleColor_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\ChampagneSparks-Effect\";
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

            if (backgroundColor.HasValue && sparkleColor.HasValue)
            {
                string videoName = $"{sparkleColor.Value.ToKnownColor()}SparksOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "ChampagneSparks.mp4");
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
            int sparksPerFrame = int.Parse(sparkleCount_textBox.Text);
            float decayRate = float.Parse(decayRate_textBox.Text);

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;
            int totalLeds = numStrings * ledsPerString;

            SKColor bgColor = new SKColor(
                background_pictureBox.BackColor.R,
                background_pictureBox.BackColor.G,
                background_pictureBox.BackColor.B,
                background_pictureBox.BackColor.A
            );

            SKColor sColor = new SKColor(
                sparkleColor_pictureBox.BackColor.R,
                sparkleColor_pictureBox.BackColor.G,
                sparkleColor_pictureBox.BackColor.B,
                sparkleColor_pictureBox.BackColor.A
            );

            Directory.CreateDirectory(outputPath);

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating champagne sparks..."));

            await Task.Run(() =>
            {
                var paint = new SKPaint { IsAntialias = false };
                var random = new Random();

                // Persistent state array: 0.0 = off, 1.0 = full sparkle
                float[] pixelSparkleState = new float[totalLeds];

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    // Step A: Ignite new sparkles at random positions
                    for (int s = 0; s < sparksPerFrame; s++)
                    {
                        int idx = random.Next(totalLeds);
                        pixelSparkleState[idx] = 1.0f;
                    }

                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    canvas.Clear(bgColor);

                    // Step B & C: Render each pixel, then decay
                    for (int col = 0; col < numStrings; col++)
                    {
                        for (int row = 0; row < ledsPerString; row++)
                        {
                            int idx = col * ledsPerString + row;
                            float state = pixelSparkleState[idx];

                            // Step C: Color mixing — lerp between background and sparkle color
                            byte r = (byte)(bgColor.Red + state * (sColor.Red - bgColor.Red));
                            byte g = (byte)(bgColor.Green + state * (sColor.Green - bgColor.Green));
                            byte b = (byte)(bgColor.Blue + state * (sColor.Blue - bgColor.Blue));

                            paint.Color = new SKColor(r, g, b);
                            canvas.DrawRect(col * ledSize, row * ledSize, ledSize, ledSize, paint);

                            // Step B: Decay after rendering
                            pixelSparkleState[idx] = MathF.Max(0.0f, state - decayRate);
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
