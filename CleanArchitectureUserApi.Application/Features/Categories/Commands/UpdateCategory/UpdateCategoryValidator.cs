using FluentValidation;

namespace CleanArchitectureUserApi.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);

            RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        }
    }
}
