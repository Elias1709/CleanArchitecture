using FluentValidation;

namespace CleanArchitectureUserApi.Application.Features.Categories.Queries.GetPagedCategories
{
    public class GetPagedCategoriesValidator : AbstractValidator<GetPagedCategoriesQuery>
    {
        public GetPagedCategoriesValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThan(0);

            RuleFor(x => x.PageSize).GreaterThan(0).LessThanOrEqualTo(100);
        }
    }
}
