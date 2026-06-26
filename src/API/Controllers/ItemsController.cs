using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/products/{productId:int}/items")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService) => _itemService = itemService;

    /// <summary>Get all items for a product</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(int productId) =>
        Ok(await _itemService.GetByProductIdAsync(productId));

    /// <summary>Get a specific item for a product</summary>
    [HttpGet("{itemId:int}")]
    public async Task<IActionResult> GetById(int productId, int itemId) =>
        Ok(await _itemService.GetByIdAsync(productId, itemId));

    /// <summary>Create an item for a product</summary>
    [HttpPost]
    public async Task<IActionResult> Create(int productId, [FromBody] CreateItemDto dto)
    {
        var item = await _itemService.CreateAsync(productId, dto);
        return CreatedAtAction(nameof(GetById), new { productId, itemId = item.Id }, item);
    }

    /// <summary>Update an item</summary>
    [HttpPut("{itemId:int}")]
    public async Task<IActionResult> Update(int productId, int itemId, [FromBody] UpdateItemDto dto) =>
        Ok(await _itemService.UpdateAsync(productId, itemId, dto));

    /// <summary>Delete an item</summary>
    [HttpDelete("{itemId:int}")]
    public async Task<IActionResult> Delete(int productId, int itemId)
    {
        await _itemService.DeleteAsync(productId, itemId);
        return NoContent();
    }
}
