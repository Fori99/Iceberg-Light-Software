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
    public partial class WaveEffect : UserControl
    {
        private Color? backgroundColor = null;
        private Color? waveColor = null;

        public WaveEffect()
        {
            InitializeComponent();
            // Set default selections
            direction_comboBox.SelectedIndex = 0; // Top
            fadeStyle_comboBox.SelectedIndex = 0; // Smooth
        }

        private void waveColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = waveColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                waveColor_pictureBox.BackColor = waveColor_colorDialog.Color;
                waveColor = waveColor_colorDialog.Color;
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
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\Wave-Effect\";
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

            if (backgroundColor.HasValue && waveColor.HasValue)
            {
                string direction = direction_comboBox.SelectedItem?.ToString() ?? "Top";
                string videoName = $"{waveColor.Value.ToKnownColor()}Wave{direction}On{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "Wave.mp4");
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
            int waveHeight = int.Parse(waveHeight_textBox.Text);
            int speed = int.Parse(speed_textBox.Text);
            int durationSeconds = int.Parse(duration_textBox.Text);
            string direction = direction_comboBox.SelectedItem?.ToString() ?? "Top";
            string fadeStyle = fadeStyle_comboBox.SelectedItem?.ToString() ?? "Smooth";

            // Get colors from PictureBoxes
            SKColor backgroundColor = new SKColor(
                backgroundColor_pictureBox.BackColor.R,
                backgroundColor_pictureBox.BackColor.G,
                backgroundColor_pictureBox.BackColor.B,
                backgroundColor_pictureBox.BackColor.A
            );

            SKColor waveColor = new SKColor(
                waveColor_pictureBox.BackColor.R,
                waveColor_pictureBox.BackColor.G,
                waveColor_pictureBox.BackColor.B,
                waveColor_pictureBox.BackColor.A
            );

            // Calculate total frames based on duration
            int frameRate = 30;
            int totalFrames = durationSeconds * frameRate;

            // Ensure the output directory exists
            Directory.CreateDirectory(outputPath);

            // Use Progress<int> for UI updates
            IProgress<int> progress = new Progress<int>(value => UpdateProgress(value, "Generating wave animation..."));

            await Task.Run(() =>
            {
                // Calculate travel distance based on direction
                int travelDistance = (direction == "Left" || direction == "Right") ? width : height;

                // Calculate total distance (wave needs to travel across entire screen + wave height to fully exit)
                int totalDistance = travelDistance + waveHeight;

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(width, height);
                    using var canvas = new SKCanvas(bitmap);

                    // Clear the background
                    canvas.Clear(backgroundColor);

                    // Calculate wave position based on frame and speed
                    float progressRatio = (frame / (float)totalFrames);
                    float wavePosition = -waveHeight + (progressRatio * (totalDistance + waveHeight));

                    // Draw wave based on direction
                    DrawWave(canvas, width, height, wavePosition, waveHeight, waveColor, direction, fadeStyle);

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

        private void DrawWave(SKCanvas canvas, int width, int height, float position, int waveHeight,
                            SKColor waveColor, string direction, string fadeStyle)
        {
            // Determine fade zone size based on fade style
            float fadeZone = fadeStyle switch
            {
                "Hard" => waveHeight * 0.1f,  // 10% fade zone (sharp edges)
                "Glow" => waveHeight * 2.0f,   // 200% fade zone (extended glow)
                _ => waveHeight * 0.5f         // 50% fade zone (smooth default)
            };

            // Draw based on direction
            switch (direction)
            {
                case "Top":
                    DrawWaveTopToBottom(canvas, width, height, position, waveHeight, waveColor, fadeZone);
                    break;
                case "Bottom":
                    DrawWaveBottomToTop(canvas, width, height, position, waveHeight, waveColor, fadeZone);
                    break;
                case "Left":
                    DrawWaveLeftToRight(canvas, width, height, position, waveHeight, waveColor, fadeZone);
                    break;
                case "Right":
                    DrawWaveRightToLeft(canvas, width, height, position, waveHeight, waveColor, fadeZone);
                    break;
            }
        }

        private void DrawWaveTopToBottom(SKCanvas canvas, int width, int height, float position,
                                        int waveHeight, SKColor waveColor, float fadeZone)
        {
            // Wave moves from top to bottom
            float centerY = position;

            // Draw the wave band with gradient
            for (int y = 0; y < height; y++)
            {
                float distance = Math.Abs(y - centerY);
                float alpha = CalculateAlpha(distance, waveHeight / 2.0f, fadeZone);

                if (alpha > 0)
                {
                    var paint = new SKPaint
                    {
                        Color = new SKColor(waveColor.Red, waveColor.Green, waveColor.Blue, (byte)(waveColor.Alpha * alpha)),
                        IsAntialias = true
                    };
                    canvas.DrawRect(0, y, width, 1, paint);
                }
            }
        }

        private void DrawWaveBottomToTop(SKCanvas canvas, int width, int height, float position,
                                        int waveHeight, SKColor waveColor, float fadeZone)
        {
            // Wave moves from bottom to top
            float centerY = height - position;

            for (int y = 0; y < height; y++)
            {
                float distance = Math.Abs(y - centerY);
                float alpha = CalculateAlpha(distance, waveHeight / 2.0f, fadeZone);

                if (alpha > 0)
                {
                    var paint = new SKPaint
                    {
                        Color = new SKColor(waveColor.Red, waveColor.Green, waveColor.Blue, (byte)(waveColor.Alpha * alpha)),
                        IsAntialias = true
                    };
                    canvas.DrawRect(0, y, width, 1, paint);
                }
            }
        }

        private void DrawWaveLeftToRight(SKCanvas canvas, int width, int height, float position,
                                        int waveHeight, SKColor waveColor, float fadeZone)
        {
            // Wave moves from left to right
            float centerX = position;

            for (int x = 0; x < width; x++)
            {
                float distance = Math.Abs(x - centerX);
                float alpha = CalculateAlpha(distance, waveHeight / 2.0f, fadeZone);

                if (alpha > 0)
                {
                    var paint = new SKPaint
                    {
                        Color = new SKColor(waveColor.Red, waveColor.Green, waveColor.Blue, (byte)(waveColor.Alpha * alpha)),
                        IsAntialias = true
                    };
                    canvas.DrawRect(x, 0, 1, height, paint);
                }
            }
        }

        private void DrawWaveRightToLeft(SKCanvas canvas, int width, int height, float position,
                                        int waveHeight, SKColor waveColor, float fadeZone)
        {
            // Wave moves from right to left
            float centerX = width - position;

            for (int x = 0; x < width; x++)
            {
                float distance = Math.Abs(x - centerX);
                float alpha = CalculateAlpha(distance, waveHeight / 2.0f, fadeZone);

                if (alpha > 0)
                {
                    var paint = new SKPaint
                    {
                        Color = new SKColor(waveColor.Red, waveColor.Green, waveColor.Blue, (byte)(waveColor.Alpha * alpha)),
                        IsAntialias = true
                    };
                    canvas.DrawRect(x, 0, 1, height, paint);
                }
            }
        }

        private float CalculateAlpha(float distance, float coreRadius, float fadeZone)
        {
            // Core: full intensity
            if (distance <= coreRadius)
            {
                return 1.0f;
            }

            // Fade zone: gradient falloff
            float fadeDistance = distance - coreRadius;
            if (fadeDistance < fadeZone)
            {
                return 1.0f - (fadeDistance / fadeZone);
            }

            // Outside: transparent
            return 0.0f;
        }
    }
}
