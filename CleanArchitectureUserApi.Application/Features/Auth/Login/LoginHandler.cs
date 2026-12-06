using CleanArchitectureUserApi.Application.Abstractions.Identity;
using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;
using CleanArchitectureUserApi.Application.Abstractions.Security;
using CleanArchitectureUserApi.Application.DTOs;
using CleanArchitectureUserApi.Application.Common.Constants;

namespace CleanArchitectureUserApi.Application.Features.Auth.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, ApiResponse<LoginResponseDto>>
    {
        private readonly IIdentityService _identityService;
        private readonly IJwtProvider _jwtProvider;
        public LoginHandler(IIdentityService identityService, IJwtProvider jwtProvider)
        {
            _identityService = identityService;
            _jwtProvider = jwtProvider;
        }
        public async Task<ApiResponse<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var loginSucceeded = await _identityService.LoginAsync(request.Email, request.Password);

            if (!loginSucceeded)
            {
                return new ApiResponse<LoginResponseDto>(false, Messages.InvalidCredentials, null);
            }

            var userId = await _identityService.GetUserIdByEmailAsync(request.Email);

            var roles = await _identityService.GetRolesAsync(request.Email);

            var token = _jwtProvider.GenerateToken(userId!, request.Email, roles);

            return new ApiResponse<LoginResponseDto>(true, Messages.LoginSuccess,
                new LoginResponseDto
                {
                    Token = token
                });
        }
    }
}
