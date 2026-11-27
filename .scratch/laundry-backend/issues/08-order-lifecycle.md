# 08: Vòng đời đơn hàng

**What to build:** Nhân viên đưa đơn qua các công đoạn Pending → Confirmed → PickedUp → Processing → Ready → Completed, hủy trước khi lấy đồ kèm lý do. Mọi lần chuyển trạng thái được lưu vết và chuyển sai bị chặn.

**Blocked by:** 07 (Tiếp nhận đơn hàng)

**Status:** ready-for-agent

- [ ] Endpoint đổi trạng thái chỉ chấp nhận transition hợp lệ theo bảng; sai trả lỗi `ORDER_INVALID_TRANSITION`
- [ ] Hủy chỉ trước `PickedUp`, bắt buộc lý do
- [ ] Mỗi transition ghi `OrderStatusHistory` gồm trạng thái nguồn/đích, ai, khi nào, ghi chú
- [ ] Endpoint xem lịch sử trạng thái của đơn
- [ ] Từ `Ready` chuyển `Completed` khi đơn không có delivery task (nhánh `Delivering` do ticket 13 bổ sung)
- [ ] Không cho nhảy trạng thái hoặc quay lại trạng thái cũ
- [ ] Integration test phủ chuỗi hợp lệ, transition sai, hủy và lịch sử
