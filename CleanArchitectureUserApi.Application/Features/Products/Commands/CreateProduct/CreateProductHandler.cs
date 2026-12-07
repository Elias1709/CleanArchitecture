using CleanArchitectureUserApi.Application.Abstractions.Files;
using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Responses;
using CleanArchitectureUserApi.Domain.Entities;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, ApiResponse<Guid>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileStorageService _fileStorageService;

        public CreateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
            //_fileStorageService = fileStorageService;
        }
        public async Task<ApiResponse<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {            
            var product = new Product(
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

            await _productRepository.AddAsync(product);

            return new ApiResponse<Guid>(true, Messages.ResourceCreated, product.Id);
        }
    }
}
