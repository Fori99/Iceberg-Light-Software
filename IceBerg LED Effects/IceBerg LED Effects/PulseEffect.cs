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
    public partial class PulseEffect : UserControl
    {
        private Color? backgroundColor = null;
        private Color? heartColor = null;
        public PulseEffect()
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

        private void heart_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = heart_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                heart_pictureBox.BackColor = heart_colorDialog.Color;
                heartColor = heart_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\Pulse-Effect\";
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

        private string GetOutputVideoPath()
        {
            string basePath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\";

            if (backgroundColor.HasValue && heartColor.HasValue)
            {
                string videoName = $"{heartColor.Value.ToKnownColor()}PulstOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "HeartPulse.mp4");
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
            // Get values from UI elements
            int width = int.Parse(width_textBox.Text);
            int height = int.Parse(height_textBox.Text);
            int totalFrames = int.Parse(frameCount_textBox.Text);

            // Get colors from PictureBoxes
            SKColor backgroundColor = new SKColor(
                background_pictureBox.BackColor.R,
                background_pictureBox.BackColor.G,
                background_pictureBox.BackColor.B,
                background_pictureBox.BackColor.A
            );

            SKColor shockwaveColor = new SKColor(
                heart_pictureBox.BackColor.R,
                heart_pictureBox.BackColor.G,
                heart_pictureBox.BackColor.B,
                heart_pictureBox.BackColor.A
            );

            // Ensure the output directory exists
            Directory.CreateDirectory(outputPath);

            // Use Progress<int> for UI updates
            IProgress<int> progress = new Progress<int>(value => UpdateProgress(value, "Generating shockwave animation..."));

            await Task.Run(() =>
            {
                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(width, height);
                    using var canvas = new SKCanvas(bitmap);

                    // Clear the background
                    canvas.Clear(backgroundColor);

                    // Calculate the radius of the shockwave (expanding over time)
                    float maxRadius = MathF.Max(width, height); // The wave should be able to fill the screen
                    float waveRadius = (frame / (float)totalFrames) * maxRadius; // Expands over time

                    // Calculate wave transparency (fades out over time)
                    byte alpha = (byte)(255 * (1 - (frame / (float)totalFrames))); // Fades out over time

                    // Create paint for the shockwave
                    var paint = new SKPaint
                    {
                        Color = new SKColor(shockwaveColor.Red, shockwaveColor.Green, shockwaveColor.Blue, alpha),
                        IsAntialias = true,
                        Style = SKPaintStyle.Stroke,
                        StrokeWidth = 10 // Adjust for thicker/thinner wave
                    };

                    // Draw shockwave circles from 3 points
                    float centerX = width / 2;
                    float centerY1 = height * 0.25f;  // 25% height
                    float centerY2 = height / 2;      // Center
                    float centerY3 = height * 0.75f;  // 75% height

                    //canvas.DrawCircle(centerX, centerY1, waveRadius, paint);
                    //canvas.DrawCircle(centerX, centerY2, waveRadius, paint);
                    canvas.DrawCircle(centerX, centerY3, waveRadius, paint);

                    // Save frame as PNG
                    string filePath = Path.Combine(outputPath, $"frame_{frame:D4}.png");
                    using var image = SKImage.FromBitmap(bitmap);
                    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                    File.WriteAllBytes(filePath, data.ToArray());

                    // Report progress
                    int progressPercentage = (int)(((double)(frame + 1) / totalFrames) * 100);
                    progress.Report(progressPercentage);
                }
            });
        }

    }
}
