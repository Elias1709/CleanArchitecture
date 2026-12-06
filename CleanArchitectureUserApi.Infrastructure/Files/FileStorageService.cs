using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CleanArchitectureUserApi.Application.Abstractions.Files;
using Microsoft.AspNetCore.Http;

namespace CleanArchitectureUserApi.Infrastructure.Files
{
    public class FileStorageService : IFileStorageService
    {
        public async Task<string> SaveImageAsync(Stream stream, string fileName)
        {
            var extension = Path.GetExtension(fileName);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "imagenes");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var path = Path.Combine(folderPath, uniqueFileName);

            using var fileStream = new FileStream(path, FileMode.Create);

            await stream.CopyToAsync(fileStream);

            return $"/imagenes/{uniqueFileName}";
        }

        public async Task DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            if (imageUrl.StartsWith("/assets"))
                return;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), imageUrl.TrimStart('/'));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            await Task.CompletedTask;
        }
    }
}
