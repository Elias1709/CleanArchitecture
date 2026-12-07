using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ApiResponse<bool>>
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ApiResponse<bool>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);

            if (product is null)
            {
                return new ApiResponse<bool>(false, Messages.ResourceNotFound, false);
            }

            product.Update(
                request.Name,
                request.Description,
                request.Brand,
                request.Model,
                request.Price,
                request.Stock,
                request.CategoryId,
                request.ImageUrl1,
                request.ImageUrl2,
                request.ImageUrl3);

            await _productRepository.UpdateAsync(product);

            return new ApiResponse<bool>(true, Messages.ResourceUpdated, true);
        }
    }
}
