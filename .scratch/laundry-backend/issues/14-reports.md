# 14: Báo cáo

**What to build:** Admin xem dashboard hôm nay, doanh thu theo ngày/tháng và số đơn theo trạng thái; doanh thu tính bằng tiền thu trừ hoàn tiền theo ngày giao dịch Việt Nam. Staff không xem được báo cáo.

**Blocked by:** 08 (Vòng đời đơn hàng), 11 (Thanh toán)

**Status:** ready-for-agent

- [ ] Dashboard hôm nay: số đơn theo trạng thái, doanh thu net, số task giao nhận trong ngày
- [ ] Doanh thu theo khoảng ngày, group by day hoặc month, tính bằng tổng payment trừ refund
- [ ] Số đơn theo trạng thái trong khoảng ngày
- [ ] Mọi phép group ngày dùng timezone Asia/Ho_Chi_Minh
- [ ] Staff gọi báo cáo → 403
- [ ] Integration test phủ dashboard, doanh thu có refund và phân quyền
