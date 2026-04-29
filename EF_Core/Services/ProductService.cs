


using EF_Core.Data;
using EF_Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.products.ToListAsync();
    }
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.products.FindAsync(id);
    }
    public async Task<Product> CreateProductAsync(Product product)
    {
        await _context.products.AddAsync(product);
        await _context.SaveChangesAsync();

        return product;
    }
    public async Task<bool> UpdateProductAsync(int id,Product updateProduct)
    {
        var pro = await _context.products.FindAsync(id);

        if(pro is null) return false;

        pro.Name = updateProduct.Name;
        pro.Stock = updateProduct.Stock;
        pro.Description = updateProduct.Description;

        await _context.SaveChangesAsync();

        return true;

    }
}