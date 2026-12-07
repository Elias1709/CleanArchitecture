using FluentValidation;

namespace CleanArchitectureUserApi.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);

            RuleFor(x => x.Description).NotEmpty();

            RuleFor(x => x.Brand).NotEmpty();

            RuleFor(x => x.Model).NotEmpty();

            RuleFor(x => x.Price).GreaterThan(0);

            RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);

            RuleFor(x => x.CategoryId).NotEmpty();
        }
    }
}
