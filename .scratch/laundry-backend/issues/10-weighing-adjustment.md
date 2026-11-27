# 10: Cân ký thực tế

**What to build:** Nhân viên chốt lại số lượng thực tế sau khi cân đồ ở tiệm; đơn tính lại tiền và lưu vết từng lần điều chỉnh. Sau khi đơn sẵn sàng trả thì khóa.

**Blocked by:** 08 (Vòng đời đơn hàng)

**Status:** ready-for-agent

- [ ] Sửa số lượng dòng hàng khi đơn ở `PickedUp` hoặc `Processing`
- [ ] Mỗi lần sửa ghi `OrderItemAdjustment`: số lượng cũ/mới, ai, khi nào, ghi chú
- [ ] Tổng tiền đơn tính lại ngay sau điều chỉnh
- [ ] Từ `Ready` trở đi bị chặn với code `ORDER_LOCKED`
- [ ] Chặn số lượng ≤ 0; `Piece`/`Set` phải là số nguyên, `Kg` cho phép 2 chữ số thập phân
- [ ] Integration test phủ điều chỉnh, tính lại tiền, lưu vết và khóa sau `Ready`
