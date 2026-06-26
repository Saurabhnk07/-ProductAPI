using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork uow, IMapper mapper, ILogger<ProductService> logger)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        _logger.LogInformation("Fetching all products");
        var products = await _uow.Products.GetAllAsync();
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        _logger.LogInformation("Fetching product {Id}", id);
        var product = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string username)
    {
        _logger.LogInformation("Creating product by {User}", username);
        var product = new Product
        {
            ProductName = dto.ProductName,
            CreatedBy = username,
            CreatedOn = DateTime.UtcNow
        };
        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string username)
    {
        _logger.LogInformation("Updating product {Id} by {User}", id, username);
        var product = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);

        product.ProductName = dto.ProductName;
        product.ModifiedBy = username;
        product.ModifiedOn = DateTime.UtcNow;

        await _uow.Products.UpdateAsync(product);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting product {Id}", id);
        var product = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        await _uow.Products.DeleteAsync(product);
        await _uow.SaveChangesAsync();
    }
}
