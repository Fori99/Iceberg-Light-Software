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
    public partial class SplitSpread : UserControl
    {
        private Color? effectColor = null;
        private Color? backgroundColor = null;

        public SplitSpread()
        {
            InitializeComponent();
        }

        private void effectColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = effectColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                effectColor_pictureBox.BackColor = effectColor_colorDialog.Color;
                effectColor = effectColor_colorDialog.Color;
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
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\SplitSpread-Effect\";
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

            if (effectColor.HasValue && backgroundColor.HasValue)
            {
                string videoName = $"{effectColor.Value.ToKnownColor()}SplitSpreadOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "SplitSpread.mp4");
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
            int stripHeight = int.Parse(stripHeight_textBox.Text);
            int speed = int.Parse(speed_textBox.Text);
            int pauseFrames = int.Parse(pause_textBox.Text);

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            SKColor skBgColor = new SKColor(
                backgroundColor_pictureBox.BackColor.R,
                backgroundColor_pictureBox.BackColor.G,
                backgroundColor_pictureBox.BackColor.B,
                backgroundColor_pictureBox.BackColor.A
            );

            SKColor skEffectColor = new SKColor(
                effectColor_pictureBox.BackColor.R,
                effectColor_pictureBox.BackColor.G,
                effectColor_pictureBox.BackColor.B,
                effectColor_pictureBox.BackColor.A
            );

            Directory.CreateDirectory(outputPath);

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating split spread..."));

            await Task.Run(() =>
            {
                var paint = new SKPaint { IsAntialias = false };

                int middleRow = ledsPerString / 2;

                // Frames needed for a strip to travel from center to fully off the edge
                int animFrames = (middleRow + stripHeight + speed - 1) / speed + 1;
                int framesPerCycle = animFrames + pauseFrames;

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    canvas.Clear(skBgColor);

                    // Wrap frame within cycle so the effect repeats
                    int cycleFrame = frame % framesPerCycle;

                    // During pause frames, just show background
                    if (cycleFrame >= animFrames)
                    {
                        // Save blank frame and continue
                        string blankPath = Path.Combine(outputPath, $"frame_{frame:D4}.png");
                        using var blankImage = SKImage.FromBitmap(bitmap);
                        using var blankData = blankImage.Encode(SKEncodedImageFormat.Png, 100);
                        File.WriteAllBytes(blankPath, blankData.ToArray());

                        int blankProgress = (int)(((double)(frame + 1) / totalFrames) * 100);
                        progress.Report(blankProgress);
                        continue;
                    }

                    int offset = cycleFrame * speed;

                    // Upper strip: starts at middle, moves upward
                    int upperStripTop = middleRow - offset - stripHeight;
                    int upperStripBottom = middleRow - offset;

                    // Lower strip: starts at middle, moves downward
                    int lowerStripTop = middleRow + offset;
                    int lowerStripBottom = middleRow + offset + stripHeight;

                    for (int col = 0; col < numStrings; col++)
                    {
                        for (int row = 0; row < ledsPerString; row++)
                        {
                            bool inUpperStrip = row >= upperStripTop && row < upperStripBottom;
                            bool inLowerStrip = row >= lowerStripTop && row < lowerStripBottom;

                            if (inUpperStrip || inLowerStrip)
                            {
                                paint.Color = skEffectColor;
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
