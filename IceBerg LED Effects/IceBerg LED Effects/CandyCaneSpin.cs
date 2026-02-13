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
    public partial class CandyCaneSpin : UserControl
    {
        private Color? color1 = null;
        private Color? color2 = null;

        public CandyCaneSpin()
        {
            InitializeComponent();
        }

        private void color1_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = color1_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                color1_pictureBox.BackColor = color1_colorDialog.Color;
                color1 = color1_colorDialog.Color;
            }
        }

        private void color2_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = color2_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                color2_pictureBox.BackColor = color2_colorDialog.Color;
                color2 = color2_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\CandyCaneSpin-Effect\";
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

            if (color1.HasValue && color2.HasValue)
            {
                string videoName = $"{color1.Value.ToKnownColor()}And{color2.Value.ToKnownColor()}CandyCane.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "CandyCaneSpin.mp4");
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
            int stripeWidth = int.Parse(stripeWidth_textBox.Text);
            float rotationSpeed = float.Parse(rotationSpeed_textBox.Text);

            int patternLength = stripeWidth * 2;

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            SKColor skColor1 = new SKColor(
                color1_pictureBox.BackColor.R,
                color1_pictureBox.BackColor.G,
                color1_pictureBox.BackColor.B,
                color1_pictureBox.BackColor.A
            );

            SKColor skColor2 = new SKColor(
                color2_pictureBox.BackColor.R,
                color2_pictureBox.BackColor.G,
                color2_pictureBox.BackColor.B,
                color2_pictureBox.BackColor.A
            );

            Directory.CreateDirectory(outputPath);

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating candy cane spin..."));

            await Task.Run(() =>
            {
                var paint = new SKPaint { IsAntialias = false };

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    // Step B: Calculate rotation offset (fractional column shift)
                    float offset = frame / rotationSpeed;

                    for (int col = 0; col < numStrings; col++)
                    {
                        // Step C: Determine color for this column
                        int shiftedCol = (int)MathF.Floor(col + offset);
                        int virtualPos = ((shiftedCol % patternLength) + patternLength) % patternLength;
                        bool isColor1 = virtualPos < stripeWidth;

                        paint.Color = isColor1 ? skColor1 : skColor2;

                        // All LEDs in this column get the same color
                        for (int row = 0; row < ledsPerString; row++)
                        {
                            canvas.DrawRect(col * ledSize, row * ledSize, ledSize, ledSize, paint);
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
