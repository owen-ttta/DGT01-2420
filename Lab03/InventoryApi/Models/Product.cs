namespace InventoryApi.Models;

/// <summary>
/// Entity สำหรับตาราง Products ใน PostgreSQL (เก็บข้อมูลสินค้าและเชื่อม CreatedByUserId เป็น FK ไปยัง Users)
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    // Foreign Key ชี้ไปยัง Users.Id เพื่อระบุเจ้าของสินค้า (ใช้ตรวจ Resource Ownership)
    public int? CreatedByUserId { get; set; }
    public AppUser? CreatedByUser { get; set; }

    public ICollection<ProductAttachment> Attachments { get; set; } = new List<ProductAttachment>();
}

// ห้ามรับ CreatedByUserId จาก JSON body ของ client (ต้องอ่านจาก JWT claim "sub" บนเซิร์ฟเวอร์เท่านั้น)
public sealed record ProductInput(string? Name, decimal? Price, int? Stock);

// DTO ขาออก ป้องกันการ serialize navigation property (CreatedByUser) หรือข้อมูลลับใน AppUser ออกไป
public sealed record ProductResponse(int Id, string Name, decimal Price, int Stock, int? CreatedByUserId);
