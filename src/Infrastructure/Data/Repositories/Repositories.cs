using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Product>> GetAllAsync() =>
        await _context.Products.Include(p => p.Items).ToListAsync();

    public async Task<Product?> GetByIdAsync(int id) =>
        await _context.Products.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product> AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        return product;
    }

    public Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        return Task.CompletedTask;
    }
}

public class ItemRepository : IItemRepository
{
    private readonly ApplicationDbContext _context;

    public ItemRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Item>> GetByProductIdAsync(int productId) =>
        await _context.Items.Where(i => i.ProductId == productId).ToListAsync();

    public async Task<Item?> GetByIdAsync(int id) =>
        await _context.Items.FindAsync(id);

    public async Task<Item> AddAsync(Item item)
    {
        await _context.Items.AddAsync(item);
        return item;
    }

    public Task UpdateAsync(Item item)
    {
        _context.Items.Update(item);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Item item)
    {
        _context.Items.Remove(item);
        return Task.CompletedTask;
    }
}
