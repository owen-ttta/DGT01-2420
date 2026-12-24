# InventoryApi

Web API สำหรับจัดการสินค้าคงคลัง (Inventory) เขียนด้วย ASP.NET Core (.NET 8) เก็บข้อมูลในไฟล์ `db.json`

## สิ่งที่ต้องติดตั้ง

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

ตรวจสอบว่าติดตั้งแล้ว:

```bash
dotnet --version
```

## วิธีรัน

```bash
git clone https://github.com/owen-ttta/InventoryApi.git
cd InventoryApi
dotnet restore
dotnet run
```

เมื่อรันสำเร็จ API จะเปิดที่ **http://localhost:5050**

> ⚠️ ต้องรันคำสั่ง `dotnet run` จากในโฟลเดอร์โปรเจกต์ (โฟลเดอร์ที่มี `db.json`) เพราะโปรแกรมอ่าน/เขียนไฟล์ `db.json` จากโฟลเดอร์ปัจจุบัน

ถ้าต้องการรันแบบ HTTPS:

```bash
dotnet run --launch-profile https
```

(เปิดที่ https://localhost:7236 — ครั้งแรกอาจต้องรัน `dotnet dev-certs https --trust`)

## ทดสอบ API

### Swagger UI

เปิดเบราว์เซอร์ไปที่ http://localhost:5050/swagger เพื่อดูและทดลองเรียก API ทั้งหมด

### Endpoints

| Method | Path                  | คำอธิบาย                             |
| ------ | --------------------- | ------------------------------------ |
| GET    | `/api/products`       | ดูสินค้าทั้งหมด                      |
| GET    | `/api/products/{id}`  | ดูสินค้าตาม id                       |
| POST   | `/api/products`       | เพิ่มสินค้าใหม่                      |
| PUT    | `/api/products/{id}`  | แก้ไขสินค้าทั้งหมดทุกฟิลด์           |
| PATCH  | `/api/products/{id}`  | แก้ไขสินค้าเฉพาะบางฟิลด์             |

### ตัวอย่างด้วย curl

```bash
# ดูสินค้าทั้งหมด
curl http://localhost:5050/api/products

# ดูสินค้า id = 1
curl http://localhost:5050/api/products/1

# เพิ่มสินค้า
curl -X POST http://localhost:5050/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"USB-C Hub","price":890,"stock":15}'

# แก้ไขทั้งหมด
curl -X PUT http://localhost:5050/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{"name":"Mechanical Keyboard RGB","price":2900,"stock":8}'

# แก้ไขบางฟิลด์
curl -X PATCH http://localhost:5050/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{"stock":5}'
```

หรือใช้ Postman ส่ง request ไปที่ URL เดียวกันได้ (ปิด HTTPS redirect ไว้แล้ว จึงเรียกผ่าน http ได้เลย)

### กฎการตรวจสอบข้อมูล

- `name` ห้ามว่าง
- `price` และ `stock` ต้องไม่ติดลบ
- ถ้าไม่พบ id จะตอบกลับ `404 Not Found`, ถ้าข้อมูลไม่ถูกต้องจะตอบกลับ `400 Bad Request`

## โครงสร้างโปรเจกต์

```
Controllers/ProductsController.cs   # endpoints ของสินค้า
Helpers/JsonDbHelper.cs             # อ่าน/เขียน db.json
Models/Product.cs                   # Product และ ProductPatchDto
db.json                             # ข้อมูลสินค้า
```
