# 05: Khách hàng

**What to build:** Nhân viên tạo, tìm kiếm, cập nhật khách hàng; Admin xóa mềm và khôi phục. Số điện thoại là định danh nghiệp vụ và không được trùng giữa các khách đang hoạt động.

**Blocked by:** 02 (Đăng nhập & phiên JWT)

**Status:** ready-for-agent

- [ ] Tạo khách với tên, SĐT, địa chỉ, ghi chú; SĐT bắt buộc
- [ ] SĐT unique giữa các khách chưa bị xóa mềm; trùng trả lỗi `PHONE_ALREADY_EXISTS`
- [ ] Tìm theo SĐT hoặc tên, có phân trang
- [ ] Cập nhật thông tin khách
- [ ] Xem chi tiết khách kèm lịch sử đơn
- [ ] Admin xóa mềm và khôi phục; khách đã xóa không xuất hiện trong danh sách/tìm kiếm và có thể tạo lại cùng SĐT
- [ ] Validation message tiếng Việt
- [ ] Integration test phủ CRUD, trùng SĐT, xóa mềm/khôi phục
