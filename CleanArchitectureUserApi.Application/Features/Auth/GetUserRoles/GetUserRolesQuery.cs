using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Auth.GetUserRoles
{
    public class GetUserRolesQuery : IRequest<ApiResponse<List<string>>>
    {
        public string Email { get; set; } = string.Empty;
    }
}
