using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Application.DTOs;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Products.Queries.GetAllProducts
{
    public class GetAllProductsQuery : IRequest<ApiResponse<List<ProductDto>>>
    {
    }
}
