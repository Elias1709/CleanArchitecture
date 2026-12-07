using CleanArchitectureUserApi.Domain.Entities;

namespace CleanArchitectureUserApi.Application.Abstractions.Persistence
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task<List<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);

        Task<(List<Product> Products, int TotalRecords)>
            GetPagedAsync(int pageNumber, int pageSize, string? name, string? brand);

        Task<bool> ExistsByCategoryAsync(Guid categoryId);
    }
}
