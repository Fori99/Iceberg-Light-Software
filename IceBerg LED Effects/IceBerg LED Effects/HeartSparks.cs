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
    public partial class HeartSparks : UserControl
    {
        private Color? backgroundColor = null;
        private Color? heartColor = null;

        // Small heart shape (5 wide x 5 tall) as (row, col) offsets from top-left anchor
        //   . X . X .
        //   X X X X X
        //   X X X X X
        //   . X X X .
        //   . . X . .
        private static readonly (int row, int col)[] HeartPattern = new (int, int)[]
        {
            (0,1), (0,3),
            (1,0), (1,1), (1,2), (1,3), (1,4),
            (2,0), (2,1), (2,2), (2,3), (2,4),
            (3,1), (3,2), (3,3),
            (4,2)
        };

        private const int HeartWidth = 5;
        private const int HeartHeight = 5;

        public HeartSparks()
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

        private void heartColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = heartColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                heartColor_pictureBox.BackColor = heartColor_colorDialog.Color;
                heartColor = heartColor_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\HeartSparks-Effect\";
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

            if (backgroundColor.HasValue && heartColor.HasValue)
            {
                string videoName = $"{heartColor.Value.ToKnownColor()}HeartsOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "HeartSparks.mp4");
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
            int heartsPerFrame = int.Parse(heartCount_textBox.Text);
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

            SKColor hColor = new SKColor(
                heartColor_pictureBox.BackColor.R,
                heartColor_pictureBox.BackColor.G,
                heartColor_pictureBox.BackColor.B,
                heartColor_pictureBox.BackColor.A
            );

            Directory.CreateDirectory(outputPath);

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating heart sparks..."));

            await Task.Run(() =>
            {
                var paint = new SKPaint { IsAntialias = false };
                var random = new Random();

                // Persistent state array: 0.0 = off, 1.0 = full brightness
                float[] pixelState = new float[totalLeds];

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    // Step A: Stamp new hearts at random positions
                    for (int h = 0; h < heartsPerFrame; h++)
                    {
                        // Random top-left anchor for the heart, allowing it to fit within bounds
                        int anchorCol = random.Next(numStrings - HeartWidth + 1);
                        int anchorRow = random.Next(ledsPerString - HeartHeight + 1);

                        foreach (var (dr, dc) in HeartPattern)
                        {
                            int col = anchorCol + dc;
                            int row = anchorRow + dr;
                            int idx = col * ledsPerString + row;
                            pixelState[idx] = 1.0f;
                        }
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
                            float state = pixelState[idx];

                            byte r = (byte)(bgColor.Red + state * (hColor.Red - bgColor.Red));
                            byte g = (byte)(bgColor.Green + state * (hColor.Green - bgColor.Green));
                            byte b = (byte)(bgColor.Blue + state * (hColor.Blue - bgColor.Blue));

                            paint.Color = new SKColor(r, g, b);
                            canvas.DrawRect(col * ledSize, row * ledSize, ledSize, ledSize, paint);

                            // Decay after rendering
                            pixelState[idx] = MathF.Max(0.0f, state - decayRate);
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
