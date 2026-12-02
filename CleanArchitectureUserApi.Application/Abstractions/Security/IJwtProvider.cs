using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitectureUserApi.Application.Abstractions.Security
{
    public interface IJwtProvider
    {
        string GenerateToken(string userId, string email, IList<string> roles);
    }
}
