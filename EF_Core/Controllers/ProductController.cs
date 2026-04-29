

using EF_Core.Models;
using EF_Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace EF_Core.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController :ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService= productService;
    }
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAllAsync()
    {
        return await _productService.GetAllAsync();
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if(product == null) return NotFound();

        return Ok(product);
    }
    [HttpPost]
    public async Task<IActionResult> CreateProductAsync(Product product)
    {
        var createdProduct = await _productService.CreateProductAsync(product);

        return Ok(createdProduct);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProductAsync(int id,Product product)
    {
        var updatedProduct = await _productService.UpdateProductAsync(id,product);

        if(!updatedProduct)
        {
            return NotFound();
        }

        return NoContent();
    }
}
