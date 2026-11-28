# Thiết kế REST API (docs/api.md)

Tài liệu thiết kế REST API cho hệ thống **EduHub mini** theo tiêu chuẩn RESTful (sử dụng danh từ số nhiều, không chứa động từ trong URI, định dạng phản hồi lỗi theo chuẩn RFC 9457).

---

## 2.1. Bảng thiết kế 4 chức năng của `registrations`

| Chức năng | HTTP Method | URI | Mã thành công | Các mã lỗi có thể gặp | Mô tả chức năng |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Xem danh sách đăng ký của một khoá học** | `GET` | `/api/v1/courses/{courseId}/registrations` | `200 OK` | `404 Not Found`<br>`500 Internal Server Error` | Lấy danh sách toàn bộ phiếu đăng ký thuộc khoá học `{courseId}` |
| **Tạo đăng ký mới** | `POST` | `/api/v1/courses/{courseId}/registrations` | `201 Created` | `400 Bad Request`<br>`404 Not Found`<br>`409 Conflict`<br>`500 Internal Server Error` | Đăng ký một thành viên vào khoá học `{courseId}` |
| **Xác nhận đăng ký** | `PATCH` | `/api/v1/registrations/{id}/status` | `200 OK` | `400 Bad Request`<br>`404 Not Found`<br>`500 Internal Server Error` | Cập nhật trạng thái phiếu đăng ký sang `confirmed` |
| **Huỷ đăng ký** | `DELETE` | `/api/v1/registrations/{id}` | `204 No Content` | `404 Not Found`<br>`500 Internal Server Error` | Huỷ/Xoá phiếu đăng ký `{id}` khỏi hệ thống |

---

## 2.2. JSON Request và Response mẫu cho chức năng Tạo đăng ký (POST)

### 1. HTTP Request
- **Endpoint**: `POST /api/v1/courses/2/registrations`
- **Headers**:
  ```http
  Content-Type: application/json
  Accept: application/json
  ```
- **Body**:
  ```json
  {
    "memberId": 3
  }
  ```

---

### 2. HTTP Response thành công (201 Created)
- **Status Code**: `201 Created`
- **Headers**:
  ```http
  Content-Type: application/json
  Location: /api/v1/registrations/7
  ```
- **Body**:
  ```json
  {
    "id": 7,
    "memberId": 3,
    "courseId": 2,
    "status": "pending"
  }
  ```

---

### 3. HTTP Response lỗi khi trùng đăng ký (409 Conflict - RFC 9457 Problem Details)
- **Status Code**: `409 Conflict`
- **Headers**:
  ```http
  Content-Type: application/problem+json
  ```
- **Body**:
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
    "title": "Conflict",
    "status": 409,
    "detail": "Thành viên ID 3 đã đăng ký khoá học ID 2 trước đó.",
    "instance": "/api/v1/courses/2/registrations"
  }
  ```
