using CleanArchitectureUserApi.Application.Abstractions.Identity;
using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Domain.Entities;
using CleanArchitectureUserApi.Application.Common.Constants;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Auth.Register
{
    public class RegisterHandler : IRequestHandler<RegisterCommand, ApiResponse<Guid>>
    {
        private readonly IIdentityService _identityService;
        private readonly IUserRepository _userRepository;
        public RegisterHandler(IIdentityService identityService, IUserRepository userRepository)
        {
            _identityService = identityService;
            _userRepository = userRepository;
        }
        public async Task<ApiResponse<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = await _identityService.RegisterAsync(request.Email, request.Password, Roles.Usuario);

            if (!result.Succeeded)
            {
                return new ApiResponse<Guid>(false, result.Error ?? "No fue posible registrar el usuario.", Guid.Empty);
            }

            var user = new User(
                request.Nombres,
                request.Apellidos,
                request.Telefono,
                request.Email,
                request.Direccion,
                result.UserId!);

            await _userRepository.AddAsync(user);

            return new ApiResponse<Guid>(true, "Usuario registrado correctamente.", user.Id);
        }
    }
}
