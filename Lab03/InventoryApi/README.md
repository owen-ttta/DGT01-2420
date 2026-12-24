# Lab 03 · Inventory API

เริ่มที่ [คู่มือ Lab 03 ขั้น 1](../Lab/Lab03_Manual.html#step1) ใช้โฟลเดอร์นี้เป็นโปรเจกต์ใหม่ได้เลย มี Users, Products, JWT และสิทธิ์จาก Lab 02 แล้ว เก็บ `Lab/` และ `Starter/` ไว้ข้างกัน

## ก่อนเริ่ม

เปิด PowerShell ในโฟลเดอร์ที่มี `InventoryApi.csproj` ตรวจว่าใช้ .NET 10 SDK และ dotnet-ef 10.x

```powershell
dotnet --version
dotnet ef --version
dotnet build
```

ก่อนเข้าแล็บ ตรวจว่ามีโควตาสร้างโปรเจกต์ Supabase ฟรี และลงชื่อเข้าใช้ Postman Desktop เพื่อเปิด Collections ใน Workspace ส่วนตัวได้ หากโควตาเต็มหรือเครือข่ายขัดข้อง ให้แจ้งผู้สอนและดูแผนสำรองในคู่มือขั้น 1.2

สร้างโปรเจกต์ Supabase ว่างของตนเอง ที่ Data access เอาเครื่องหมายถูกออกจาก Enable Data API รอจน Healthy แล้วเลือก Connect → Direct (Connection string) → Session pooler พอร์ต 5432 ดู Connection parameters แล้วใช้คำสั่ง PowerShell ในหัวข้อ 1.2 ตั้ง `ConnectionStrings:DefaultConnection` ผ่าน `dotnet user-secrets` ตัวโปรเจกต์มี `UserSecretsId` อยู่แล้ว

รัน `dotnet ef dbcontext info` ก่อน ตรวจว่า Data source ตรงกับ host ของ pooler และ Database name เป็น `postgres` จากนั้นรันทีละบรรทัด เมื่อ `database update` จบด้วย `Done.` ให้ตรวจตาราง `__EFMigrationsHistory` ใน Table Editor ของโปรเจกต์แล็บแล้วค่อยรัน API

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run --urls http://localhost:5050
```

สร้าง `InitialCreate` ครั้งเดียว ถ้ามี migration แล้วให้เริ่มที่ `database update` ตรวจสินค้าและเข้าสู่ระบบตามหัวข้อ 1.3 จดรหัสฮับและคีย์บอร์ด กด Ctrl+C หยุด API ก่อนเริ่มขั้น 2

## ระหว่างทำ

1. [ขั้น 2](../Lab/Lab03_Manual.html#step2) เพิ่ม ProductAttachment สร้าง migration ที่สอง `AddProductAttachments` และกันลบสินค้าที่มีไฟล์ด้วย `409`
2. [ขั้น 3](../Lab/Lab03_Manual.html#step3) ทำ Storage, DTO, Service และ Controller ให้ Upload ส่ง `201` พร้อม Location ใช้ Download ชั่วคราวเพื่อสร้างเส้นทาง เก็บภาพก่อนและหลังทดสอบไฟล์ที่ถูกปฏิเสธ
3. [ขั้น 4](../Lab/Lab03_Manual.html#step4) แทนที่ Download ชั่วคราวด้วยเมธอดที่ส่งไฟล์จริง แล้วทดสอบหลังรีสตาร์ต
4. [ขั้น 5](../Lab/Lab03_Manual.html#step5) เปิด [Judge](../Lab/Lab03_Judge.postman_collection.json) ใน Postman Desktop ตั้ง Working Directory ให้ตรงกับ [TestFiles](../Lab/TestFiles/README.md) เลือก No Environment เปิด Keep variable values รัน Folders 1–4 ตามลำดับในรอบเดียว (24 คำขอ 41 assertions) หยุดแล้วเปิด API ใหม่ จากนั้นกด New Run ใน Collection เดิมและเลือกเฉพาะ 5.1–5.3 (3 คำขอ 6 assertions)

อย่าใส่รหัสผ่านฐานข้อมูลหรือ Token ในไฟล์ส่งงาน หากใช้บัญชี Windows ร่วมกัน ให้ทำตามขั้นตอนล้างค่าหลังส่งงานในคู่มือ
