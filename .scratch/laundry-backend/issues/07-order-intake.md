# 07: Tiếp nhận đơn hàng

**What to build:** Nhân viên tạo đơn cho khách với nhiều dòng dịch vụ; server snapshot giá và tự tính tổng tiền, phí giao nhận, sinh mã đơn theo ngày. Danh sách đơn lọc được theo trạng thái, ngày và khách hàng.

**Blocked by:** 05 (Khách hàng), 06 (Danh mục dịch vụ)

**Status:** ready-for-agent

- [ ] Bảng `Orders` + `OrderItems` + migration
- [ ] Tạo đơn với ít nhất 1 dòng; snapshot tên dịch vụ, đơn vị, đơn giá tại thời điểm tạo
- [ ] Mã đơn tự sinh dạng `LD-yyyyMMdd-NNNN`, unique theo ngày
- [ ] Server tính line total, subtotal, phí giao nhận và tổng; không nhận số tiền từ client
- [ ] Danh sách đơn lọc theo trạng thái, khoảng ngày, khách hàng; phân trang và sort
- [ ] Chi tiết đơn trả đủ dòng hàng và các tổng tiền
- [ ] Rowversion: sửa đồng thời cùng đơn trả 409 Conflict
- [ ] Validation message tiếng Việt
- [ ] Integration test phủ tạo đơn, snapshot giá, mã đơn, lọc và 409
