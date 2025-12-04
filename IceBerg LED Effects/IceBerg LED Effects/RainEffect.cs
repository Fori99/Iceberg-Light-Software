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
    public partial class RainEffect : UserControl
    {
        private Color? backgroundColor = null;
        private Color? rainColor = null;

        public RainEffect()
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

        private void rain_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = rain_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                rain_pictureBox.BackColor = rain_colorDialog.Color;
                rainColor = rain_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\Rain-Effect\";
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

            if (backgroundColor.HasValue && rainColor.HasValue)
            {
                string videoName = $"{rainColor.Value.ToKnownColor()}RainOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "Snake.mp4");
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
            // Get values from textboxes
            int width = int.Parse(width_textBox.Text);
            int height = int.Parse(height_textBox.Text);
            int raindropCount = int.Parse(rainCount_textBox.Text); // Add a textbox for this
            int frameCount = int.Parse(frameCount_textBox.Text); // Add a textbox for this

            Random random = new Random();
            Directory.CreateDirectory(outputPath);

            // Initialize raindrops with random starting positions
            var raindrops = new (float X, float Y)[raindropCount];
            for (int i = 0; i < raindropCount; i++)
            {
                raindrops[i] = (random.Next(0, width), random.Next(-height, 0));
            }

            // Use Progress<int> for UI updates
            IProgress<int> progress = new Progress<int>(value => UpdateProgress(value, "Generating rain effect..."));

            await Task.Run(() =>
            {
                for (int frame = 0; frame < frameCount; frame++)
                {
                    using (var bitmap = new SKBitmap(width, height))
                    using (var canvas = new SKCanvas(bitmap))
                    {
                        // Set background color from PictureBox
                        SKColor backgroundColor = new SKColor(
                            background_pictureBox.BackColor.R,
                            background_pictureBox.BackColor.G,
                            background_pictureBox.BackColor.B,
                            background_pictureBox.BackColor.A);

                        canvas.Clear(backgroundColor);

                        // Raindrop color from PictureBox
                        SKColor rainColor = new SKColor(
                            rain_pictureBox.BackColor.R,
                            rain_pictureBox.BackColor.G,
                            rain_pictureBox.BackColor.B,
                            rain_pictureBox.BackColor.A);

                        var paint = new SKPaint { Color = rainColor, StrokeWidth = 2 };

                        // Draw raindrops
                        for (int i = 0; i < raindropCount; i++)
                        {
                            float startX = raindrops[i].X;
                            float startY = raindrops[i].Y;
                            float endY = startY + 5; // Length of raindrop

                            canvas.DrawLine(startX, startY, startX, endY, paint);

                            // Update raindrop position for the next frame
                            raindrops[i] = (startX, startY + 10); // Move down by 10 pixels

                            // Reset raindrop to the top if it goes out of bounds
                            if (raindrops[i].Y > height)
                            {
                                raindrops[i] = (random.Next(0, width), random.Next(-height / 2, 0));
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
                    int progressPercentage = (int)(((double)frame / frameCount) * 100);
                    progress.Report(progressPercentage);
                }
            });
        }
    }
}
