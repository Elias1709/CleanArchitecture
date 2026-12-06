using FluentValidation;

namespace CleanArchitectureUserApi.Application.Features.Products.Queries.GetPagedProducts
{
    public class GetPagedProductsValidator : AbstractValidator<GetPagedProductsQuery>
    {
        public GetPagedProductsValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThan(0);

            RuleFor(x => x.PageSize).GreaterThan(0).LessThanOrEqualTo(100);
        }
    }
}
