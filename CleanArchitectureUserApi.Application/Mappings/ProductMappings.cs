using CleanArchitectureUserApi.Application.DTOs;
using CleanArchitectureUserApi.Domain.Entities;

namespace CleanArchitectureUserApi.Application.Mappings
{
    public static class ProductMappings
    {
        public static ProductDto ToDto(this Product product)
        {
            return new ProductDto
            {
                Id = product.Id,

                Name = product.Name,
                Description = product.Description,

                Brand = product.Brand,
                Model = product.Model,

                Price = product.Price,
                Stock = product.Stock,

                ImageUrl1 = product.ImageUrl1,
                ImageUrl2 = product.ImageUrl2,
                ImageUrl3 = product.ImageUrl3,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name ?? string.Empty,

                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}
