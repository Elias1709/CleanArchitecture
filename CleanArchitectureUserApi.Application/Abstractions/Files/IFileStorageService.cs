using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitectureUserApi.Application.Abstractions.Files
{
    public interface IFileStorageService
    {
        Task<string> SaveImageAsync(Stream stream, string fileName);
        Task DeleteImageAsync(string imageUrl);
    }
}
