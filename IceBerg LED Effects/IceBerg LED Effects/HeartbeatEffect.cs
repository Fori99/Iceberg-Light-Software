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
    public partial class HeartbeatEffect : UserControl
    {
        private Color? backgroundColor = null;
        private Color? pulseColor = null;

        public HeartbeatEffect()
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

        private void pulseColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = pulseColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                pulseColor_pictureBox.BackColor = pulseColor_colorDialog.Color;
                pulseColor = pulseColor_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\Heartbeat-Effect\";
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

            if (backgroundColor.HasValue && pulseColor.HasValue)
            {
                string videoName = $"{pulseColor.Value.ToKnownColor()}HeartbeatOn{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, "Heartbeat.mp4");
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

        /// <summary>
        /// Returns the "lub-dub" heartbeat brightness (0.0 to 1.0).
        /// The entire heart pulses uniformly - the 3D shape does the work.
        ///
        /// Timing within one cycle (normalized 0.0 to 1.0):
        ///   0.00 - 0.08  LUB attack  : ramp up to full brightness
        ///   0.08 - 0.18  LUB decay   : fast drop
        ///   0.18 - 0.28  Pause       : dim
        ///   0.28 - 0.36  DUB attack  : ramp up to ~70%
        ///   0.36 - 0.48  DUB decay   : medium drop
        ///   0.48 - 1.00  Rest        : low ambient glow
        /// </summary>
        private static float GetHeartbeatBrightness(float cyclePosition)
        {
            const float restGlow = 0.06f; // faint glow so the heart is never fully dark

            if (cyclePosition < 0.08f)
            {
                // LUB attack: sharp ramp to full
                float t = cyclePosition / 0.08f;
                return restGlow + (1.0f - restGlow) * t * t; // quadratic attack
            }
            else if (cyclePosition < 0.18f)
            {
                // LUB decay: fast exponential drop
                float t = (cyclePosition - 0.08f) / 0.10f;
                return restGlow + (1.0f - restGlow) * MathF.Exp(-4.0f * t);
            }
            else if (cyclePosition < 0.28f)
            {
                // Pause between beats
                float t = (cyclePosition - 0.18f) / 0.10f;
                float start = restGlow + (1.0f - restGlow) * MathF.Exp(-4.0f);
                return restGlow + (start - restGlow) * (1.0f - t);
            }
            else if (cyclePosition < 0.36f)
            {
                // DUB attack: softer ramp to 70%
                float t = (cyclePosition - 0.28f) / 0.08f;
                return restGlow + (0.70f - restGlow) * t * t;
            }
            else if (cyclePosition < 0.48f)
            {
                // DUB decay
                float t = (cyclePosition - 0.36f) / 0.12f;
                return restGlow + (0.70f - restGlow) * MathF.Exp(-4.0f * t);
            }
            else
            {
                // Rest: settle to faint glow
                float t = (cyclePosition - 0.48f) / 0.52f;
                float start = restGlow + (0.70f - restGlow) * MathF.Exp(-4.0f);
                return restGlow + MathF.Max(0, start - restGlow) * (1.0f - t);
            }
        }

        private async Task GenerateFramesAsync(string outputPath)
        {
            int numStrings = int.Parse(width_textBox.Text);
            int ledsPerString = int.Parse(height_textBox.Text);
            int totalFrames = int.Parse(frameCount_textBox.Text);
            int bpm = int.Parse(bpm_textBox.Text);

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            SKColor bgColor = new SKColor(
                background_pictureBox.BackColor.R,
                background_pictureBox.BackColor.G,
                background_pictureBox.BackColor.B,
                background_pictureBox.BackColor.A
            );

            SKColor pColor = new SKColor(
                pulseColor_pictureBox.BackColor.R,
                pulseColor_pictureBox.BackColor.G,
                pulseColor_pictureBox.BackColor.B,
                pulseColor_pictureBox.BackColor.A
            );

            Directory.CreateDirectory(outputPath);

            // Heartbeat cycle: frames per beat at 30fps
            float framesPerBeat = 30.0f * 60.0f / bpm;

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating heartbeat..."));

            await Task.Run(() =>
            {
                var paint = new SKPaint { IsAntialias = false };

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    canvas.Clear(bgColor);

                    // Where are we in the current heartbeat cycle? (0.0 to 1.0)
                    float cyclePos = (frame % framesPerBeat) / framesPerBeat;
                    float brightness = GetHeartbeatBrightness(cyclePos);

                    // Blend pulse color with brightness: all pixels same color per frame
                    byte r = (byte)(bgColor.Red + (pColor.Red - bgColor.Red) * brightness);
                    byte g = (byte)(bgColor.Green + (pColor.Green - bgColor.Green) * brightness);
                    byte b = (byte)(bgColor.Blue + (pColor.Blue - bgColor.Blue) * brightness);
                    paint.Color = new SKColor(r, g, b);

                    // Every LED on the heart gets the same brightness - the 3D shape does the work
                    for (int col = 0; col < numStrings; col++)
                    {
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
