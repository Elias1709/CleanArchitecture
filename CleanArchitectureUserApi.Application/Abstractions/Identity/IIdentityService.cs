using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitectureUserApi.Application.Abstractions.Identity
{
    public interface IIdentityService
    {
        Task<(bool Succeeded, string? Error, string? UserId)> RegisterAsync(string email, string password, string role);
        Task<bool> LoginAsync(string email, string password);
        Task<string?> GetUserIdByEmailAsync(string email);
        Task<IList<string>> GetRolesAsync(string email);
        Task<bool> AssignRoleAsync(string email, string role);
        Task<List<string>> GetUserRolesAsync(string email);
        Task<bool> RemoveRoleAsync(string email, string role);
    }
}
