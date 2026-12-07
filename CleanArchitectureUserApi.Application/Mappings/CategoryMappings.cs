using CleanArchitectureUserApi.Application.DTOs;
using CleanArchitectureUserApi.Domain.Entities;

namespace CleanArchitectureUserApi.Application.Mappings
{
    public static class CategoryMappings
    {
        public static CategoryDto ToDto(this Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,

                Name = category.Name,

                Description = category.Description,

                CreatedAt = category.CreatedAt,

                UpdatedAt = category.UpdatedAt
            };
        }
    }
}
