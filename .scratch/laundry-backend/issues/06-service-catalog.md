# 06: Danh mục dịch vụ

**What to build:** Admin quản lý danh mục và dịch vụ với đơn vị tính, giá, số ngày hoàn thành và trạng thái hoạt động; Staff chỉ đọc. Dịch vụ ngừng hoạt động không ảnh hưởng đơn cũ.

**Blocked by:** 02 (Đăng nhập & phiên JWT)

**Status:** ready-for-agent

- [ ] Admin CRUD danh mục dịch vụ
- [ ] Admin CRUD dịch vụ: tên, danh mục, đơn vị `Kg|Piece|Set`, đơn giá, số ngày hoàn thành, active
- [ ] Validate đơn giá > 0 và đơn vị hợp lệ
- [ ] Staff gọi thao tác ghi → 403; đọc danh sách dịch vụ hoạt động được
- [ ] Dịch vụ bị ngừng hoạt động không xuất hiện khi tạo đơn mới
- [ ] Đơn cũ vẫn giữ tên/đơn vị/giá đã snapshot sau khi dịch vụ đổi giá
- [ ] Integration test phủ CRUD, phân quyền, ngừng hoạt động
