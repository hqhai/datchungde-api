# Mua Chung Khum - Backend API

> Hệ thống quản lý mua chung và chia tiền nhóm - Clean Architecture + CQRS

## 📋 Mục lục

- [Giới thiệu](#giới-thiệu)
- [Kiến trúc](#kiến-trúc)
- [Công nghệ](#công-nghệ)
- [Tính năng](#tính-năng)
- [Cài đặt](#cài-đặt)
- [Cấu hình](#cấu-hình)
- [Sử dụng](#sử-dụng)
- [Tài liệu](#tài-liệu)

---

## 🎯 Giới thiệu

**Mua Chung Khum** là ứng dụng web hỗ trợ quản lý việc mua chung và chia tiền trong nhóm:

- ✅ Tạo nhóm và quản lý thành viên
- ✅ Tạo phiên mua hàng  
- ✅ Thêm sản phẩm và chia tiền
- ✅ Tự động tính toán công nợ
- ✅ Theo dõi thanh toán

**Công nghệ**: .NET 9.0 + MongoDB + Clean Architecture + CQRS

---

## 🏗️ Kiến trúc

### Clean Architecture

```
API (Controllers)
  ↓
Application (CQRS - Commands & Queries)
  ↓
Domain (Entities & Business Logic)
  ↑
Infrastructure (Database & Services)
```

### Lợi ích CQRS

- **Commands**: Thay đổi dữ liệu (Write)
- **Queries**: Đọc dữ liệu (Read)
- Tách biệt rõ ràng, dễ maintain và scale

---

## 💻 Công nghệ

### Core
- **.NET 9.0** - Framework
- **ASP.NET Core Web API** - REST API
- **MongoDB** - Database chính
- **Entity Framework Core** - ORM
- **MediatR** - CQRS Pattern

### Bảo mật
- **JWT Bearer** - Authentication
- **ASP.NET Identity** - User management

---

## ✨ Tính năng

### 1. Xác thực & Phân quyền
- Đăng ký / Đăng nhập
- JWT token authentication
- Bảo mật API endpoints

### 2. Quản lý nhóm
- CRUD nhóm
- Thêm/xóa thành viên
- Phân quyền Admin/Member

### 3. Phiên mua hàng
- Tạo session mua hàng
- Quản lý sản phẩm
- Lifecycle (Active/Completed)

### 4. Chia tiền sản phẩm
- Thêm người chia cho sản phẩm
- Tính toán tự động

### 5. Công nợ
- Tự động tính công nợ
- Đánh dấu đã trả
- Theo dõi chi tiết

---

## 🚀 Cài đặt

### Yêu cầu

- .NET 9.0 SDK
- MongoDB (hoặc MongoDB Atlas)
- Docker (optional)

### Các bước

```bash
# 1. Clone repository
git clone <repo-url>
cd backend

# 2. Restore dependencies
dotnet restore

# 3. Cấu hình MongoDB trong appsettings.json
# (Xem phần Cấu hình bên dưới)

# 4. Chạy ứng dụng
cd MuaChungKhum.API
dotnet run
```

Ứng dụng chạy tại:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger: https://localhost:5001/swagger

---

## ⚙️ Cấu hình

### appsettings.json

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "muachungkhum"
  },
  "Jwt": {
    "Key": "YourSecretKeyHere123!",
    "Issuer": "MuaChungKhum",
    "Audience": "MuaChungKhumUsers",
    "ExpiryInMinutes": 60
  }
}
```

⚠️ **Quan trọng**: Thay đổi `Jwt.Key` trước khi deploy production!

---

## 📖 Sử dụng

### Bắt đầu nhanh

```bash
# 1. Đăng ký
POST /api/auth/register
{
  "email": "user@example.com",
  "password": "Password123",
  "displayName": "Nguyễn Văn A"
}

# 2. Đăng nhập → Lấy token
POST /api/auth/login
{
  "email": "user@example.com",
  "password": "Password123"
}

# 3. Sử dụng token trong các request
Authorization: Bearer {token}
```

### API Endpoints chính

| Nhóm | Endpoint | Mô tả |
|------|----------|-------|
| Auth | POST /api/auth/register | Đăng ký |
| Auth | POST /api/auth/login | Đăng nhập |
| Groups | GET /api/groups/my-groups | Nhóm của tôi |
| Groups | POST /api/groups | Tạo nhóm |
| Sessions | POST /api/sessions | Tạo phiên |
| Products | POST /api/products | Thêm sản phẩm |
| Debts | POST /api/debts/sessions/{id}/calculate | Tính nợ |

Xem đầy đủ tại [Swagger UI](https://localhost:5001/swagger)

---

## 📚 Tài liệu

### Tài liệu chính

| File | Mô tả |
|------|-------|
| [INDEX.md](./INDEX.md) | 📑 Chỉ mục tài liệu - Bắt đầu tại đây |
| [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md) | 📗 Hướng dẫn sử dụng thực tế |
| [THAM_KHAO_API.md](./THAM_KHAO_API.md) | 📘 Tham khảo API nhanh |
| [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md) | 📕 Kiến trúc Clean Architecture |
| [NHAT_KY_THAY_DOI.md](./NHAT_KY_THAY_DOI.md) | 📓 Lịch sử thay đổi |

### Thứ tự đọc đề xuất

1. **Mới bắt đầu?** → Đọc [INDEX.md](./INDEX.md)
2. **Muốn dùng API?** → Đọc [HUONG_DAN_SU_DUNG.md](./HUONG_DAN_SU_DUNG.md)
3. **Cần tra cứu?** → Xem [THAM_KHAO_API.md](./THAM_KHAO_API.md)
4. **Muốn code?** → Học [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md)

---

## 🛠️ Development

### Cấu trúc dự án

```
├── MuaChungKhum.API/              # Presentation
│   └── Controllers/
├── MuaChungKhum.Application/      # Application (CQRS)
│   ├── Commands/
│   ├── Queries/
│   └── Handlers/
├── MuaChungKhum.Domain/           # Domain
│   └── Entities/
└── MuaChungKhum.Infrastructure/   # Infrastructure
    ├── Data/
    └── Repositories/
```

### Thêm tính năng mới

Xem chi tiết trong [KIEN_TRUC_CLEAN.md](./KIEN_TRUC_CLEAN.md)

### CLI Tools

```bash
cd MuaChungKhum.Tools

# Khởi tạo database
dotnet run -- --init

# Seed dữ liệu mẫu
dotnet run -- --seed

# Kiểm tra status
dotnet run -- --status
```

---

## 🗺️ Lộ trình

- [ ] Thông báo real-time (SignalR)
- [ ] Upload file hóa đơn
- [ ] Xuất báo cáo PDF/Excel
- [ ] App mobile
- [ ] Tích hợp thanh toán
- [ ] QR code
- [ ] Analytics dashboard

---

## 🤝 Đóng góp

Mọi đóng góp đều được hoan nghênh!

1. Fork repo
2. Tạo feature branch
3. Commit changes
4. Push và tạo Pull Request

---

## 📞 Liên hệ

- Email: support@muachungkhum.com
- Issues: GitHub Issues

---

## 📄 License

MIT License

---

**Được làm với ❤️ bởi Đội ngũ MuaChungKhum**
