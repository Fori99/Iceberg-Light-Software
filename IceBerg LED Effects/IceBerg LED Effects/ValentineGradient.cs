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
    public partial class ValentineGradient : UserControl
    {
        private Color? startColor = null;
        private Color? endColor = null;

        // Valentine's color palette
        private static readonly SKColor[] ValentinePalette = new SKColor[]
        {
            new SKColor(244, 177, 186), // #f4b1ba
            new SKColor(215, 55, 55),   // #d73737
            new SKColor(241, 223, 237), // #f1dfed
            new SKColor(232, 133, 153), // #e88599
            new SKColor(243, 100, 94),  // #f3645e
        };

        public ValentineGradient()
        {
            InitializeComponent();
        }

        private void startColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = startColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                startColor_pictureBox.BackColor = startColor_colorDialog.Color;
                startColor = startColor_colorDialog.Color;
            }
        }

        private void endColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = endColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                endColor_pictureBox.BackColor = endColor_colorDialog.Color;
                endColor = endColor_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\ValentineGradient-Effect\";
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

            if (startColor.HasValue && endColor.HasValue)
            {
                string videoName = $"{startColor.Value.ToKnownColor()}ValentineGradientTo{endColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "ValentineGradient.mp4");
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

        private static SKColor LerpColor(SKColor a, SKColor b, float t)
        {
            byte r = (byte)(a.Red + (b.Red - a.Red) * t);
            byte g = (byte)(a.Green + (b.Green - a.Green) * t);
            byte bl = (byte)(a.Blue + (b.Blue - a.Blue) * t);
            return new SKColor(r, g, bl);
        }

        private async Task GenerateFramesAsync(string outputPath)
        {
            int numStrings = int.Parse(width_textBox.Text);
            int ledsPerString = int.Parse(height_textBox.Text);
            int totalFrames = int.Parse(frameCount_textBox.Text);

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            // Build the full color sequence: start → valentine palette → end
            SKColor skStartColor = new SKColor(
                startColor_pictureBox.BackColor.R,
                startColor_pictureBox.BackColor.G,
                startColor_pictureBox.BackColor.B
            );

            SKColor skEndColor = new SKColor(
                endColor_pictureBox.BackColor.R,
                endColor_pictureBox.BackColor.G,
                endColor_pictureBox.BackColor.B
            );

            SKColor[] colorStops = new SKColor[ValentinePalette.Length + 2];
            colorStops[0] = skStartColor;
            for (int i = 0; i < ValentinePalette.Length; i++)
            {
                colorStops[i + 1] = ValentinePalette[i];
            }
            colorStops[colorStops.Length - 1] = skEndColor;

            // Number of segments between color stops
            int segments = colorStops.Length - 1;

            Directory.CreateDirectory(outputPath);

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating valentine gradient..."));

            await Task.Run(() =>
            {
                var paint = new SKPaint { IsAntialias = false };

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    // Map frame to position along the color stops (0.0 to 1.0)
                    float t = totalFrames > 1 ? (float)frame / (totalFrames - 1) : 0f;

                    // Find which segment we're in
                    float segmentPos = t * segments;
                    int segIndex = (int)MathF.Floor(segmentPos);
                    if (segIndex >= segments) segIndex = segments - 1;
                    float segT = segmentPos - segIndex;

                    SKColor frameColor = LerpColor(colorStops[segIndex], colorStops[segIndex + 1], segT);

                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    canvas.Clear(frameColor);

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
