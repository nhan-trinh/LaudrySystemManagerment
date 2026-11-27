# 11: Thanh toán

**What to build:** Nhân viên ghi nhận thanh toán tiền mặt hoặc chuyển khoản, có thể nhiều lần cho một đơn; trạng thái thanh toán của đơn được suy ra và số tiền còn phải thu luôn hiển thị đúng.

**Blocked by:** 07 (Tiếp nhận đơn hàng)

**Status:** ready-for-agent

- [ ] Bảng `Payments` + migration; ghi payment với số tiền > 0, phương thức `Cash|BankTransfer`
- [ ] Cho ghi nhiều payment cho một đơn (đặt cọc + thanh toán cuối)
- [ ] `PaymentStatus` suy ra: `Unpaid` khi chưa thu, `PartiallyPaid` khi thu một phần, `Paid` khi đủ, `Refunded` khi net về 0 sau khi đã thu
- [ ] Chặn payment vượt số tiền còn lại với code `PAYMENT_EXCEEDS_REMAINING`
- [ ] Chi tiết đơn hiển thị tổng đã thu và số còn lại
- [ ] Endpoint liệt kê payment của đơn
- [ ] Integration test phủ payment một phần, đủ, vượt và trạng thái suy ra
