using CleanArchitectureUserApi.Application.Abstractions.Identity;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Auth.GetUserRoles
{
    public class GetUserRolesHandler : IRequestHandler<GetUserRolesQuery, ApiResponse<List<string>>>
    {
        private readonly IIdentityService _identityService;
        public GetUserRolesHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<ApiResponse<List<string>>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
        {
            var roles = await _identityService.GetUserRolesAsync(request.Email);

            return new ApiResponse<List<string>>(true, Messages.ResourceFound, roles);
        }
    }
}
