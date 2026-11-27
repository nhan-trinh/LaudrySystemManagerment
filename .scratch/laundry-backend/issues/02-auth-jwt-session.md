# 02: Đăng nhập & phiên JWT

**What to build:** Người dùng đăng nhập bằng username/password và nhận access token + refresh token; refresh xoay vòng token; logout thu hồi token; dùng lại token đã thu hồi thì toàn bộ phiên của user bị thu hồi. Endpoint bảo vệ yêu cầu JWT hợp lệ. Có sẵn tài khoản Admin seed để đăng nhập.

**Blocked by:** 01 (Scaffold walking skeleton)

**Status:** ready-for-agent

- [ ] Bảng `Users` + `RefreshTokens` + migration đầu tiên + script SQL idempotent
- [ ] Login đúng trả access token 15 phút + refresh token 7 ngày; sai trả 401 với message tiếng Việt không lộ username có tồn tại hay không
- [ ] Refresh trả cặp token mới và thu hồi token cũ (rotation)
- [ ] Dùng lại refresh token đã thu hồi → thu hồi toàn bộ token của user đó + 401
- [ ] Logout thu hồi refresh token hiện tại; token đã thu hồi không dùng được
- [ ] Endpoint bảo vệ trả 401 khi thiếu/sai token; access token chứa `sub`, `role`, `name`
- [ ] Seed Admin với mật khẩu hash BCrypt
- [ ] Integration test phủ login, refresh, logout và reuse detection
