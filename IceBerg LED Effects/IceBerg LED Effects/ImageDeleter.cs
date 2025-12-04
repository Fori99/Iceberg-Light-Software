using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceBerg_LED_Effects
{
    public class ImageDeleter
    {
        public void DeleteAllImages(string directoryPath)
        {
            // Verify that the directory exists.
            if (!Directory.Exists(directoryPath))
            {
                Console.WriteLine("The specified directory does not exist: " + directoryPath);
                return;
            }

            // Define common image file extensions.
            string[] imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".ico" };

            // Get all files in the directory (non-recursively). 
            // Use SearchOption.AllDirectories if you want to include subdirectories.
            var files = Directory.EnumerateFiles(directoryPath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()));

            // Iterate over the filtered files and delete each.
            foreach (var file in files)
            {
                try
                {
                    File.Delete(file);
                    Console.WriteLine("Deleted: " + file);
                }
                catch (Exception ex)
                {
                    // Handle exceptions as needed (for example, logging).
                    Console.WriteLine("Error deleting file: " + file + "\nException: " + ex.Message);
                }
            }
        }

        public async Task DeleteAllImagesAsync(string directoryPath, IProgress<int> progress = null)
        {
            // Verify that the directory exists.
            if (!Directory.Exists(directoryPath))
            {
                Console.WriteLine("The specified directory does not exist: " + directoryPath);
                progress?.Report(100); // Report 100% if nothing to do.
                return;
            }

            // Define common image file extensions.
            string[] imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".ico" };

            // Get all files in the directory (non-recursively).
            var files = Directory.EnumerateFiles(directoryPath, "*.*", SearchOption.TopDirectoryOnly)
                                 .Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()))
                                 .ToList();

            int totalFiles = files.Count;
            if (totalFiles == 0)
            {
                // No files to process; immediately report completion.
                progress?.Report(100);
                return;
            }

            int processedFiles = 0;

            // Loop through each file, delete it, and update the progress.
            foreach (var file in files)
            {
                try
                {
                    File.Delete(file);
                    Console.WriteLine("Deleted: " + file);
                }
                catch (Exception ex)
                {
                    // Optionally handle exceptions (e.g., log the error)
                    Console.WriteLine("Error deleting file: " + file + "\nException: " + ex.Message);
                }

                processedFiles++;

                // Calculate progress percentage.
                int percentComplete = (int)((double)processedFiles / totalFiles * 100);

                // Report progress.
                progress?.Report(percentComplete);

                // Optionally, yield control so the UI can update. (Not strictly necessary if deletion is slow.)
                await Task.Yield();
            }
        }
    }
}
