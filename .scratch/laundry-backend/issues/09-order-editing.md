# 09: Sửa đơn trước khi lấy đồ

**What to build:** Nhân viên thêm, xóa hoặc sửa số lượng dòng hàng khi đơn còn ở Pending/Confirmed; tổng tiền tính lại ngay. Sau khi đã lấy đồ thì không sửa được nữa.

**Blocked by:** 07 (Tiếp nhận đơn hàng)

**Status:** ready-for-agent

- [ ] Thêm dòng hàng mới vào đơn ở `Pending`/`Confirmed`, snapshot giá tại thời điểm thêm
- [ ] Sửa số lượng hoặc xóa dòng hàng; tổng tiền tính lại
- [ ] Sau `PickedUp` mọi thao tác sửa dòng bị chặn với code `ORDER_NOT_EDITABLE`
- [ ] Không cho sửa đơn đã hủy
- [ ] Integration test phủ thêm/sửa/xóa và chặn sau `PickedUp`
