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
}