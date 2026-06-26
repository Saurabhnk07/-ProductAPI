using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto, string username);
    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string username);
    Task DeleteAsync(int id);
}

public interface IItemService
{
    Task<IEnumerable<ItemDto>> GetByProductIdAsync(int productId);
    Task<ItemDto> GetByIdAsync(int productId, int itemId);
    Task<ItemDto> CreateAsync(int productId, CreateItemDto dto);
    Task<ItemDto> UpdateAsync(int productId, int itemId, UpdateItemDto dto);
    Task DeleteAsync(int productId, int itemId);
}

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    Task RegisterAsync(RegisterDto dto);
    Task RevokeTokenAsync(string refreshToken);
}
