using FluentValidation;

namespace CleanArchitectureUserApi.Application.Features.Auth.AssignRole
{
    public class AssignRoleValidator : AbstractValidator<AssignRoleCommand>
    {
        public AssignRoleValidator()
        {
            RuleFor(x => x.Email) .NotEmpty()
                                  .EmailAddress();

            RuleFor(x => x.Role)  .NotEmpty();
        }
    }
}
