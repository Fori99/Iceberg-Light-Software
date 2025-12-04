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
    public partial class BlitzEffect : UserControl
    {
        private Color? backgroundColor = null;
        private Color? blitzColor = null;

        public BlitzEffect()
        {
            InitializeComponent();
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\Blitz-Effect\";
                string outputVideo = GetOutputVideoPath();

                // Delete old frames
                ResetProgressBar("Deleting old frames...");
                await DeleteOldFramesAsync(outputPath);

                // Generate new frames
                ResetProgressBar("Generating frames...");
                await GenerateFramesAsync(outputPath);

                // Generate video using FFmpeg
                ResetProgressBar("Generating video...");
                await GenerateVideoAsync(outputPath, outputVideo);

                lblStatus.Text = "Video generation complete!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void blitz_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = blitz_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                blitz_pictureBox.BackColor = blitz_colorDialog.Color;
                blitzColor = blitz_colorDialog.Color;
            }
        }

        private string GetOutputVideoPath()
        {
            string basePath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\";

            if (backgroundColor.HasValue && blitzColor.HasValue)
            {
                string videoName = $"{blitzColor.Value.ToKnownColor()}BlitzOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "Blitz.mp4");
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
            // Get values from UI
            int width = int.Parse(width_textBox.Text);
            int height = int.Parse(height_textBox.Text);
            int lightSize = int.Parse(blitzSize_textBox.Text);
            int numberOfLights = int.Parse(blitzCount_textBox.Text);
            int totalFrames = int.Parse(frameCount_textBox.Text);

            Random random = new Random();
            Directory.CreateDirectory(outputPath);

            // Use Progress<int> for UI updates
            IProgress<int> progress = new Progress<int>(value => UpdateProgress(value, "Generating blitz effect..."));

            await Task.Run(() =>
            {
                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using (var bitmap = new SKBitmap(width, height))
                    using (var canvas = new SKCanvas(bitmap))
                    {
                        // Set background color (red by default)
                        SKColor backgroundColor = new SKColor(
                            background_pictureBox.BackColor.R,
                            background_pictureBox.BackColor.G,
                            background_pictureBox.BackColor.B,
                            background_pictureBox.BackColor.A);

                        canvas.Clear(backgroundColor);

                        // Light color from PictureBox
                        SKColor lightColor = new SKColor(
                            blitz_pictureBox.BackColor.R,
                            blitz_pictureBox.BackColor.G,
                            blitz_pictureBox.BackColor.B,
                            blitz_pictureBox.BackColor.A);

                        var paint = new SKPaint { Color = lightColor };

                        // Draw flashing lights
                        for (int i = 0; i < numberOfLights; i++)
                        {
                            // Randomize position
                            int x = random.Next(0, width / lightSize) * lightSize;
                            int y = random.Next(0, height / lightSize) * lightSize;

                            // Randomize whether the light is on or off (50% chance)
                            if (random.Next(2) == 1)
                            {
                                canvas.DrawRect(x, y, lightSize, lightSize, paint);
                            }
                        }

                        // Save frame as PNG
                        using (var image = SKImage.FromBitmap(bitmap))
                        using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                        {
                            File.WriteAllBytes($"{outputPath}frame_{frame:D4}.png", data.ToArray());
                        }
                    }

                    // Report progress
                    int progressPercentage = (int)(((double)frame / totalFrames) * 100);
                    progress.Report(progressPercentage);
                }
            });
        }

    }
}
