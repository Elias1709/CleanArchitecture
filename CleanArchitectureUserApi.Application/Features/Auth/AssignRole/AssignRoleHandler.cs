using CleanArchitectureUserApi.Application.Abstractions.Identity;
using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Auth.AssignRole
{
    public class AssignRoleHandler : IRequestHandler<AssignRoleCommand, ApiResponse<bool>>
    {
        private readonly IIdentityService _identityService;
        public AssignRoleHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public async Task<ApiResponse<bool>> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
        {
            var assigned = await _identityService.AssignRoleAsync( request.Email, request.Role);

            if (!assigned)
            {
                return new ApiResponse<bool>(false, "No fue posible asignar el rol.", false);
            }

            return new ApiResponse<bool>(true, "Rol asignado correctamente.", true);
        }
    }
}
