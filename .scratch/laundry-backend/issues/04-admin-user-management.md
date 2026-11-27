# 04: Quản lý tài khoản (Admin)

**What to build:** Admin tạo tài khoản Staff, xem danh sách, khóa/mở khóa và reset mật khẩu; Staff không được gọi các endpoint này.

**Blocked by:** 02 (Đăng nhập & phiên JWT)

**Status:** ready-for-agent

- [ ] Admin tạo Staff với username unique và mật khẩu hợp lệ
- [ ] Danh sách user có phân trang
- [ ] Admin khóa tài khoản → tài khoản đó không đăng nhập được; mở khóa → đăng nhập lại được
- [ ] Admin reset mật khẩu cho user
- [ ] Staff gọi endpoint quản lý user → 403
- [ ] Integration test phủ tạo, khóa/mở, reset và chặn quyền
