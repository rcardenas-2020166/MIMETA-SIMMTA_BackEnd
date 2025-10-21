using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.CreditInversion;
using MIMETAWebAPI.Domain.Repository.CreditInversion;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.CreditInversion.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _appDbContext;

        public ProductRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _appDbContext.Product.ToListAsync();
        }

        public async Task AddAsync(Product product)
        {
            _appDbContext.Product.Add(product);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product) 
        {
            product.Status = 'I';
            _appDbContext.Product.Update(product);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Product?> GetByIdAsync(int productId) 
        {
            return await _appDbContext.Product.FindAsync(productId);
        }

        public async Task UpdateAsync(Product product) 
        {
            _appDbContext.Product.Update(product);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string productName)
        {
            return await _appDbContext.Product
                .AnyAsync(p => p.ProductName.ToLower() == productName.ToLower());
        }

        public async Task<bool> ExistsByNameExcludingIdAsync(string productName, int excludedId)
        {
            return await _appDbContext.Product
                .AnyAsync(p => p.ProductName.ToLower() == productName.ToLower() && p.ProductId != excludedId);
        }
    }
}
