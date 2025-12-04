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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IceBerg_LED_Effects
{
    public partial class TetrisFill : UserControl
    {
        private Color? backgroundColor = null;
        private Color? tetrisColor = null;

        public TetrisFill()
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

        private void tetris_pictureBox_Click(object sender, EventArgs e)
        {
            var colorPicked = tetris_colorDialog.ShowDialog();
            if (colorPicked == DialogResult.OK)
            {
                tetris_pictureBox.BackColor = tetris_colorDialog.Color;
                tetrisColor = tetris_colorDialog.Color;
            }
        }

        private async void button_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = @"C:\Users\User\Documents\IceBerg\Zemra-2025\Frames\Tetris-Fill-Effect\";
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

            if (backgroundColor.HasValue && tetrisColor.HasValue)
            {
                string videoName = $"{tetrisColor.Value.ToKnownColor()}PulstOn{backgroundColor.Value.ToKnownColor()}.mp4";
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
            int clampedValue = Math.Min(value, progressBar1.Maximum);
            progressBar1.Value = clampedValue;
            lblStatus.Text = $"{message} {clampedValue}%";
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
            // Get values from UI elements (width, height, and number of waves)
            int width = int.Parse(width_textBox.Text);
            int height = int.Parse(height_textBox.Text);
            int totalWaves = int.Parse(blockCount_textBox.Text); // Number of waves

            // Get colors from PictureBoxes
            SKColor backgroundColor = new SKColor(
                background_pictureBox.BackColor.R,
                background_pictureBox.BackColor.G,
                background_pictureBox.BackColor.B,
                background_pictureBox.BackColor.A
            );

            SKColor pulseColor = new SKColor(
                tetris_pictureBox.BackColor.R,
                tetris_pictureBox.BackColor.G,
                tetris_pictureBox.BackColor.B,
                tetris_pictureBox.BackColor.A
            );

            // Ensure the output directory exists
            Directory.CreateDirectory(outputPath);

            // Animation timing parameters (you can adjust these as desired)
            int expansionFrames = 20;  // Frames for the expansion (growing) phase
            int slideFrames = 20;      // Frames for the sliding phase
            int framesPerWave = expansionFrames + slideFrames;
            int totalFrames = totalWaves * framesPerWave;

            IProgress<int> progress = new Progress<int>(value =>
                UpdateProgress(value, "Generating sliding blocks animation..."));

            await Task.Run(() =>
            {
                int frameCounter = 0;
                int centerY = height / 2;
                // Each wave’s final block height is the frame height divided by the number of waves.
                int blockHeight = height / (2 * totalWaves);

                // You can choose a minimal starting thickness for the red “line”
                int minLineThickness = 0;

                // Animate each wave in sequence
                for (int wave = 0; wave < totalWaves; wave++)
                {
                    // *** PHASE 1: Expansion ***
                    // During this phase the red lines appear at the center and grow from a thin line (minLineThickness)
                    // to a full block (blockHeight). For the top, the block grows upward (its bottom stays fixed at center),
                    // and for the bottom the block grows downward (its top stays fixed at center).
                    for (int f = 0; f < expansionFrames; f++)
                    {
                        using var bitmap = new SKBitmap(width, height);
                        using var canvas = new SKCanvas(bitmap);
                        // Clear the background to black
                        canvas.Clear(backgroundColor);

                        // Draw any previously completed waves (in their final positions)
                        for (int i = 0; i < wave; i++)
                        {
                            // Final top rectangle for wave i:
                            canvas.DrawRect(0, i * blockHeight, width, blockHeight, new SKPaint { Color = pulseColor });
                            // Final bottom rectangle for wave i:
                            canvas.DrawRect(0, height - (i + 1) * blockHeight, width, blockHeight, new SKPaint { Color = pulseColor });
                        }

                        // Calculate the expansion progress (t goes from 0 to 1)
                        float t = f / (float)expansionFrames;

                        // Compute the current thickness for this wave (linearly growing from minLineThickness to blockHeight)
                        float currentThickness = Lerp(minLineThickness, blockHeight, t);

                        // For the top rectangle: its bottom edge is fixed at centerY and it grows upward.
                        float topRectY = centerY - currentThickness; // top edge (moves upward)
                        float topRectHeight = currentThickness;        // current height

                        // For the bottom rectangle: its top edge is fixed at centerY and it grows downward.
                        float bottomRectY = centerY;                     // top edge fixed
                        float bottomRectHeight = currentThickness;       // current height

                        // Draw the current (expanding) wave's rectangles
                        canvas.DrawRect(0, topRectY, width, topRectHeight, new SKPaint { Color = pulseColor });
                        canvas.DrawRect(0, bottomRectY, width, bottomRectHeight, new SKPaint { Color = pulseColor });

                        // Save the current frame as a PNG
                        string filePath = Path.Combine(outputPath, $"frame_{frameCounter:D4}.png");
                        using var image = SKImage.FromBitmap(bitmap);
                        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                        File.WriteAllBytes(filePath, data.ToArray());

                        frameCounter++;
                        int progressPercentage = (int)(((double)(frameCounter) / totalFrames) * 100);
                        progressPercentage = Math.Min(progressPercentage, 100);
                        progress.Report(progressPercentage);
                    }

                    // *** PHASE 2: Sliding ***
                    // During the sliding phase the now-full-size blocks (each of height blockHeight) move from the center
                    // to their final positions. For the top rectangle, the final top position is (wave * blockHeight).
                    // For the bottom rectangle, the final top position is (height - (wave+1)*blockHeight).
                    for (int f = 0; f < slideFrames; f++)
                    {
                        using var bitmap = new SKBitmap(width, height);
                        using var canvas = new SKCanvas(bitmap);
                        canvas.Clear(backgroundColor);

                        // Draw previously finished waves in their final positions.
                        for (int i = 0; i < wave; i++)
                        {
                            canvas.DrawRect(0, i * blockHeight, width, blockHeight, new SKPaint { Color = pulseColor });
                            canvas.DrawRect(0, height - (i + 1) * blockHeight, width, blockHeight, new SKPaint { Color = pulseColor });
                        }

                        // Interpolation factor for the sliding phase (0 to 1)
                        float t = f / (float)slideFrames;

                        // The current wave’s blocks are already full size.
                        // Their starting positions (immediately after expansion) are centered at the middle:
                        //   Top block: occupies from (centerY - blockHeight) to centerY.
                        //   Bottom block: occupies from centerY to (centerY + blockHeight).
                        float startTopY = centerY - blockHeight;
                        float startBottomY = centerY;

                        // Their final positions:
                        //   Top block: should end at y = wave * blockHeight (covering wave*blockHeight to wave*blockHeight+blockHeight).
                        //   Bottom block: should end at y = height - (wave+1)*blockHeight.
                        float finalTopY = wave * blockHeight;
                        float finalBottomY = height - (wave + 1) * blockHeight;

                        // Compute the interpolated positions.
                        float currentTopY = Lerp(startTopY, finalTopY, t);
                        float currentBottomY = Lerp(startBottomY, finalBottomY, t);

                        // Draw the current wave’s full-size (blockHeight) rectangles at their current positions.
                        canvas.DrawRect(0, currentTopY, width, blockHeight, new SKPaint { Color = pulseColor });
                        canvas.DrawRect(0, currentBottomY, width, blockHeight, new SKPaint { Color = pulseColor });

                        // Save the frame.
                        string filePath = Path.Combine(outputPath, $"frame_{frameCounter:D4}.png");
                        using var image = SKImage.FromBitmap(bitmap);
                        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                        File.WriteAllBytes(filePath, data.ToArray());

                        frameCounter++;
                        int progressPercentage = (int)((frameCounter / (float)totalFrames) * 100);
                        progress.Report(progressPercentage);
                    }
                }

                // Optionally, hold the final state for a few extra frames
                for (int f = 0; f < 10; f++)
                {
                    using var bitmap = new SKBitmap(width, height);
                    using var canvas = new SKCanvas(bitmap);
                    canvas.Clear(backgroundColor);

                    // Draw all waves in their final positions.
                    for (int i = 0; i < totalWaves; i++)
                    {
                        canvas.DrawRect(0, i * blockHeight, width, blockHeight, new SKPaint { Color = pulseColor });
                        canvas.DrawRect(0, height - (i + 1) * blockHeight, width, blockHeight, new SKPaint { Color = pulseColor });
                    }

                    string filePath = Path.Combine(outputPath, $"frame_{frameCounter:D4}.png");
                    using var image = SKImage.FromBitmap(bitmap);
                    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                    File.WriteAllBytes(filePath, data.ToArray());

                    frameCounter++;
                    int progressPercentage = (int)((frameCounter / (float)totalFrames) * 100);
                    progress.Report(progressPercentage);
                }
            });
        }

        // Helper linear interpolation function.
        private float Lerp(float start, float end, float t)
        {
            return start + (end - start) * t;
        }









    }
}
