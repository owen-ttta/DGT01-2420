namespace InventoryApi.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

// DTO สำหรับโจทย์ข้อ 5 (PATCH) เพื่อรองรับการส่งข้อมูลมาเฉพาะบางฟิลด์
public class ProductPatchDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
}
