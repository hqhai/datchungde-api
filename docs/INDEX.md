# 📖 Chỉ mục Tài liệu

> Hướng dẫn tìm kiếm và sử dụng tài liệu của Mua Chung Khum Backend

## 🎯 Điều hướng nhanh

### Tôi muốn...

| Mục đích | Đọc file này |
|----------|-------------|
| **Hiểu tổng quan về dự án** | [README.md](./README.md) |
| **Sử dụng API ngay lập tức** | [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md) |
| **Tham khảo nhanh endpoints** | [THAM_KHAO_API.md](./THAM_KHAO_API.md) |
| **Hiểu kiến trúc code** | [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md) |
| **Xem business logic chi tiết** | [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md) |
| **Check lịch sử thay đổi** | [NHAT_KY_THAY_DOI.md](./NHAT_KY_THAY_DOI.md) |
| **Setup MongoDB** | [../MONGO_SETUP.md](../MONGO_SETUP.md) |
| **Test API tương tác** | [Swagger UI](https://localhost:5001/swagger) |

---

## 📁 Cấu trúc File

```
docs/
├── 📘 INDEX.md                     (File này)
├── 📗 README.md                    - Tài liệu chính
├── 📙 HUONG_DAN_SU_DUNG.md        - Hướng dẫn thực hành
├── 📕 THAM_KHAO_API.md            - Tham khảo nhanh API
├── 📔 KIEN_TRUC_CLEAN.md          - Hướng dẫn kiến trúc
└── 📓 NHAT_KY_THAY_DOI.md         - Lịch sử phiên bản
```

---

## 👤 Theo vai trò

### 👨‍💻 Dành cho lập trình viên

**Thiết lập lần đầu:**
1. [README.md](./README.md) - Cài đặt & Cấu hình
2. [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md) - Hiểu cấu trúc code
3. [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md) - Tìm hiểu sâu business logic

**Phát triển hàng ngày:**
- [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md) - Thêm tính năng mới
- [NHAT_KY_THAY_DOI.md](./NHAT_KY_THAY_DOI.md) - Theo dõi thay đổi
- [Swagger](https://localhost:5001/swagger) - Test endpoints

### 🎨 Dành cho lập trình viên Frontend

**Bắt đầu:**
1. [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md) - Học cách dùng API
2. [THAM_KHAO_API.md](./THAM_KHAO_API.md) - Tham khảo endpoint nhanh
3. [Swagger](https://localhost:5001/swagger) - Test tương tác

**Tích hợp:**
- Ví dụ requests & responses trong HUONG_DAN_SU_DUNG.md
- Data models trong THAM_KHAO_API.md
- Xử lý lỗi trong README.md

### 🧪 Dành cho QA/Testers

**Chuẩn bị test:**
1. [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md) - Luồng hoạt động chung
2. [THAM_KHAO_API.md](./THAM_KHAO_API.md) - Tất cả endpoints
3. [Swagger](https://localhost:5001/swagger) - Test thủ công

**Kịch bản test:**
- Use cases trong HUONG_DAN_SU_DUNG.md
- Phản hồi mong đợi trong THAM_KHAO_API.md
- Quy tắc nghiệp vụ trong BACKEND_BUSINESS.md

### 📝 Dành cho Product Owners

**Hiểu tính năng:**
1. [README.md](./README.md) - Tổng quan tính năng
2. [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md) - Luồng người dùng
3. [NHAT_KY_THAY_DOI.md](./NHAT_KY_THAY_DOI.md) - Có gì mới

### 🔧 Dành cho DevOps

**Triển khai:**
1. [README.md](./README.md) - Yêu cầu cài đặt
2. [../MONGO_SETUP.md](../MONGO_SETUP.md) - Thiết lập database
3. [NHAT_KY_THAY_DOI.md](./NHAT_KY_THAY_DOI.md) - Thay đổi phá vỡ

---

## 🎓 Lộ trình học tập

### Cấp 1: Người mới bắt đầu

**Mục tiêu**: Hiểu ứng dụng làm gì và cách sử dụng

1. Đọc [README.md](./README.md) - Các phần:
   - Giới thiệu
   - Tính năng
   - Cài đặt

2. Thử [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md) - Các phần:
   - Bắt đầu nhanh
   - Use Case 1 & 2

3. Khám phá [Swagger UI](https://localhost:5001/swagger)
   - Thử endpoint /auth/register
   - Đăng nhập và lấy token
   - Thử các endpoint khác

**Ước tính thời gian**: 1-2 giờ

### Cấp 2: Trung cấp

**Mục tiêu**: Hiểu kiến trúc và bắt đầu đóng góp

1. Nghiên cứu [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md)
   - Các tầng Clean Architecture
   - Mô hình CQRS
   - Luồng phụ thuộc

2. Đọc [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md)
   - Quan hệ thực thể
   - Quy tắc nghiệp vụ
   - Schema database

3. Thực hành thêm tính năng (theo hướng dẫn trong KIEN_TRUC_CLEAN.md)

**Ước tính thời gian**: 4-6 giờ

### Cấp 3: Nâng cao

**Mục tiêu**: Thành thạo codebase và kiến trúc

1. Tìm hiểu sâu về triển khai CQRS
2. Hiểu thuật toán tính toán công nợ
3. Đóng góp vào các tính năng trong lộ trình
4. Viết tài liệu cho tính năng mới

**Ước tính thời gian**: Liên tục

---

## 🔍 Hướng dẫn tìm kiếm

### Theo chủ đề

#### Xác thực & Bảo mật
- Tạo token: [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md#authentication--authorization-configuration)
- Cấu hình JWT: [README.md](./README.md#cấu-hình)
- Auth endpoints: [THAM_KHAO_API.md](./THAM_KHAO_API.md#-xác-thực)

#### Nhóm
- Business logic: [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md#group-entity)
- Cách dùng API: [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md#use-case-1-tạo-nhóm-mua-chung-văn-phòng)
- Endpoints: [THAM_KHAO_API.md](./THAM_KHAO_API.md#-nhóm)

#### Phiên & Sản phẩm
- Luồng hoạt động: [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md#use-case-2-tạo-phiên-đặt-cơm-trưa)
- Quy tắc nghiệp vụ: [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md#session-entity)
- API reference: [THAM_KHAO_API.md](./THAM_KHAO_API.md#-phiên)

#### Tính toán công nợ
- Thuật toán: [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md#debt-calculation-algorithm)
- Cách dùng: [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md#bước-4-tính-toán-công-nợ)
- API: [THAM_KHAO_API.md](./THAM_KHAO_API.md#-công-nợ)

#### Database
- Schema: [README.md](./README.md#cơ-sở-dữ-liệu)
- Thiết lập MongoDB: [../MONGO_SETUP.md](../MONGO_SETUP.md)
- Thực thể: [../BACKEND_BUSINESS.md](../BACKEND_BUSINESS.md#core-entities)

#### Kiến trúc
- Clean Architecture: [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md)
- CQRS: [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md#mô-hình-cqrs)
- Cấu trúc dự án: [README.md](./README.md#phát-triển)

---

## 💡 Mẹo

### Để tham khảo nhanh

Giữ các tab này mở:
- [THAM_KHAO_API.md](./THAM_KHAO_API.md) - Tra cứu nhanh
- [Swagger UI](https://localhost:5001/swagger) - Testing

### Để học

Đọc theo thứ tự:
1. README.md (tổng quan)
2. HUONG_DAN_SU_DUNG.md (thực hành)
3. KIEN_TRUC_CLEAN.md (hiểu)
4. BACKEND_BUSINESS.md (tìm hiểu sâu)

### Để đóng góp

Trước khi thay đổi:
1. Check [NHAT_KY_THAY_DOI.md](./NHAT_KY_THAY_DOI.md) cho các thay đổi gần đây
2. Tuân theo patterns trong [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md)
3. Cập nhật tài liệu khi thêm tính năng

---

## 🆘 Xử lý sự cố

### Không tìm thấy thông tin bạn cần?

1. **Kiểm tra Swagger UI** - Tài liệu API mới nhất
2. **Tìm trong files** - Dùng Ctrl+F trong editor
3. **Check CHANGELOG** - Thay đổi gần đây và breaking changes
4. **Hỏi team** - GitHub Issues hoặc Team chat

### Tài liệu có vẻ lỗi thời?

1. Kiểm tra [NHAT_KY_THAY_DOI.md](./NHAT_KY_THAY_DOI.md) cho phiên bản mới nhất
2. So sánh với Swagger UI (nguồn chân lý)
3. Gửi PR để cập nhật tài liệu

---

## 📝 Bảo trì tài liệu

### Khi nào cập nhật tài liệu?

- **README.md**: Tính năng mới, thay đổi dependencies
- **HUONG_DAN_SU_DUNG.md**: Use cases mới, thay đổi API
- **THAM_KHAO_API.md**: Endpoints mới, thay đổi responses
- **KIEN_TRUC_CLEAN.md**: Thay đổi kiến trúc
- **NHAT_KY_THAY_DOI.md**: Mỗi lần release
- **BACKEND_BUSINESS.md**: Thay đổi business logic

### Checklist tài liệu

Khi thêm tính năng mới:
- [ ] Cập nhật README.md (Danh sách tính năng)
- [ ] Thêm vào HUONG_DAN_SU_DUNG.md (Cách sử dụng)
- [ ] Cập nhật THAM_KHAO_API.md (Endpoints)
- [ ] Thêm vào NHAT_KY_THAY_DOI.md (Thay đổi gì)
- [ ] Cập nhật Swagger comments trong code

---

## 📊 Thống kê tài liệu

| File | Mục đích |
|------|---------|
| INDEX.md | Điều hướng tài liệu |
| README.md | Tài liệu chính |
| HUONG_DAN_SU_DUNG.md | Hướng dẫn thực hành |
| THAM_KHAO_API.md | Tham khảo nhanh |
| KIEN_TRUC_CLEAN.md | Kiến trúc |
| NHAT_KY_THAY_DOI.md | Lịch sử phiên bản |

---

## 🔗 Tài nguyên ngoài

- [Clean Architecture by Uncle Bob](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Mô hình CQRS](https://martinfowler.com/bliki/CQRS.html)
- [Tài liệu MongoDB](https://www.mongodb.com/docs/)
- [Tài liệu .NET 9.0](https://docs.microsoft.com/en-us/dotnet/)
- [Tài liệu MediatR](https://github.com/jbogard/MediatR/wiki)

---

## 📮 Phản hồi

Tài liệu luôn có thể được cải thiện! Nếu bạn:
- Thấy điều gì chưa rõ ràng
- Muốn thêm ví dụ
- Có đề xuất
- Tìm thấy lỗi

Vui lòng:
1. Mở issue trên GitHub
2. Gửi PR cải thiện
3. Liên hệ team tài liệu

---

**Cập nhật lần cuối**: 2025-11-20
**Phiên bản tài liệu**: 2.0.0

---

**Chúc đọc vui vẻ! 📚✨**
