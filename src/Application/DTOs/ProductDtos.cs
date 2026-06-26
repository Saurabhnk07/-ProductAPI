namespace Application.DTOs;

public record ProductDto(
    int Id,
    string ProductName,
    string CreatedBy,
    DateTime CreatedOn,
    string? ModifiedBy,
    DateTime? ModifiedOn,
    IEnumerable<ItemDto> Items
);

public record CreateProductDto(string ProductName);

public record UpdateProductDto(string ProductName);

public record ItemDto(int Id, int ProductId, int Quantity);

public record CreateItemDto(int Quantity);

public record UpdateItemDto(int Quantity);
