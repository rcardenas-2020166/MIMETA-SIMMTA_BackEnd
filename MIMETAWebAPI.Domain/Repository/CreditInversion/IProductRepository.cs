using MIMETAWebAPI.Domain.Entities.CreditInversion;

namespace MIMETAWebAPI.Domain.Repository.CreditInversion
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task<bool> ExistsByNameAsync(string productName);
        Task DeleteAsync(Product product);
        Task<Product?> GetByIdAsync(int productId);
        Task UpdateAsync(Product product);
        Task<bool> ExistsByNameExcludingIdAsync(string productName, int excludedProductId);
    }
}
