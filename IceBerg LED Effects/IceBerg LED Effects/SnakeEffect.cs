using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace IceBerg_LED_Effects
{
    public partial class SnakeEffect : UserControl
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        private Color? backgroundColor = null;
        private Color? snakeColor = null;

        public SnakeEffect()
        {
            InitializeComponent();
            //AllocConsole();
        }

        private void pictureBox_background_Click(object sender, EventArgs e)
        {
            var colorPicked = colorDialog_background.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                pictureBox_background.BackColor = colorDialog_background.Color;
                backgroundColor = colorDialog_background.Color;
            }
        }

        private void pictureBox_snake_Click(object sender, EventArgs e)
        {
            var colorPicked = colorDialog_snake.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                pictureBox_snake.BackColor = colorDialog_snake.Color;
                snakeColor = colorDialog_snake.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\Snake-Effect\";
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

        private async Task DeleteOldFramesAsync(string outputPath)
        {
            ImageDeleter imageDeleter = new ImageDeleter();
            var progress = new Progress<int>(value => UpdateProgress(value, "Deleting old frames..."));
            await imageDeleter.DeleteAllImagesAsync(outputPath, progress);
        }

        private async Task GenerateVideoAsync(string outputPath, string outputVideo)
        {
            int frameRate = 30;
            GenerateVideoFromFrames videoGenerator = new GenerateVideoFromFrames();

            var progress = new Progress<int>(value => UpdateProgress(value, "Generating video..."));
            await videoGenerator.RunFFmpegCommandAsync(outputPath, outputVideo, frameRate, progress);
        }

        private string GetOutputVideoPath()
        {
            string basePath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\";

            if (backgroundColor.HasValue && snakeColor.HasValue)
            {
                string videoName = $"{snakeColor.Value.ToKnownColor()}SnakeOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "Snake.mp4");
        }

        private void ResetProgressBar(string message)
        {
            progressBar1.Value = 0;
            lblStatus.Text = message;
        }

        private void UpdateProgress(int value, string message)
        {
            progressBar1.Value = value;
            lblStatus.Text = $"{message} {value}%";
        }

        private async Task GenerateFramesAsync(string outputPath)
        {
            int width = int.Parse(textBox_width.Text);
            int height = int.Parse(textBox_height.Text);
            int cellSize = int.Parse(textBox_snake_size.Text);

            int columns = width / cellSize;
            int rows = height / cellSize;
            int totalCells = columns * rows;

            // Ensure the output directory exists
            Directory.CreateDirectory(outputPath);

            // Create Progress instance (with IProgress<int>)
            IProgress<int> progress = new Progress<int>(value => UpdateProgress(value, "Generating frames..."));

            await Task.Run(() =>
            {
                for (int frame = 0; frame < totalCells; frame++)
                {
                    using (var bitmap = new SKBitmap(width, height))
                    using (var canvas = new SKCanvas(bitmap))
                    {
                        SKColor skiaBackgroundColor = new SKColor(
                            pictureBox_background.BackColor.R,
                            pictureBox_background.BackColor.G,
                            pictureBox_background.BackColor.B,
                            pictureBox_background.BackColor.A);

                        canvas.Clear(skiaBackgroundColor);

                        // Draw filled cells
                        for (int i = 0; i <= frame; i++)
                        {
                            int col = i % columns;
                            int row = i / columns;

                            float x = col * cellSize;
                            float y = height - ((row + 1) * cellSize);

                            SKColor snake_color = new SKColor(
                                pictureBox_snake.BackColor.R,
                                pictureBox_snake.BackColor.G,
                                pictureBox_snake.BackColor.B,
                                pictureBox_snake.BackColor.A);

                            var paint = new SKPaint { Color = snake_color };
                            canvas.DrawRect(x, y, cellSize, cellSize, paint);
                        }

                        // Save frame as PNG
                        using (var image = SKImage.FromBitmap(bitmap))
                        using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                        {
                            File.WriteAllBytes($"{outputPath}frame_{frame:D4}.png", data.ToArray());
                        }
                    }

                    // Calculate and report progress
                    int progressPercentage = (int)(((double)frame / totalCells) * 100);
                    progress.Report(progressPercentage);
                }
            });
        }
    }
}
