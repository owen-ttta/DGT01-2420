using System.Security.Claims;
using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(AppDbContext context) : ControllerBase
{
    private const int MaxNameLength = 120;
    private const decimal MaxPrice = 9_999_999_999.99m;
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<ProductResponse>>> GetAll()
    {
        var products = await context.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Stock, p.CreatedByUserId))
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var product = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(product));
    }

    [HttpPost]
    [Authorize(Policy = "ManageInventory")]
    public async Task<ActionResult<ProductResponse>> Create(ProductInput input)
    {
        if (!TryNormalizeInput(input.Name, input.Price, input.Stock, out var name, out var price, out var stock))
        {
            return InvalidProduct();
        }

        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        var product = new Product
        {
            Name = name,
            Price = price,
            Stock = stock,
            CreatedByUserId = currentUserId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToResponse(product));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "ManageInventory")]
    public async Task<ActionResult<ProductResponse>> Replace(int id, ProductInput input)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        if (!CanModify(product))
        {
            return Forbid();
        }

        if (!TryNormalizeInput(input.Name, input.Price, input.Stock, out var name, out var price, out var stock))
        {
            return InvalidProduct();
        }

        product.Name = name;
        product.Price = price;
        product.Stock = stock;

        await context.SaveChangesAsync();
        return Ok(ToResponse(product));
    }

    [HttpPatch("{id:int}")]
    [Authorize(Policy = "ManageInventory")]
    public async Task<ActionResult<ProductResponse>> Patch(int id, ProductInput input)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        if (!CanModify(product))
        {
            return Forbid();
        }

        if (!TryNormalizeInput(
            input.Name ?? product.Name,
            input.Price ?? product.Price,
            input.Stock ?? product.Stock,
            out var name,
            out var price,
            out var stock))
        {
            return InvalidProduct();
        }

        product.Name = name;
        product.Price = price;
        product.Stock = stock;

        await context.SaveChangesAsync();
        return Ok(ToResponse(product));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "ManageInventory")]
    public async Task<ActionResult> Delete(int id)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        if (!CanModify(product))
        {
            return Forbid();
        }

        var hasAttachments = await context.ProductAttachments
            .AnyAsync(a => a.ProductId == id);
        if (hasAttachments)
        {
            return Conflict(new { message = "Cannot delete a product that still has attachments." });
        }

        context.Products.Remove(product);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private int? GetCurrentUserId()
    {
        var sub = User.FindFirstValue("sub");
        return int.TryParse(sub, out var userId) ? userId : null;
    }

    private bool CanModify(Product product)
    {
        if (User.IsInRole("Admin"))
        {
            return true;
        }

        var currentUserId = GetCurrentUserId();
        return currentUserId is not null && product.CreatedByUserId == currentUserId;
    }

    private static bool TryNormalizeInput(
        string? rawName,
        decimal? rawPrice,
        int? rawStock,
        out string name,
        out decimal price,
        out int stock)
    {
        if (string.IsNullOrWhiteSpace(rawName) ||
            rawPrice is not decimal validPrice || validPrice < 0 || validPrice > MaxPrice ||
            rawStock is not int validStock || validStock < 0)
        {
            name = string.Empty;
            price = 0m;
            stock = 0;
            return false;
        }

        var trimmedName = rawName.Trim();
        if (trimmedName.Length > MaxNameLength)
        {
            name = string.Empty;
            price = 0m;
            stock = 0;
            return false;
        }

        name = trimmedName;
        price = validPrice;
        stock = validStock;
        return true;
    }

    private BadRequestObjectResult InvalidProduct() =>
        BadRequest($"Provide a name (1-{MaxNameLength} chars), price between 0 and {MaxPrice}, and non-negative stock.");

    private static ProductResponse ToResponse(Product product) =>
        new(product.Id, product.Name, product.Price, product.Stock, product.CreatedByUserId);
}
