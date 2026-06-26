using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<ItemService> _logger;

    public ItemService(IUnitOfWork uow, IMapper mapper, ILogger<ItemService> logger)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<ItemDto>> GetByProductIdAsync(int productId)
    {
        await EnsureProductExistsAsync(productId);
        var items = await _uow.Items.GetByProductIdAsync(productId);
        return _mapper.Map<IEnumerable<ItemDto>>(items);
    }

    public async Task<ItemDto> GetByIdAsync(int productId, int itemId)
    {
        await EnsureProductExistsAsync(productId);
        var item = await _uow.Items.GetByIdAsync(itemId)
            ?? throw new NotFoundException(nameof(Item), itemId);
        return _mapper.Map<ItemDto>(item);
    }

    public async Task<ItemDto> CreateAsync(int productId, CreateItemDto dto)
    {
        await EnsureProductExistsAsync(productId);
        var item = new Item { ProductId = productId, Quantity = dto.Quantity };
        await _uow.Items.AddAsync(item);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ItemDto>(item);
    }

    public async Task<ItemDto> UpdateAsync(int productId, int itemId, UpdateItemDto dto)
    {
        await EnsureProductExistsAsync(productId);
        var item = await _uow.Items.GetByIdAsync(itemId)
            ?? throw new NotFoundException(nameof(Item), itemId);
        item.Quantity = dto.Quantity;
        await _uow.Items.UpdateAsync(item);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ItemDto>(item);
    }

    public async Task DeleteAsync(int productId, int itemId)
    {
        await EnsureProductExistsAsync(productId);
        var item = await _uow.Items.GetByIdAsync(itemId)
            ?? throw new NotFoundException(nameof(Item), itemId);
        await _uow.Items.DeleteAsync(item);
        await _uow.SaveChangesAsync();
    }

    private async Task EnsureProductExistsAsync(int productId)
    {
        var product = await _uow.Products.GetByIdAsync(productId);
        if (product is null) throw new NotFoundException(nameof(Product), productId);
    }
}
