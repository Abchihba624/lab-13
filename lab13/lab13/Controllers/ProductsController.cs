using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using lab13.Models;

namespace lab13.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Требует аутентификации для всех методов
public class ProductsController : ControllerBase
{
    private static List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Ноутбук", Description = "Игровой ноутбук", Price = 50000 },
        new Product { Id = 2, Name = "Мышь", Description = "Беспроводная мышь", Price = 1500 },
        new Product { Id = 3, Name = "Клавиатура", Description = "Механическая клавиатура", Price = 3000 }
    };

    // GET: api/products
    [HttpGet]
    public IActionResult GetProducts()
    {
        // Доступно всем аутентифицированным пользователям
        return Ok(_products);
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")] // Только для Admin и Manager
    public IActionResult CreateProduct([FromBody] Product product)
    {
        if (product == null)
        {
            return BadRequest();
        }

        product.Id = _products.Count + 1;
        _products.Add(product);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")] // Только для Admin и Manager
    public IActionResult UpdateProduct(int id, [FromBody] Product product)
    {
        if (product == null || id != product.Id)
        {
            return BadRequest();
        }

        var existingProduct = _products.FirstOrDefault(p => p.Id == id);
        if (existingProduct == null)
        {
            return NotFound();
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;

        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // Только для Admin
    public IActionResult DeleteProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        _products.Remove(product);
        return NoContent();
    }
}