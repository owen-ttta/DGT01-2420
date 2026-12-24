namespace InventoryApi.Models;

/// <summary>
/// Entity สำหรับตาราง Users ในฐานข้อมูล PostgreSQL (สร้างเองในขั้นที่ 3 ของ Lab 02)
/// </summary>
public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Staff";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation property: ผู้ใช้ 1 คนสามารถสร้างสินค้าได้หลายรายการ (1-to-Many)
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<ProductAttachment> UploadedAttachments { get; set; } = new List<ProductAttachment>();
}
