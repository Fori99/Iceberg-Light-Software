using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceBerg_LED_Effects
{
    public class FileHandler
    {
        public async Task OpenFileInPathAsync(string directoryPath, string fileName)
        {
            try
            {
                // Ensure the directory exists
                if (!Directory.Exists(directoryPath))
                {
                    MessageBox.Show($"The directory '{directoryPath}' does not exist.");
                }

                // Construct the full file path
                string filePath = Path.Combine(directoryPath, fileName);

                // Ensure the file exists
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"The file '{fileName}' does not exist in the specified directory.");
                }

                // Open the file using the default system application
                await Task.Run(() =>
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true // Ensures the file opens with its associated app
                    });
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions
                MessageBox.Show($"Error opening file: {ex.Message}");
            }
        }
    }
}
