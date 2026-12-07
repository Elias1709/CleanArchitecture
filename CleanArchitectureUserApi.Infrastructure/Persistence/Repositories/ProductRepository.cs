using CleanArchitectureUserApi.Application.Abstractions.Persistence;
using CleanArchitectureUserApi.Domain.Entities;
using CleanArchitectureUserApi.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureUserApi.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _context.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(x => x.Category)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<Product> Products, int TotalRecords)>GetPagedAsync(int pageNumber, int pageSize, string? name, string? brand)
        {
            IQueryable<Product> query = _context.Products.Include(x => x.Category);

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(x => x.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                query = query.Where(x => x.Brand.Contains(brand));
            }

            var totalRecords = await query.CountAsync();

            var products = await query.OrderBy(x => x.Name).Skip((pageNumber - 1) * pageSize)
                                                           .Take(pageSize)
                                                           .ToListAsync();

            return (products, totalRecords);
        }

        public async Task<bool> ExistsByCategoryAsync(Guid categoryId)
        {
            return await _context.Products.AnyAsync(x => x.CategoryId == categoryId);
        }
    }
}
