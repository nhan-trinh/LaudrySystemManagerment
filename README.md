# Laundry Backend

Backend RESTful cho hệ thống quản lý dịch vụ giặt là (đồ án .NET 10).

## Kiến trúc

```
src/
  Laundry.Domain/          # Entity, enum, business rule thuần
  Laundry.Application/     # Interface, DTO, service, common
  Laundry.Infrastructure/  # EF Core, repository, JWT, BCrypt
  Laundry.Api/             # Controller, middleware, cấu hình
tests/
  Laundry.UnitTests/       # Test domain/application thuần
  Laundry.IntegrationTests/# Test HTTP qua WebApplicationFactory + SQL Server
```

Chiều tham chiếu: `Api → Infrastructure → Application → Domain`.

## Yêu cầu

- .NET SDK 10.0.404 (xem `global.json`)
- SQL Server instance `MSSQLSERVER` (LocalDB/Express đều được nếu sửa connection string)
- `dotnet-ef` 10.0.15 nếu cần tạo migration:
  `dotnet tool install --global dotnet-ef --version 10.0.15`

## Cấu hình bí mật

Connection string **không** được commit. Khai báo bằng user-secrets khi dev:

```powershell
dotnet user-secrets set "ConnectionStrings:LaundryDb" `
  "Server=.;Database=Laundry;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True" `
  --project src/Laundry.Api
```

Hoặc dùng biến môi trường:

```powershell
$env:ConnectionStrings__LaundryDb = "Server=.;Database=Laundry;Trusted_Connection=True;TrustServerCertificate=True"
```

## Chạy API

Lần đầu, tạo database và áp migration:

```powershell
dotnet ef database update `
  --project src/Laundry.Infrastructure `
  --startup-project src/Laundry.Api
```

Sau đó:

```powershell
dotnet run --project src/Laundry.Api
```

- Swagger UI (Development): <http://localhost:5208/swagger>
- Health check: <http://localhost:5208/health> — 200 khi kết nối được SQL Server, 503 khi không.

## Test

```powershell
dotnet test Laundry.sln
```

Integration test dùng database `Laundry_Test`, tự động `EnsureDeleted` → `Migrate` mỗi lần chạy.
Có thể trỏ tới SQL Server khác bằng biến môi trường `LAUNDRY_TEST_CONNECTION_STRING`
(tên database sẽ được đổi thành `Laundry_Test`).

CI trên GitHub Actions chạy SQL Server 2022 trong service container và truyền connection string qua
`LAUNDRY_TEST_CONNECTION_STRING`. Mật khẩu SA trong workflow chỉ dùng cho container SQL Server tạm thời
của CI, không phải bí mật của ứng dụng; connection string của app vẫn không được commit.

## EF Core migration

Migration là nguồn sự thật của schema:

```powershell
dotnet ef migrations add <TenMigration> `
  --project src/Laundry.Infrastructure `
  --startup-project src/Laundry.Api `
  --output-dir Persistence/Migrations

dotnet ef database update `
  --project src/Laundry.Infrastructure `
  --startup-project src/Laundry.Api
```

Script idempotent để apply qua SSMS (sẽ được commit ở Phase 1):

```powershell
dotnet ef migrations script --idempotent `
  --project src/Laundry.Infrastructure `
  --startup-project src/Laundry.Api `
  --output docs/sql/laundry.sql
```

## Quy ước

- Audit `CreatedAt/UpdatedAt/CreatedBy/UpdatedBy` và soft delete (`IsDeleted`) được xử lý tập trung trong
  `LaundryDbContext`; global query filter tự động ẩn bản ghi đã xóa.
- Lỗi trả `ProblemDetails` kèm `code` máy đọc được; exception nghiệp vụ dùng `AppException`.
- Log dùng Serilog, enrich `RequestId` và `UserId` cho mỗi request.
