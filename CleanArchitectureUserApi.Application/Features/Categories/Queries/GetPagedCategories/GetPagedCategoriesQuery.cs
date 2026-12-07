using CleanArchitectureUserApi.Application.Common.Pagination;
using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Application.DTOs;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Categories.Queries.GetPagedCategories
{
    public class GetPagedCategoriesQuery : IRequest<ApiResponse<PagedResult<CategoryDto>>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Name { get; set; }
    }
}
