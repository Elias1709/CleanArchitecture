using CleanArchitectureUserApi.Application.Abstractions.Identity;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Auth.RemoveRole
{
    public class RemoveRoleHandler : IRequestHandler<RemoveRoleCommand, ApiResponse<bool>>
    {
        private readonly IIdentityService _identityService;
        public RemoveRoleHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public async Task<ApiResponse<bool>> Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
        {
            var removed = await _identityService.RemoveRoleAsync(request.Email, request.Role);

            if (!removed)
            {
                return new ApiResponse<bool>(false, Messages.RoleNoRemoved, false);
            }

            return new ApiResponse<bool>(true, Messages.RoleRemoved, true);
        }
    }
}
