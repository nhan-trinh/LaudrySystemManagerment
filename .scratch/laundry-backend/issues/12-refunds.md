# 12: Hoàn tiền

**What to build:** Admin hoàn tiền cho khách bằng một bản ghi âm gắn với payment gốc, bắt buộc có lý do; không thể hoàn quá số đã thu. Staff không được hoàn tiền.

**Blocked by:** 11 (Thanh toán)

**Status:** ready-for-agent

- [ ] Admin tạo refund gắn payment gốc, số tiền âm, bắt buộc lý do
- [ ] Chặn refund vượt tổng net đã thu
- [ ] Staff gọi refund → 403
- [ ] Trạng thái thanh toán cập nhật theo net sau refund (`Refunded` khi net về 0)
- [ ] Lịch sử payment của đơn hiển thị cả refund và payment gốc
- [ ] Integration test phủ refund hợp lệ, vượt mức và chặn quyền
