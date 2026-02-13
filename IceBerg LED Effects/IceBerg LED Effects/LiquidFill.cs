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
    public partial class LiquidFill : UserControl
    {
        private Color? backgroundColor = null;
        private Color? fillColor = null;

        public LiquidFill()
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

        private void fillColor_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = fillColor_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                fillColor_pictureBox.BackColor = fillColor_colorDialog.Color;
                fillColor = fillColor_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                bool isSurgeMode = radioButton_waveFill.Checked;
                string effectName = isSurgeMode ? "TidalSurgeFill" : "DualWaveConvergence";
                string outputPath = $@"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\{effectName}-Effect\";
                string outputVideo = GetOutputVideoPath();

                // Delete old frames
                ResetProgressBar("Deleting old frames...");
                await DeleteOldFramesAsync(outputPath);

                // Generate new frames
                ResetProgressBar("Generating frames...");
                if (isSurgeMode)
                    await GenerateTidalSurgeFramesAsync(outputPath);
                else
                    await GenerateDualWaveFramesAsync(outputPath);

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
            string effectName = radioButton_waveFill.Checked ? "TidalSurgeFill" : "DualWaveConvergence";

            if (backgroundColor.HasValue && fillColor.HasValue)
            {
                string videoName = $"{fillColor.Value.ToKnownColor()}{effectName}On{backgroundColor.Value.ToKnownColor()}.mp4";
                return Path.Combine(basePath, videoName);
            }

            return Path.Combine(basePath, $"{effectName}.mp4");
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
        /// Maps a pixel index within a string to its physical height on the heart.
        ///
        /// Wiring topology for each vertical string:
        ///   Pixel 0            = Bottom Front (physical height 0)
        ///   Pixel height/2     = Top Cusp     (physical height = height/2)
        ///   Pixel height - 1   = Bottom Back  (physical height 0)
        ///
        /// Front face (pixels 0 to half-1):  physical height = pixel index
        /// Back face  (pixels half to end):   physical height = (height - 1) - pixel index
        /// </summary>
        private static int GetPhysicalHeight(int pixelIndex, int stringHeight)
        {
            int half = stringHeight / 2;
            if (pixelIndex < half)
                return pixelIndex;                       // Front: ascending
            else
                return (stringHeight - 1) - pixelIndex;  // Back: descending
        }

        /// <summary>
        /// Dual-Wave Convergence: Two solid blocks of color grow toward each other
        /// in ROW INDEX space (not physical height) so there are exactly 2 bands:
        ///   - Top band:    fills from row 0 downward
        ///   - Bottom band: fills from row (height-1) upward
        ///   - They meet at row height/2
        /// Each band has a wavy surface that pulses up/down in place (no sideways travel).
        /// The wave only adds to the fill - never dips below the solid fill line.
        /// </summary>
        private async Task GenerateDualWaveFramesAsync(string outputPath)
        {
            int numStrings = int.Parse(width_textBox.Text);
            int ledsPerString = int.Parse(height_textBox.Text);
            int totalFrames = int.Parse(frameCount_textBox.Text);

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            SKColor bgColor = new SKColor(
                background_pictureBox.BackColor.R,
                background_pictureBox.BackColor.G,
                background_pictureBox.BackColor.B,
                background_pictureBox.BackColor.A
            );

            SKColor fColor = new SKColor(
                fillColor_pictureBox.BackColor.R,
                fillColor_pictureBox.BackColor.G,
                fillColor_pictureBox.BackColor.B,
                fillColor_pictureBox.BackColor.A
            );

            Directory.CreateDirectory(outputPath);

            float halfRows = ledsPerString / 2.0f;

            // Layer 1: broad slow wave
            float amp1 = 3.5f;
            float freq1 = 2.0f * MathF.PI / numStrings;           // 1 wide wave across width
            float drift1 = 0.12f;
            // Layer 2: medium faster wave
            float amp2 = 2.0f;
            float freq2 = 3.0f * 2.0f * MathF.PI / numStrings;   // 3 waves across width
            float drift2 = -0.22f;                                 // drifts opposite direction
            // Layer 3: small choppy detail
            float amp3 = 1.2f;
            float freq3 = 7.0f * 2.0f * MathF.PI / numStrings;   // 7 short ripples across width
            float drift3 = 0.35f;
            float maxWave = amp1 + amp2 + amp3;                    // max possible combined offset

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating dual-wave convergence..."));

            await Task.Run(() =>
            {
                var fillPaint = new SKPaint { Color = fColor, IsAntialias = false };

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    // First frame: pure background, Last frame: pure fill color
                    if (frame == 0)
                    {
                        canvas.Clear(bgColor);
                    }
                    else if (frame == totalFrames - 1)
                    {
                        canvas.Clear(fColor);
                    }
                    else
                    {
                        canvas.Clear(bgColor);

                        // How many rows each band has filled (0 to halfRows)
                        float fillRows = (frame / (float)(totalFrames - 2)) * (halfRows + maxWave);

                        fillPaint.Color = fColor;

                        for (int col = 0; col < numStrings; col++)
                        {
                            // 3 layered sine waves at different frequencies, speeds, and directions
                            float w1 = amp1 * 0.5f * (1.0f + MathF.Sin(col * freq1 + frame * drift1));
                            float w2 = amp2 * 0.5f * (1.0f + MathF.Sin(col * freq2 + frame * drift2));
                            float w3 = amp3 * 0.5f * (1.0f + MathF.Sin(col * freq3 + frame * drift3));

                            // Combined wave offset: always >= 0, organic and unpredictable
                            float waveOffset = w1 + w2 + w3;

                            // Top band: solid from row 0 down to fillRows, wave extends further down
                            float topEdge = fillRows + waveOffset;

                            // Bottom band: solid from row (height-1) up to (height-1 - fillRows), wave extends further up
                            float bottomEdge = (ledsPerString - 1) - fillRows - waveOffset;

                            for (int row = 0; row < ledsPerString; row++)
                            {
                                if (row <= topEdge || row >= bottomEdge)
                                {
                                    canvas.DrawRect(col * ledSize, row * ledSize, ledSize, ledSize, fillPaint);
                                }
                            }
                        }
                    }

                    string filePath = Path.Combine(outputPath, $"frame_{frame:D4}.png");
                    using var image = SKImage.FromBitmap(bitmap);
                    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                    File.WriteAllBytes(filePath, data.ToArray());

                    int progressPercentage = (int)(((double)(frame + 1) / totalFrames) * 100);
                    progress.Report(progressPercentage);
                }

                fillPaint.Dispose();
            });
        }

        /// <summary>
        /// Tidal Surge Fill: the fill level oscillates up and down (surge up, pull back,
        /// surge higher) with a subtle surface ripple across columns.
        /// </summary>
        private async Task GenerateTidalSurgeFramesAsync(string outputPath)
        {
            int numStrings = int.Parse(width_textBox.Text);
            int ledsPerString = int.Parse(height_textBox.Text);
            int totalFrames = int.Parse(frameCount_textBox.Text);

            const int ledSize = 16;
            int imageWidth = numStrings * ledSize;
            int imageHeight = ledsPerString * ledSize;

            SKColor bgColor = new SKColor(
                background_pictureBox.BackColor.R,
                background_pictureBox.BackColor.G,
                background_pictureBox.BackColor.B,
                background_pictureBox.BackColor.A
            );

            SKColor fColor = new SKColor(
                fillColor_pictureBox.BackColor.R,
                fillColor_pictureBox.BackColor.G,
                fillColor_pictureBox.BackColor.B,
                fillColor_pictureBox.BackColor.A
            );

            Directory.CreateDirectory(outputPath);

            int maxPhysicalHeight = ledsPerString / 2;

            // Tidal surge parameters
            float surgeAmplitude = maxPhysicalHeight * 0.18f;
            float surgeSpeed = 5.5f * 2.0f * MathF.PI / (totalFrames - 2);
            float rippleAmplitude = maxPhysicalHeight * 0.03f;
            float rippleFrequency = 2.0f * MathF.PI / numStrings;

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating tidal surge fill..."));

            await Task.Run(() =>
            {
                var fillPaint = new SKPaint { Color = fColor, IsAntialias = false };

                for (int frame = 0; frame < totalFrames; frame++)
                {
                    using var bitmap = new SKBitmap(imageWidth, imageHeight);
                    using var canvas = new SKCanvas(bitmap);

                    if (frame == 0)
                    {
                        canvas.Clear(bgColor);
                    }
                    else if (frame == totalFrames - 1)
                    {
                        canvas.Clear(fColor);
                    }
                    else
                    {
                        canvas.Clear(bgColor);

                        float linearProgress = (frame / (float)(totalFrames - 2)) * maxPhysicalHeight;
                        float surgeOffset = surgeAmplitude * MathF.Sin(frame * surgeSpeed);
                        float surgeLevel = Math.Clamp(linearProgress + surgeOffset, 0, maxPhysicalHeight);

                        fillPaint.Color = fColor;

                        for (int col = 0; col < numStrings; col++)
                        {
                            float ripple = rippleAmplitude * MathF.Sin(col * rippleFrequency + frame * 0.15f);
                            float fillLevel = Math.Clamp(surgeLevel + ripple, 0, maxPhysicalHeight);

                            for (int row = 0; row < ledsPerString; row++)
                            {
                                int physHeight = GetPhysicalHeight(row, ledsPerString);

                                if (physHeight <= fillLevel)
                                {
                                    canvas.DrawRect(col * ledSize, row * ledSize, ledSize, ledSize, fillPaint);
                                }
                            }
                        }
                    }

                    string filePath = Path.Combine(outputPath, $"frame_{frame:D4}.png");
                    using var image = SKImage.FromBitmap(bitmap);
                    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                    File.WriteAllBytes(filePath, data.ToArray());

                    int progressPercentage = (int)(((double)(frame + 1) / totalFrames) * 100);
                    progress.Report(progressPercentage);
                }

                fillPaint.Dispose();
            });
        }
    }
}
