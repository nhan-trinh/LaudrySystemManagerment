# 03: Gia cố auth

**What to build:** Tài khoản bị khóa tạm sau nhiều lần đăng nhập sai, endpoint auth bị giới hạn tần suất, người dùng tự đổi mật khẩu, và thông báo lỗi không tiết lộ tài khoản có tồn tại.

**Blocked by:** 02 (Đăng nhập & phiên JWT)

**Status:** ready-for-agent

- [ ] Sai mật khẩu 5 lần liên tiếp → khóa đăng nhập 15 phút, trả lỗi với code `ACCOUNT_LOCKED`
- [ ] Đăng nhập thành công reset bộ đếm lần sai
- [ ] Rate limit `/auth/*` 10 request/phút/IP, vượt trả 429
- [ ] Đổi mật khẩu yêu cầu mật khẩu hiện tại; mật khẩu mới tối thiểu 8 ký tự có chữ và số
- [ ] Message lỗi đăng nhập không phân biệt username sai hay password sai
- [ ] Integration test phủ lockout, rate limit và đổi mật khẩu
