# IN4533 - BÀI TẬP 02: EduHub mini — Cơ sở dữ liệu PostgreSQL và REST API

- **Học phần**: Lập trình Back End (Mã học phần: IN4533)
- **Họ và tên**: Lê Hồng Gấm
- **MSSV**: 0024418359
- **Lớp**: ĐHCNTT24A-CS
- **Giảng viên hướng dẫn**: ThS. Nguyễn Tuấn Kiệt

---

## 1. Cấu trúc thư mục nộp bài
```text
IN4533-BTKiemTra-Ch02-0024418359/
├── sql/
│   ├── 01-schema.sql        # Tạo 3 bảng + ràng buộc PK tự tăng, FK, UNIQUE, CHECK
│   ├── 02-seed.sql          # Chèn dữ liệu mẫu (4 members, 4 courses, 6 registrations)
│   └── 03-queries.sql       # 3 câu truy vấn SQL (a, b, c) kèm chú thích mô tả
├── docs/
│   ├── api.md               # Bảng thiết kế 4 endpoint REST + JSON mẫu (201, 409 RFC 9457)
│   ├── requests.md          # 4 lệnh cURL kiểm thử kèm HTTP status code mong đợi
│   └── images/              # Toàn bộ ảnh chụp màn hình minh chứng kết quả
│       ├── 01-db-connection.png
│       ├── 02-queries-truoc.png
│       ├── 03-api-get-200.png
│       ├── 04-api-post-201.png
│       ├── 05-api-post-409.png
│       ├── 06-api-patch-200.png
│       └── 07-queries-sau.png
├── src/                     # Mã nguồn ASP.NET Core Minimal API
│   ├── EduHubApi.csproj
│   ├── Program.cs
│   └── appsettings.json
└── README.md                # Thông tin sinh viên, hướng dẫn cài đặt và chạy
```

---

## 2. Hướng dẫn cài đặt PostgreSQL

### Sử dụng Docker:
1. Khởi chạy container PostgreSQL:
   ```bash
   docker run --name eduhub-postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=eduhub -p 5433:5432 -d postgres:latest
   ```
   *(Cấu hình ánh xạ cổng 5433 trên host vào 5432 trong container để tránh xung đột cổng hệ thống)*.

2. Nạp dữ liệu lần lượt từ 3 tệp SQL vào database `eduhub`:
   ```bash
   docker cp sql/ eduhub-postgres:/tmp/sql
   docker exec -i eduhub-postgres psql -U postgres -d eduhub -f /tmp/sql/01-schema.sql
   docker exec -i eduhub-postgres psql -U postgres -d eduhub -f /tmp/sql/02-seed.sql
   docker exec -i eduhub-postgres psql -U postgres -d eduhub -f /tmp/sql/03-queries.sql
   ```

Ảnh chụp kết nối thành công và kết quả truy vấn:
- <img width="1918" height="997" alt="01-db-connection" src="https://github.com/user-attachments/assets/e970675f-ac05-4b05-94ae-e171387d4df8" />
 (Kết nối thành công trong pgAdmin 4)
- <img width="1918" height="1006" alt="02-queries-truoc" src="https://github.com/user-attachments/assets/45772ad7-fc1a-482c-98ff-719285b3dc86" />
 (Kết quả 3 câu truy vấn trước khi gọi API)
- <img width="1918" height="1006" alt="07-queries-sau" src="https://github.com/user-attachments/assets/4e232c58-33b4-4a53-9280-886641b9ab2a" />
 (Kết quả 3 câu truy vấn sau khi gọi API kiểm thử)


---

## 3. Hướng dẫn chạy Web API (.NET Minimal API)
1. Di chuyển vào thư mục `src`:
   ```bash
   cd src
   ```
2. Khôi phục gói thư viện và chạy ứng dụng:
   ```bash
   dotnet restore
   dotnet run
   ```
3. Ứng dụng khởi động tại: `http://localhost:5000`

---

## 4. Kiểm thử API
Xem chi tiết các câu lệnh `curl` tại [`docs/requests.md`](docs/requests.md).
Xem chi tiết thiết kế endpoint tại [`docs/api.md`](docs/api.md).

Ảnh chụp kết quả gọi thử API:
- `docs/images/03-api-get-200.png` (GET 200 OK)
- `docs/images/04-api-post-201.png` (POST 201 Created)
- `docs/images/05-api-post-409.png` (POST 409 Conflict Problem Details)
- `docs/images/06-api-patch-200.png` (PATCH 200 OK)
