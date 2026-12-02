using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;
using CleanArchitectureUserApi.Application.DTOs;

namespace CleanArchitectureUserApi.Application.Features.Auth.Login
{
    public class LoginCommand : IRequest<ApiResponse<LoginResponseDto>>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
