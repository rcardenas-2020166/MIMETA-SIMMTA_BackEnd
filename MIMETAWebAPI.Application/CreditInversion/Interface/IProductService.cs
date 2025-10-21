using MIMETAWebAPI.Application.CreditInversion.DTO;

namespace MIMETAWebAPI.Application.CreditInversion.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task UpdateAsync(int productId, ProductDto productDto, int userId);
        Task DeleteAsync(int productId);
        Task AddAsync(ProductDto productDto, int userId);
    }
}
