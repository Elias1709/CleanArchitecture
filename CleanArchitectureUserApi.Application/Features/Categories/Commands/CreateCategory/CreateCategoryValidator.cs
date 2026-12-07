using FluentValidation;

namespace CleanArchitectureUserApi.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);

            RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        }
    }
}
