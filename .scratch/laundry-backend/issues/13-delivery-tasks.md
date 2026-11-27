# 13: Giao nhận

**What to build:** Nhân viên đặt lịch nhận/trả đồ tận nơi với địa chỉ và khung giờ hợp lệ, tự nhận task và cập nhật trạng thái. Đơn có delivery đi qua bước Delivering trước khi Completed, và phí giao nhận phản ánh số task.

**Blocked by:** 07 (Tiếp nhận đơn hàng)

**Status:** ready-for-agent

- [ ] Bảng `DeliveryTasks` + migration; loại `Pickup|Delivery`, địa chỉ snapshot, giờ hẹn, nhân viên phụ trách, trạng thái
- [ ] Validate giờ hẹn ở tương lai và trong 07:00–20:00 giờ VN, sai trả `TASK_TIME_OUT_OF_WINDOW`
- [ ] Mỗi đơn tối đa 1 pickup + 1 delivery
- [ ] Đơn có delivery bắt buộc khách hàng có địa chỉ
- [ ] Staff tự nhận task và chuyển `Scheduled → InProgress → Done|Failed`
- [ ] Lọc task được giao cho tôi
- [ ] Phí giao nhận tính lại khi thêm/hủy task lúc đơn chưa Completed/Cancelled
- [ ] Bổ sung nhánh `Ready → Delivering` cho đơn có delivery task, `Delivering → Completed`
- [ ] Integration test phủ tạo task, validate giờ, nhận task, trạng thái và phí
