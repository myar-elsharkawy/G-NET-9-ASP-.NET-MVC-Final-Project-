using GymManagment.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly ILogger<AttachmentService> _logger;
        private readonly long _maxFileSize = 5 * 1024 * 1024;
        private readonly string[] _allowedExt = { ".jpg", ".png", ".jpeg" };
        private readonly IWebHostEnvironment _env;
        public AttachmentService(ILogger<AttachmentService> logger ,  IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;

        }

        public bool Delete(string fileName, string folderName)
        {
            var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            try
            {
                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed To Delete File");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName) {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;

            var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            if (!File.Exists(fullPath)) return null;

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            var ext = Path.GetExtension(fullPath).ToLower();
            var content = ext switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ =>
                "application/octet-stream"
            };
            return (stream, content);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null; ;

            if(fileStream.Length > _maxFileSize)
            {
                _logger.LogError($"File Rejected : Too Large {fileStream.Length} Bytes");
                return null;
            }

            var extension = Path.GetExtension(fileName);

            if(string.IsNullOrWhiteSpace(extension) || !_allowedExt.Contains(extension))
            {
                _logger.LogError($"file rejected");
                return null;
            }

            // locate folder (membersPhoto)

            var uploadsFolder = Path.Combine(_env.ContentRootPath , folderName);
            Directory.CreateDirectory(uploadsFolder);

            // if folder exist return it and if not create it 
            var storedFileName = $"{Guid.NewGuid()}{fileName}";
            var filePath = Path.Combine(uploadsFolder, storedFileName);

            try
            {
                using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex) {
                _logger.LogError("Failed to Upload Photo");
                return null;
            }
        }
    }
}
