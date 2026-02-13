using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceBerg_LED_Effects
{
    public class GenerateVideoFromFrames
    {
        public async Task RunFFmpegCommandAsync(string absolutePath, string outputVideo, int frameRate, IProgress<int> progress = null)
        {
            string fullInputPath = Path.Combine(absolutePath, "frame_%04d.png");

            // Ensure paths are quoted for spaces
            fullInputPath = $"\"{fullInputPath}\"";
            outputVideo = $"\"{outputVideo}\"";

            // FFmpeg command
            string ffmpegCommand = $"-y -framerate {frameRate} -i {fullInputPath} -c:v libx264 -pix_fmt yuv420p {outputVideo}";
            Console.WriteLine(ffmpegCommand);

            try
            {
                await Task.Run(() =>
                {
                    var process = new Process
                    {
                        StartInfo = new ProcessStartInfo
                        {
                            FileName = "ffmpeg", // Use full path if ffmpeg is not in PATH
                            Arguments = ffmpegCommand,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        }
                    };

                    process.Start();

                    int estimatedTotalFrames = Directory.GetFiles(absolutePath, "frame_*.png").Length;
                    int processedFrames = 0;

                    // Read FFmpeg output to estimate progress
                    while (!process.StandardError.EndOfStream)
                    {
                        string line = process.StandardError.ReadLine();
                        Console.WriteLine(line);

                        if (line.Contains("frame=")) // FFmpeg prints progress like "frame=  100"
                        {
                            var match = System.Text.RegularExpressions.Regex.Match(line, @"frame=\s*(\d+)");
                            if (match.Success && int.TryParse(match.Groups[1].Value, out int currentFrame))
                            {
                                processedFrames = currentFrame;

                                // Calculate estimated progress
                                int progressValue = estimatedTotalFrames > 0
                                    ? (int)(((double)processedFrames / estimatedTotalFrames) * 100)
                                    : 0;

                                progress?.Report(progressValue);
                            }
                        }
                    }

                    process.WaitForExit();

                    //if (process.ExitCode != 0)
                    //{
                    //    throw new Exception($"FFmpeg Error:\n{errorOutput}");
                    //}

                    progress?.Report(100); // Ensure progress bar reaches 100% on completion
                });

                MessageBox.Show("Video created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
