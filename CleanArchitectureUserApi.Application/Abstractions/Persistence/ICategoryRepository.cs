using CleanArchitectureUserApi.Domain.Entities;

namespace CleanArchitectureUserApi.Application.Abstractions.Persistence
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(Guid id);
        Task<List<Category>> GetAllAsync();
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(Category category);
        Task<(List<Category> Categories, int TotalRecords)>GetPagedAsync(int pageNumber, int pageSize, string? name);
    }
}
