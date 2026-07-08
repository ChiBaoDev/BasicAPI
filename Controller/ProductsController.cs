using Microsoft.AspNetCore.Mvc;
using BasicAPI.Models;

namespace BasicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop Dell", Price = 25000000 },
        new Product { Id = 2, Name = "MacBook Air", Price = 30000000 },
        new Product { Id = 3, Name = "Chuột Logitech", Price = 500000 },
        new Product { Id = 4, Name = "Bàn phím AKKO", Price = 1200000 },
        new Product { Id = 5, Name = "Màn hình LG", Price = 4500000 }
    };
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = products.FirstOrDefault(x => x.Id == id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }
    [HttpPost]
    public IActionResult Create(Product product)
    {
        product.Id = products.Max(x => x.Id) + 1;

        products.Add(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1)
    {
        const int pageSize = 2;

        var query = products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var result = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(result);
    }
}
