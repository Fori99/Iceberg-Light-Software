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
    public partial class FadeToBlack : UserControl
    {
        private Color? effectColor = null;
        private Color? fadeToColor = null;

        public FadeToBlack()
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

        private void fadeToColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = fadeToColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                fadeToColor_pictureBox.BackColor = fadeToColor_colorDialog.Color;
                fadeToColor = fadeToColor_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\FadeToBlack-Effect\";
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

            if (effectColor.HasValue && fadeToColor.HasValue)
            {
                string videoName = $"{effectColor.Value.ToKnownColor()}FadeTo{fadeToColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "ColorFade.mp4");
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

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            SKColor skStartColor = new SKColor(
                effectColor_pictureBox.BackColor.R,
                effectColor_pictureBox.BackColor.G,
                effectColor_pictureBox.BackColor.B
            );

            SKColor skEndColor = new SKColor(
                fadeToColor_pictureBox.BackColor.R,
                fadeToColor_pictureBox.BackColor.G,
                fadeToColor_pictureBox.BackColor.B
            );

            Directory.CreateDirectory(outputPath);

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating color fade..."));

            await Task.Run(() =>
            {
                for (int frame = 0; frame < totalFrames; frame++)
                {
                    float t = totalFrames > 1 ? (float)frame / (totalFrames - 1) : 1f;

                    byte r = (byte)(skStartColor.Red + (skEndColor.Red - skStartColor.Red) * t);
                    byte g = (byte)(skStartColor.Green + (skEndColor.Green - skStartColor.Green) * t);
                    byte b = (byte)(skStartColor.Blue + (skEndColor.Blue - skStartColor.Blue) * t);
                    SKColor frameColor = new SKColor(r, g, b);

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
            });
        }
    }
}
