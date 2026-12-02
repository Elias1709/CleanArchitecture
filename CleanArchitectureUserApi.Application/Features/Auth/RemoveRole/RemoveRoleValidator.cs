using FluentValidation;

namespace CleanArchitectureUserApi.Application.Features.Auth.RemoveRole
{
    public class RemoveRoleValidator : AbstractValidator<RemoveRoleCommand>
    {
        public RemoveRoleValidator()
        {
            RuleFor(x => x.Email).NotEmpty()
                                 .EmailAddress();

            RuleFor(x => x.Role).NotEmpty();
        }
    }
}
