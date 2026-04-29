

using EF_Core.Models;

namespace EF_Core.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateProductAsync(Product product);
    Task<bool> UpdateProductAsync(int id , Product product);
    

    // Task<Product> CreateProductAsync(Product product);
    // Task<bool> UpdateProductAsync(int id,Product product);
    // Task<bool> DeleteProductAsync(int id);
}