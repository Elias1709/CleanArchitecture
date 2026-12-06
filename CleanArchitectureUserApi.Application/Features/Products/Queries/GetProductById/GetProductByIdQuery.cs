using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Application.DTOs;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Products.Queries.GetProductById
{
    public class GetProductByIdQuery : IRequest<ApiResponse<ProductDto>>
    {
        public Guid Id { get; set; }
    }
}
