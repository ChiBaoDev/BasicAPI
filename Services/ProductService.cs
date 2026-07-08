using BasicAPI.Dtos;
using BasicAPI.Models;
using BasicAPI.Repositories;

namespace BasicAPI.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }
    public async Task<List<ProductResponseDto>> GetAllAsync()
{
    var products = await _repository.GetAllAsync();

    return products.Select(x => new ProductResponseDto
    {
        Id = x.Id,
        Name = x.Name,
        Price = x.Price
    }).ToList();
}
}