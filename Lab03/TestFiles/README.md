# ชุดไฟล์ทดสอบสำหรับ Lab 03 (`TestFiles/`)

ใช้โฟลเดอร์นี้เป็น **Working Directory** ของ Postman Desktop เมื่อรัน `Lab03_Judge.postman_collection.json` และใช้ทดสอบอัปโหลด/ดาวน์โหลดในคู่มือ `Lab03_Manual.html`

| ไฟล์ | ขนาด (bytes) | ลักษณะและเงื่อนไข | SHA-256 |
|---|---:|---|---|
| `hub/qc.png` | `13,806` | PNG ถูกต้อง (ป้าย `QC PASS - USB-C HUB`) · ใช้ทดสอบ `staff` อัปโหลดให้สินค้าตนเอง (`201`) | `c69991b5def4593ee84a8fed93ce777bcdbd57a48e85f53123a14c3e0d953a2b` |
| `keyboard/qc.png` | `17,618` | PNG ถูกต้อง ชื่อไฟล์ซ้ำ `qc.png` (ป้าย `QC PASS - MECHANICAL KEYBOARD`) · ใช้ทดสอบ `admin` อัปโหลดและตรวจว่าไม่ทับ `hub/qc.png` (`201`) | `a27fd8fe305307235408cd986c4b5cf40a8d6072d32c2b825a7d36978e6aace2` |
| `hub-recheck/qc.png` | `16,894` | PNG ถูกต้อง ชื่อไฟล์ซ้ำ `qc.png` (ป้าย `QC RE-CHECK - USB-C HUB (ADMIN)`) · ใช้ทดสอบ `admin` แนบให้สินค้าของ `staff` (`201` และ `staff` โหลดได้ `200`) | `8030b82d73bf64bbc48f4cfad2eb8e09b4053ec0d5f67e5d0290ef31f4e06ca4` |
| `exact-2mib.png` | `2,097,152` | PNG ถูกต้อง ขนาดพอดี `2 MiB` (`2 * 1024 * 1024`) · ใช้ทดสอบขอบเขตบนสุดที่ต้องรับได้ (`201`) | `f9848b9a75ef012e091f7ad71210f430553a380016c61414487ff1c2233f29ff` |
| `over-2mib.png` | `2,097,153` | PNG ถูกต้อง ขนาดเกิน `2 MiB` อยู่ `1` ไบต์ · ใช้ทดสอบการปฏิเสธขนาดเกินเพดาน (`400`) | `d4d80a57b8706a20a1d7de299ce062c313ae5962b5d418c2a35ab4a6a9f47d46` |
| `empty.png` | `0` | ไฟล์เปล่า `0` ไบต์ · ใช้ทดสอบการปฏิเสธไฟล์ว่าง (`400`) | `e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855` |
| `fake.png` | `51` | ไฟล์ข้อความ plain text เปลี่ยนนามสกุลเป็น `.png` (ไม่มี PNG magic bytes) · ใช้ทดสอบการตรวจลายเซ็นไฟล์ (`400`) | `04651131be225ec261892d426fa9952cfc3c75039e288ca2c85a74e816bbce54` |
| `note.txt` | `34` | ไฟล์ข้อความ `.txt` · ใช้ทดสอบนามสกุลที่ไม่อนุญาต (`400`) | `295ec4d068ac4bdd4273d3f951f997e89a47ad588abb7e7b5ddc97ac3bf24bc7` |
