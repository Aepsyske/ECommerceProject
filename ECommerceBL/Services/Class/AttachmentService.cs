using ECommerceBL.Services.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Class
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string[] allowedextensions = { ".jpg", ".jpeg", ".png" };
        private readonly long MaxFileSize = 5 * 1024 * 1025; // 5 * 1024 = 5KB * 1025 = 5MB
        private readonly IWebHostEnvironment _webhost; // Double Click On The Solution And Add <ItemGroup> <FrameworkReference Include = "Microsoft.AspNetCore.App" /> </ ItemGroup >

        public AttachmentService(IWebHostEnvironment webhost)
        {
            _webhost = webhost;
        }
        public string? Upload(string folderName, IFormFile file)
        {
            try
            {
                if (folderName is null || file is null || file.Length == 0) return null;
                if (file.Length > MaxFileSize) return null;
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedextensions.Contains(extension)) return null;

                var folderPath = Path.Combine(_webhost.WebRootPath, "images", folderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                var fileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(folderPath, fileName);
                using var fileStream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(fileStream);
                return $"/images/{folderName}/{fileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed To Upload File In Folder {folderName}, Error {ex}.");
                return null;
            }
        }
        public bool Delete(string fileName, string folderName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;
                var pathFile = Path.Combine(_webhost.WebRootPath, "images", folderName, fileName);
                if (File.Exists(pathFile))
                {
                    File.Delete(pathFile);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed To Delete File {fileName} In Folder {folderName}, Error {ex}");
                return false;
            }
        }
    }
}
