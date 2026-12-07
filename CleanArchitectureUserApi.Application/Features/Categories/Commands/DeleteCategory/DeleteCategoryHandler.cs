using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Responses;
using MediatR;

namespace CleanArchitectureUserApi.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, ApiResponse<bool>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        public DeleteCategoryHandler(ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }
        public async Task<ApiResponse<bool>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);

            if (category is null)
            {
                return new ApiResponse<bool>(false, Messages.ResourceNotFound, false);
            }

            var hasProducts = await _productRepository.ExistsByCategoryAsync(request.Id);

            if (hasProducts)
            {
                return new ApiResponse<bool>(false, Messages.ResourceHasDependencies, false);
            }

            await _categoryRepository.DeleteAsync(category);

            return new ApiResponse<bool>(true, Messages.ResourceDeleted, true);
        }
    }
}
