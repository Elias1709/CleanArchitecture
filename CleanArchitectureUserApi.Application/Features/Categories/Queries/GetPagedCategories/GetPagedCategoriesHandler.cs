using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Pagination;
using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Application.DTOs;
using CleanArchitectureUserApi.Application.Mappings;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Categories.Queries.GetPagedCategories
{
    public class GetPagedCategoriesHandler : IRequestHandler<GetPagedCategoriesQuery, ApiResponse<PagedResult<CategoryDto>>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetPagedCategoriesHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<ApiResponse<PagedResult<CategoryDto>>> Handle(GetPagedCategoriesQuery request, CancellationToken cancellationToken)
        {
            var (categories, totalRecords) = await _categoryRepository.GetPagedAsync(request.PageNumber, request.PageSize, request.Name);

            var categoryDtos = categories.Select(category => category.ToDto()).ToList();

            var pagedResult =
                new PagedResult<CategoryDto>
                {
                    Items = categoryDtos,

                    PageNumber = request.PageNumber,

                    PageSize = request.PageSize,

                    TotalRecords = totalRecords
                };

            return new ApiResponse<PagedResult<CategoryDto>>(true, Messages.ResourcesFound, pagedResult);
        }
    }
}
