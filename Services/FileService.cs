using Simple_Chat_App.Models;

namespace Simple_Chat_App.Services
{
    public class FileService
    {
        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
        private static readonly string[] AllowedFileExtensions = { ".pdf", ".txt", ".docx", ".xlsx", ".zip", ".rar" };

        public static bool IsFileSizeValid(long fileSize)
        {
            return fileSize > 0 && fileSize <= MaxFileSize;
        }

        public static bool IsImageFile(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            return AllowedImageExtensions.Contains(extension);
        }

        public static bool IsAllowedFileType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            return AllowedImageExtensions.Contains(extension) || AllowedFileExtensions.Contains(extension);
        }

        public static async Task<FileMessage?> CreateFileMessageAsync(string filePath, string username)
        {
            try
            {
                if (!File.Exists(filePath))
                    return null;

                var fileInfo = new FileInfo(filePath);

                if (!IsFileSizeValid(fileInfo.Length))
                {
                    MessageBox.Show($"File size exceeds the maximum limit of {MaxFileSize / (1024 * 1024)} MB.", 
                        "File Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                if (!IsAllowedFileType(fileInfo.Name))
                {
                    MessageBox.Show("This file type is not allowed.", 
                        "Invalid File Type", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                var fileData = await File.ReadAllBytesAsync(filePath);

                var fileMessage = new FileMessage
                {
                    Username = username,
                    FileName = fileInfo.Name,
                    FileType = fileInfo.Extension,
                    FileData = fileData,
                    FileSize = fileInfo.Length,
                    Timestamp = DateTime.Now,
                    IsImage = IsImageFile(fileInfo.Name)
                };

                return fileMessage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading file: {ex.Message}", 
                    "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static async Task<bool> SaveFileAsync(FileMessage fileMessage, string? customPath = null)
        {
            try
            {
                string savePath;
                
                if (customPath != null)
                {
                    savePath = customPath;
                }
                else
                {
                    var downloadsPath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "ChatApp Downloads"
                    );

                    if (!Directory.Exists(downloadsPath))
                    {
                        Directory.CreateDirectory(downloadsPath);
                    }

                    // Dosya adı çakışmasını önle
                    var fileName = fileMessage.FileName;
                    var fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                    var extension = Path.GetExtension(fileName);
                    var counter = 1;

                    savePath = Path.Combine(downloadsPath, fileName);
                    while (File.Exists(savePath))
                    {
                        fileName = $"{fileNameWithoutExt}_{counter}{extension}";
                        savePath = Path.Combine(downloadsPath, fileName);
                        counter++;
                    }
                }

                await File.WriteAllBytesAsync(savePath, fileMessage.FileData);
                
                MessageBox.Show($"File saved successfully:\n{savePath}", 
                    "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", 
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        public static Image? ByteArrayToImage(byte[] byteArray)
        {
            try
            {
                using (var ms = new MemoryStream(byteArray))
                {
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
