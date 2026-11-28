# Danh sách lệnh kiểm thử API bằng cURL (docs/requests.md)

Tài liệu này chứa các lệnh `curl` dùng để kiểm thử 4 chức năng của tài nguyên `registrations` theo đúng thiết kế tại `docs/api.md`.

Giả định dịch vụ API đang chạy tại: `http://localhost:5000`

---

## 1. Xem danh sách đăng ký của một khoá học
- **Chức năng**: Lấy danh sách tất cả các phiếu đăng ký của khoá học có ID = 1.
- **Phương thức**: `GET`
- **URI**: `/api/v1/courses/1/registrations`
- **Mã trạng thái mong đợi**: `200 OK`

```bash
curl -i http://localhost:5000/api/v1/courses/1/registrations
```

---

## 2. Tạo phiếu đăng ký mới
- **Chức năng**: Đăng ký thành viên có ID = 4 vào khoá học có ID = 1.
- **Phương thức**: `POST`
- **URI**: `/api/v1/courses/1/registrations`
- **Mã trạng thái mong đợi**:
  - `201 Created` (nếu đăng ký thành công lần đầu)
  - `409 Conflict` (nếu đăng ký lại lần 2 do vi phạm ràng buộc UNIQUE member_id, course_id)

```bash
curl -i -X POST http://localhost:5000/api/v1/courses/1/registrations \
  -H "Content-Type: application/json" \
  -d "{\"memberId\": 4}"
```

---

## 3. Xác nhận phiếu đăng ký
- **Chức năng**: Cập nhật trạng thái phiếu đăng ký có ID = 1 thành `confirmed`.
- **Phương thức**: `PATCH`
- **URI**: `/api/v1/registrations/1/status`
- **Mã trạng thái mong đợi**: `200 OK`

```bash
curl -i -X PATCH http://localhost:5000/api/v1/registrations/1/status \
  -H "Content-Type: application/json" \
  -d "{\"status\": \"confirmed\"}"
```

---

## 4. Huỷ / Xoá phiếu đăng ký
- **Chức năng**: Huỷ phiếu đăng ký có ID = 6 khỏi hệ thống.
- **Phương thức**: `DELETE`
- **URI**: `/api/v1/registrations/6`
- **Mã trạng thái mong đợi**: `204 No Content`

```bash
curl -i -X DELETE http://localhost:5000/api/v1/registrations/6
```
