# MongoDB Database Management Guide

## Tổng quan
Project đã được cấu hình để sử dụng MongoDB làm database chính. Dưới đây là hướng dẫn chi tiết để quản lý và migrate database.

## Cấu trúc Database
- **Database Name**: `muachungkhum`
- **Collections**: Users, Groups, GroupMembers, Sessions, Products, ProductShares, Debts
- **Connection**: `mongodb://localhost:27017` (local) hoặc qua Docker

## Database Initialization

### 1. Tự động khởi tạo khi chạy API
Khi khởi động API, database sẽ được tự động:
- Tạo tất cả collections
- Tạo các indexes cần thiết
- Seed sample data (chỉ trong development mode)

### 2. Manual Database Management Tool

#### Sử dụng Migration Tool
```bash
# Chạy migration tool
dotnet run --project MuaChungKhum.Tools
```

Các chức năng của tool:
1. **Initialize Database**: Tạo collections và indexes
2. **Reset Database**: Xóa toàn bộ data và reinitialize
3. **Seed Sample Data**: Tạo data mẫu
4. **Check Database Status**: Kiểm tra trạng thái database

#### Sử dụng API Endpoints
```bash
# Check database health
curl http://localhost:5110/api/health/mongodb

# Reinitialize database (cần authentication)
curl -X POST http://localhost:5110/api/admin/mongodb/reinitialize \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"

# Seed sample data (cần authentication)
curl -X POST http://localhost:5110/api/admin/mongodb/seed \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Indexes đã được tạo

### Users Collection
- `Email` - Index cho lookup by email
- `UserName` - Index cho lookup by username
- `NormalizedEmail` - **Unique index**
- `NormalizedUserName` - **Unique index**

### Groups Collection
- `CreatorId` - Index cho groups by creator

### GroupMembers Collection
- `(GroupId, UserId)` - **Unique compound index**

### Sessions Collection
- `GroupId` - Index cho sessions by group

### Products Collection
- `SessionId` - Index cho products by session

### ProductShares Collection
- `ProductId` - Index cho shares by product
- `UserId` - Index cho shares by user

### Debts Collection
- `SessionId` - Index cho debts by session
- `DebtorId` - Index cho debts by debtor
- `CreditorId` - Index cho debts by creditor
- `(SessionId, IsPaid)` - Compound index cho unpaid debts

## Sample Data

Database được seed với:
- **3 Users**: Admin, User1, User2
- **2 Groups**: "Mua chung văn phòng phẩm", "Nhóm ăn trưa văn phòng"
- **Group Memberships**: Các thành viên tham gia groups
- **2 Sessions**: Đơn hàng tháng 12, Đặt cơm trưa
- **4 Products**: Giấy A4, Bút bi, Cơm sườn, Cơm gà
- Password cho tất cả users: `Password123`

## Docker Setup

### Chạy MongoDB local
```bash
# Chỉ chạy MongoDB
docker-compose up -d mongodb

# Chạy MongoDB với Mongo Express (web UI)
docker-compose up -d mongodb mongo-express
```

### Truy cập Mongo Express
- URL: http://localhost:8081
- Username: admin
- Password: admin123

## Common Operations

### Reset Database hoàn toàn
```bash
# Cách 1: Dùng migration tool
dotnet run --project MuaChungKhum.Tools
# Chọn option 2

# Cách 2: Dùng API (cần authentication)
curl -X POST http://localhost:5110/api/admin/mongodb/reinitialize \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Re-seed data sau khi reset
```bash
# Dùng migration tool
dotnet run --project MuaChungKhum.Tools
# Chọn option 3

# Hoặc dùng API
curl -X POST http://localhost:5110/api/admin/mongodb/seed \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Kiểm tra database status
```bash
# Dùng API
curl http://localhost:5110/api/health/mongodb

# Dùng migration tool
dotnet run --project MuaChungKhum.Tools
# Chọn option 4
```

## Lưu ý quan trọng
- Database tự động khởi tạo khi chạy API lần đầu
- All indexes được tạo để đảm bảo performance
- Unique indexes đảm bảo data integrity
- Sample data chỉ được seed trong development mode
- Luôn backup data trước khi reset database production

## Troubleshooting

### Connection failed
- Kiểm tra MongoDB đã chạy chưa: `docker ps | grep mongo`
- Kiểm tra port 27017 có đang nghe không
- Xem logs: `docker logs muachungkhum-mongodb`

### Index creation failed
- Reset database và chạy lại initialization
- Kiểm tra是否有 duplicate data gây lỗi unique index

### Seeding failed
- Đảm bảo database chưa có data (hoặc xóa data cũ)
- Kiểm tra connection string trong appsettings.json