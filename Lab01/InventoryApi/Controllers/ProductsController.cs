using InventoryApi.Helpers;
using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // ข้อ 1: GET /api/products
    [HttpGet]
    public ActionResult<List<Product>> GetAll()
    {
        var products = JsonDbHelper.Load();
        return Ok(products);
    }

    // ข้อ 2: GET /api/products/{id}
    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var products = JsonDbHelper.Load();
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound(new { message = $"ไม่พบสินค้า id = {id}" });

        return Ok(product);
    }

    // ข้อ 3: POST /api/products
    [HttpPost]
    public ActionResult<Product> Create([FromBody] Product input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            return BadRequest(new { message = "Name ห้ามว่าง" });
        if (input.Price < 0 || input.Stock < 0)
            return BadRequest(new { message = "Price และ Stock ต้องไม่ติดลบ" });

        var products = JsonDbHelper.Load();
        var newProduct = new Product
        {
            Id = products.Count == 0 ? 1 : products.Max(p => p.Id) + 1,
            Name = input.Name,
            Price = input.Price,
            Stock = input.Stock
        };

        products.Add(newProduct);
        JsonDbHelper.Save(products);

        return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
    }

    // ข้อ 4: PUT /api/products/{id}
    [HttpPut("{id}")]
    public ActionResult<Product> Replace(int id, [FromBody] Product input)
    {
        var products = JsonDbHelper.Load();
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound(new { message = $"ไม่พบสินค้า id = {id}" });

        if (string.IsNullOrWhiteSpace(input.Name))
            return BadRequest(new { message = "Name ห้ามว่าง" });
        if (input.Price < 0 || input.Stock < 0)
            return BadRequest(new { message = "Price และ Stock ต้องไม่ติดลบ" });

        product.Name = input.Name;
        product.Price = input.Price;
        product.Stock = input.Stock;

        JsonDbHelper.Save(products);
        return Ok(product);
    }

    // ข้อ 5: PATCH /api/products/{id}
    [HttpPatch("{id}")]
    public ActionResult<Product> Patch(int id, [FromBody] ProductPatchDto input)
    {
        var products = JsonDbHelper.Load();
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound(new { message = $"ไม่พบสินค้า id = {id}" });

        if (input.Name != null)
        {
            if (string.IsNullOrWhiteSpace(input.Name))
                return BadRequest(new { message = "Name ห้ามว่าง" });
            product.Name = input.Name;
        }
        if (input.Price != null)
        {
            if (input.Price < 0)
                return BadRequest(new { message = "Price ต้องไม่ติดลบ" });
            product.Price = input.Price.Value;
        }
        if (input.Stock != null)
        {
            if (input.Stock < 0)
                return BadRequest(new { message = "Stock ต้องไม่ติดลบ" });
            product.Stock = input.Stock.Value;
        }

        JsonDbHelper.Save(products);
        return Ok(product);
    }
}
