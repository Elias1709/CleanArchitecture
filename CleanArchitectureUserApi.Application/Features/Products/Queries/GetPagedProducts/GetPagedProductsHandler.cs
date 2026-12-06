using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Pagination;
using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Application.DTOs;
using CleanArchitectureUserApi.Application.Mappings;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Products.Queries.GetPagedProducts
{
    public class GetPagedProductsHandler : IRequestHandler<GetPagedProductsQuery, ApiResponse<PagedResult<ProductDto>>>
    {
        private readonly IProductRepository _productRepository;

        public GetPagedProductsHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ApiResponse<PagedResult<ProductDto>>> Handle(GetPagedProductsQuery request, CancellationToken cancellationToken)
        {
            var (products, totalRecords) = await _productRepository.GetPagedAsync(
              request.PageNumber,
              request.PageSize,
              request.Name,
              request.Brand);

            var productDtos = products.Select(product => product.ToDto()).ToList();

            var pagedResult = new PagedResult<ProductDto>
            {
                Items = productDtos,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = totalRecords
            };

            return new ApiResponse<PagedResult<ProductDto>>(true, Messages.ResourcesFound, pagedResult);
        }
    }
}
