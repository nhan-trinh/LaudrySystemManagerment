# 01: Scaffold walking skeleton

**What to build:** Bộ khung solution chạy được end-to-end: API khởi động, kết nối SQL Server, Swagger hiển thị, health check báo trạng thái DB, CI xanh và repo đã push. Đây là walking skeleton để mọi slice sau cắm vào.

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

- [ ] Solution gồm 4 project Domain/Application/Infrastructure/Api + 2 test project, build sạch
- [ ] API chạy local; Swagger hiển thị ở Development với Bearer auth
- [ ] `/health` trả 200 khi kết nối DB được, 503 khi không
- [ ] EF Core cấu hình SQL Server instance `MSSQLSERVER`; connection string lấy từ config/user-secrets
- [ ] Base audit + soft delete (global query filter) sẵn sàng cho entity sau này
- [ ] Global exception middleware trả ProblemDetails; Serilog log kèm requestId và userId
- [ ] GitHub Actions build + test trên push/PR, xanh
- [ ] Repo đã push `main` với `.gitignore` chuẩn .NET
- [ ] Integration test harness `WebApplicationFactory` chạy được với DB `Laundry_Test` (ít nhất 1 test cho `/health`)
