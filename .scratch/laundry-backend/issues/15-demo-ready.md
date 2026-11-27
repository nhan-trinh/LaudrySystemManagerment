# 15: Demo-ready

**What to build:** Dự án sẵn sàng demo và bảo vệ: dữ liệu mẫu đầy đủ, tài liệu tiếng Việt, toàn bộ test xanh trên DB sạch và CI xanh.

**Blocked by:** 03 (Gia cố auth), 04 (Quản lý tài khoản), 09 (Sửa đơn trước khi lấy đồ), 10 (Cân ký thực tế), 12 (Hoàn tiền), 13 (Giao nhận), 14 (Báo cáo)

**Status:** ready-for-agent

- [ ] Seed: 1 Admin, 1 Staff, 6–8 dịch vụ, 10 khách, khoảng 20 đơn trải đủ trạng thái, kèm payment và delivery task
- [ ] README tiếng Việt: yêu cầu môi trường, lệnh migration, cách chạy, tài khoản demo
- [ ] `GLOSSARY.md` và 4–5 ADR (layering, JWT/refresh, EF migrations, repository pattern, soft delete)
- [ ] Toàn bộ integration test xanh trên DB `Laundry_Test` được tạo lại từ đầu
- [ ] CI xanh trên `main`
- [ ] Swagger mô tả đủ endpoint và schema
