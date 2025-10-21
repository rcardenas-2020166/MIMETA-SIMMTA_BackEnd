using MIMETAWebAPI.Application.CreditInversion.DTO;
using MIMETAWebAPI.Application.CreditInversion.Interface;
using MIMETAWebAPI.Domain.Entities.CreditInversion;
using MIMETAWebAPI.Domain.Repository.CreditInversion;

namespace MIMETAWebAPI.Application.CreditInversion.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository) 
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync() 
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(p => new ProductDto {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductDescription = p.ProductDescription,
                MinAmount = p.MinAmount,
                MaxAmount = p.MaxAmount,
                MinInstallments = p.MinInstallments,
                MaxInstallments = p.MaxInstallments,
                PaymentFrequency = p.PaymentFrequency,
                InterestRate = p.InterestRate,
                LateFee = p.LateFee,
                ContractUrl = p.ContractUrl,
                Status = p.Status,
                DateCreated = p.DateCreated,
                DateModified = p.DateModified,
                IdUserCreated = p.IdUserCreated,
                IdUserModified = p.IdUserModified
            });
        }

        public async Task AddAsync(ProductDto product, int userId) 
        {
            var exists = await _productRepository.ExistsByNameAsync(product.ProductName);
            if (exists)
                throw new ApplicationException("Ya existe un Producto con ese nombre.");

            var newProduct = new Product
            {
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                MinAmount = product.MinAmount,
                MaxAmount = product.MaxAmount,
                MinInstallments = product.MinInstallments,
                MaxInstallments = product.MaxInstallments,
                PaymentFrequency = product.PaymentFrequency,
                InterestRate = product.InterestRate,
                LateFee = product.LateFee,
                ContractUrl = product.ContractUrl,
                Status = product.Status,
                IdUserCreated = userId
            };
            await _productRepository.AddAsync(newProduct);
        }

        public async Task DeleteAsync(int productId) 
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if(product is null)
                throw new ApplicationException("No se encontró el Producto para Eliminar.");
            
            await _productRepository.DeleteAsync(product);
        }

        public async Task UpdateAsync(int productId, ProductDto productDto, int userId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product is null)
                throw new ApplicationException("No se encontró el Producto para Actualizar.");

            var exists = await _productRepository.ExistsByNameExcludingIdAsync(productDto.ProductName, productId);
            if (exists)
                throw new ApplicationException("Ya existe un producto con ese nombre.");

            product.ProductName = productDto.ProductName;
            product.ProductDescription = productDto.ProductDescription;
            product.MinAmount = productDto.MinAmount;
            product.MaxAmount = productDto.MaxAmount;
            product.MinInstallments = productDto.MinInstallments;
            product.MaxInstallments = productDto.MaxInstallments;
            product.PaymentFrequency = productDto.PaymentFrequency;
            product.InterestRate = productDto.InterestRate;
            product.LateFee = productDto.LateFee;
            product.ContractUrl = productDto.ContractUrl;
            product.Status = productDto.Status;
            product.IdUserModified = userId;
            
            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            product.DateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);

            await _productRepository.UpdateAsync(product);
        }
    }
}
