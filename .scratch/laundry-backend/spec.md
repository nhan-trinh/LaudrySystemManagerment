# Spec: Backend Quản lý dịch vụ giặt là

Status: ready-for-agent
Feature: laundry-backend
Repo: https://github.com/nhan-trinh/LaudrySystemManagerment

## Problem Statement

Cửa hàng giặt là đang quản lý đơn bằng sổ và Excel: đơn dễ thất lạc, không biết đơn nào đang ở công đoạn nào, giá tính tay dễ sai. Đặc biệt, số ký thực tế chỉ biết sau khi nhân viên mang đồ về tiệm cân lại, nên tổng tiền lúc nhận đơn luôn lệch so với thực tế; công nợ, tiền đã thu và doanh thu không đối soát được. Chủ cửa hàng không có báo cáo đáng tin cậy để biết hôm nay có bao nhiêu đơn, doanh thu bao nhiêu, đơn nào đang tắc.

Đồng thời đây là đồ án kết thúc môn, yêu cầu: C# .NET 10 (SDK 10.0.404), RESTful API, SQL Server (SSMS) với full migration, kiến trúc client-server, layered pattern tách interface rõ ràng, JWT cho authentication/authorization, và xác thực/ràng buộc dữ liệu chặt chẽ.

## Solution

Một backend RESTful nội bộ cho **một cửa hàng**, phục vụ hai vai trò **Admin** và **Staff**, với Swagger/Postman đóng vai client demo (chưa có frontend).

Hệ thống cho phép:

- Đăng nhập bằng JWT (access + refresh), phân quyền theo vai trò.
- Quản lý khách hàng, danh mục dịch vụ và bảng giá.
- Tạo đơn hàng với giá được chốt tại thời điểm tạo (snapshot), tự tính tổng tiền và phí giao nhận.
- Theo dõi đơn qua vòng đời 7 trạng thái, chặn chuyển trạng thái sai, lưu lịch sử.
- **Cân ký lại số lượng thực tế** sau khi nhận đồ, tính lại tiền, lưu vết từng lần điều chỉnh.
- Ghi nhận thanh toán nhiều lần (tiền mặt/chuyển khoản), hoàn tiền có kiểm soát (Admin).
- Điều phối nhận/trả đồ tận nơi với lịch hẹn và nhân viên phụ trách.
- Báo cáo dashboard, doanh thu theo ngày/tháng, đơn theo trạng thái.

Kiến trúc: 4 project `Domain` → `Application` → `Infrastructure` → `Api`; interface đặt ở Application, implementation ở Infrastructure; repository theo aggregate + `IUnitOfWork`; EF Core code-first là nguồn sự thật schema, kèm script SQL idempotent để apply qua SSMS.

## User Stories

### Xác thực & tài khoản

1. As an Admin, I want to log in with username and password, so that I can manage the shop's operations securely.
2. As a Staff member, I want to log in with my own account, so that every action I take is attributable to me.
3. As an authenticated user, I want a short-lived access token and a long-lived refresh token, so that I stay signed in without exposing my credentials repeatedly.
4. As an authenticated user, I want my refresh token to be rotated on every refresh, so that a stolen token cannot be reused indefinitely.
5. As a security-conscious Admin, I want a reused refresh token to revoke all of that user's sessions, so that token theft is contained.
6. As an authenticated user, I want to log out and have my refresh token revoked, so that my session ends immediately.
7. As a user who forgot their password, I want an Admin to reset it, so that I can regain access without sharing secrets.
8. As an Admin, I want to create Staff accounts, so that new employees can start working.
9. As an Admin, I want to deactivate an account, so that a former employee loses access immediately.
10. As an Admin, I want to reactivate a deactivated account, so that returning employees can work again.
11. As a user, I want to change my own password by providing the current one, so that I control my credentials.
12. As a user, I want to be locked out for 15 minutes after 5 failed logins, so that brute-force attempts are slowed down.
13. As an API consumer, I want authentication endpoints rate-limited, so that credential stuffing is harder.
14. As a user, I want clear Vietnamese error messages on login failure without revealing whether the username or password was wrong, so that account enumeration is prevented.

### Phân quyền

15. As an Admin, I want full access to every resource, so that I can operate and administer the system.
16. As a Staff member, I want to manage customers, orders, payments and delivery tasks, so that I can run daily operations.
17. As a Staff member, I want to read the service catalog but not modify it, so that pricing stays under Admin control.
18. As a Staff member, I want to be blocked from issuing refunds, so that money-out actions require Admin approval.
19. As a Staff member, I want to be blocked from viewing revenue reports, so that financial data stays restricted.
20. As a Staff member, I want to be blocked from soft-deleting or restoring records, so that data retention stays under Admin control.
21. As an API consumer, I want 401 for missing/invalid tokens and 403 for insufficient role, so that authorization failures are unambiguous.

### Khách hàng

22. As a Staff member, I want to create a customer with name, phone, address and note, so that I can register a new client quickly.
23. As a Staff member, I want the phone number to be required and unique among active customers, so that duplicate profiles are prevented.
24. As a Staff member, I want to search customers by phone or name, so that I can find them at the counter.
25. As a Staff member, I want to update customer details, so that addresses and notes stay current.
26. As an Admin, I want to soft-delete a customer, so that history is preserved while the profile disappears from active use.
27. As an Admin, I want to restore a soft-deleted customer, so that mistakes are reversible.
28. As a Staff member, I want to view a customer's order history, so that I can answer "đơn trước của tôi thế nào?".
29. As the system, I want to require a delivery address when an order includes delivery, so that shippers are never sent to an empty address.

### Danh mục dịch vụ

30. As an Admin, I want to create service categories, so that services are grouped sensibly.
31. As an Admin, I want to create services with name, category, unit (Kg/Piece/Set), unit price, estimated days and active flag, so that pricing is explicit.
32. As an Admin, I want to update a service's price, so that price changes are reflected in future orders only.
33. As an Admin, I want to deactivate a service, so that it cannot be chosen for new orders while old orders remain intact.
34. As a Staff member, I want to list only active services when creating an order, so that I cannot pick a retired service.
35. As an Admin, I want existing orders to keep their original service name, unit and price even after the service changes, so that historical bills are never rewritten.

### Đơn hàng

36. As a Staff member, I want to create an order for a customer with one or more items, so that the laundry intake is recorded.
37. As a Staff member, I want the server to snapshot unit price, unit and service name per item, so that later catalog changes do not alter the bill.
38. As a Staff member, I want the server to compute line totals, subtotal, delivery fee and grand total, so that arithmetic mistakes are impossible.
39. As a Staff member, I want an order code generated automatically per day (e.g. `LD-20261127-0001`), so that I can reference orders verbally.
40. As a Staff member, I want to attach an optional pickup task and/or delivery task when creating an order, so that the schedule is captured in one step.
41. As a Staff member, I want to edit an order's items before pickup, so that intake mistakes can be corrected.
42. As a Staff member, I want to move an order through Pending → Confirmed → PickedUp → Processing → Ready → Delivering → Completed, so that the shop floor knows the current stage.
43. As a Staff member, I want to cancel an order only before PickedUp, with a reason, so that cancelled work is explained.
44. As the system, I want to reject illegal transitions with `ORDER_INVALID_TRANSITION`, so that the state machine cannot be bypassed.
45. As a Staff member, I want to view an order's full status history (who, when, note), so that I can trace what happened.
46. As a Staff member, I want to list and filter orders by status, date range and customer, with pagination, so that I can find work quickly.
47. As a Staff member, I want concurrent edits to the same order to fail with 409 Conflict, so that two people cannot silently overwrite each other.
48. As a Staff member, I want to see the delivery fee broken out on the order, so that the customer understands the charge.

### Cân ký thực tế

49. As a Staff member, I want to adjust an item's quantity when the order is PickedUp or Processing, so that the bill reflects the actual weight.
50. As a Staff member, I want the order totals to recalculate immediately after an adjustment, so that the customer is charged correctly.
51. As a Staff member, I want each adjustment stored with old quantity, new quantity, who did it, when and why, so that disputes can be resolved.
52. As a Staff member, I want quantity adjustments blocked once the order is Ready, so that a finalized bill cannot change.
53. As the system, I want to reject quantity ≤ 0, so that nonsense bills are impossible.
54. As the system, I want to require whole numbers for Piece/Set units while allowing decimals for Kg, so that units stay meaningful.

### Thanh toán

55. As a Staff member, I want to record a cash payment for an order, so that counter payments are tracked.
56. As a Staff member, I want to record a bank-transfer payment, so that transfer customers are tracked too.
57. As a Staff member, I want to record multiple partial payments, so that deposits and final settlements both fit.
58. As the system, I want payment status derived from net paid versus total (Unpaid/PartiallyPaid/Paid/Refunded), so that it is never hand-edited.
59. As a Staff member, I want to see the remaining amount on an order, so that I know what to collect.
60. As the system, I want to reject a payment that exceeds the remaining amount, so that overpayment bugs surface early.
61. As an Admin, I want to issue a refund as a negative record linked to the original payment, with a reason, so that money-out is auditable.
62. As an Admin, I want refunds capped at the net amount paid, so that the shop cannot refund more than it received.
63. As a Staff member, I want to list all payments and refunds for an order, so that the cash drawer can be reconciled.

### Giao nhận

64. As a Staff member, I want to schedule a pickup with address and time, so that the shipper knows where and when.
65. As a Staff member, I want to schedule a delivery with address and time, so that completed orders reach customers.
66. As the system, I want scheduled times to be in the future and within 07:00–20:00, so that impossible appointments are rejected.
67. As a Staff member, I want to assign a delivery task to myself, so that ownership is explicit.
68. As a Staff member, I want to move a task through Scheduled → InProgress → Done or Failed, so that dispatch status is visible.
69. As the system, I want the delivery address snapshotted on the task, so that later customer edits do not rewrite history.
70. As the system, I want at most one pickup and one delivery task per order, so that the schedule stays unambiguous.
71. As a Staff member, I want to filter tasks assigned to me, so that I know my route.

### Báo cáo

72. As an Admin, I want a dashboard for today (orders by status, net revenue, tasks scheduled), so that I can start the day informed.
73. As an Admin, I want revenue grouped by day or month over a date range, so that I can see trends.
74. As an Admin, I want revenue computed as payments minus refunds, so that the number matches the cash drawer.
75. As an Admin, I want reports grouped by Asia/Ho_Chi_Minh dates, so that "today" matches the shop's day.
76. As an Admin, I want order counts by status over a date range, so that I can spot bottlenecks.

### Chất lượng & vận hành

77. As an API consumer, I want validation errors in Vietnamese under ProblemDetails `errors`, so that I can fix requests quickly.
78. As an API consumer, I want a stable machine-readable `code` on business errors, so that clients can branch on it.
79. As an API consumer, I want list endpoints to return `{items, page, pageSize, totalItems, totalPages}`, so that paging is uniform.
80. As an API consumer, I want sorting via `?sort=field:asc|desc`, so that ordering is predictable.
81. As a developer, I want Swagger UI with Bearer auth in development, so that I can exercise every endpoint.
82. As a developer, I want structured logs with requestId and userId, so that incidents can be traced.
83. As a developer, I want EF Core migrations plus an idempotent SQL script, so that the schema can be applied through SSMS.
84. As a developer, I want seeded demo data, so that the project can be demonstrated immediately after setup.
85. As a developer, I want README, GLOSSARY and ADRs in Vietnamese, so that the project is explainable at defense.
86. As a developer, I want CI to build and test on every push, so that regressions are caught early.

## Implementation Decisions

### Kiến trúc & module

- Solution gồm 4 module chính: **Domain** (entity, enum, business rule thuần), **Application** (interface, DTO, service, common), **Infrastructure** (EF Core, repository, JWT, BCrypt), **Api** (controller, middleware, extension). Chiều tham chiếu một chiều từ Api xuống Domain.
- Mọi interface nghiệp vụ/hạ tầng đặt ở Application; implementation ở Infrastructure. Api chỉ phụ thuộc Application + Infrastructure (để đăng ký DI).
- Repository theo aggregate (`IOrderRepository`, `ICustomerRepository`, `IServiceRepository`, `IUserRepository`, `IRefreshTokenRepository`, `IPaymentRepository`, `IDeliveryTaskRepository`, `IUnitOfWork`). Không dùng generic repository.
- Mapping DTO ↔ entity bằng extension method thủ công; không AutoMapper/Mapperly.
- Cấu hình nghiệp vụ qua `appsettings.json` + `IOptions<LaundrySettings>` (phí giao nhận, giờ làm việc, thời hạn token). Không có màn hình cấu hình.

### Dữ liệu

- SQL Server instance `MSSQLSERVER`, EF Core 10 code-first. Migration là nguồn sự thật; script idempotent sinh bằng `dotnet ef migrations script --idempotent` và commit.
- Khóa chính `int IDENTITY`. Thời gian lưu UTC. Tiền là `decimal(18,0)` (VND, không phần lẻ). Số lượng là `decimal(18,2)`.
- Audit `CreatedAt/UpdatedAt/CreatedBy/UpdatedBy` + `IsDeleted` trên bảng chính, global query filter cho soft delete. Bảng chi tiết cascade theo cha.
- Unique index có filter: `Customers.Phone WHERE IsDeleted = 0`; `Orders.OrderCode`; `Services.Name` (trong category, active).
- `Orders` và `Payments` có `rowversion`; lệch phiên bản trả 409.

### Schema

- `Users`: username unique, password hash (BCrypt), full name, phone, role (`Admin|Staff`), isActive, failedLoginCount, lockoutEnd, audit, soft delete.
- `RefreshTokens`: userId, token hash (SHA-256), expiresAt, createdAt, revokedAt, replacedByTokenId.
- `Customers`: full name, phone, address, note, audit, soft delete.
- `ServiceCategories`: name, description, audit, soft delete.
- `Services`: categoryId, name, unit (`Kg|Piece|Set`), unitPrice, estimatedDays, isActive, audit, soft delete.
- `Orders`: orderCode, customerId, status, paymentStatus, subtotal, deliveryFee, totalAmount, note, rowversion, audit.
- `OrderItems`: orderId, serviceId, serviceName snapshot, unit snapshot, unitPrice snapshot, quantity, lineTotal.
- `OrderItemAdjustments`: orderItemId, oldQuantity, newQuantity, adjustedAt, adjustedByUserId, note.
- `OrderStatusHistory`: orderId, fromStatus, toStatus, changedAt, changedByUserId, note.
- `Payments`: orderId, type (`Payment|Refund`), method (`Cash|BankTransfer`), amount (refund lưu số âm), paidAt, recordedByUserId, originalPaymentId (nullable, cho refund), note, rowversion.
- `DeliveryTasks`: orderId, type (`Pickup|Delivery`), scheduledAt, address snapshot, assignedStaffId (nullable), status (`Scheduled|InProgress|Done|Failed`), note.

### Vòng đời đơn hàng

Trạng thái: `Pending, Confirmed, PickedUp, Processing, Ready, Delivering, Completed, Cancelled`.

| Từ | Được chuyển sang |
|---|---|
| Pending | Confirmed, Cancelled |
| Confirmed | PickedUp, Cancelled |
| PickedUp | Processing |
| Processing | Ready |
| Ready | Delivering (nếu có delivery task), Completed (nếu không) |
| Delivering | Completed |
| Completed | — |
| Cancelled | — |

- Hủy chỉ trước `PickedUp`, bắt buộc có lý do.
- Mỗi transition kiểm tra trạng thái nguồn; sai trả lỗi `ORDER_INVALID_TRANSITION`.
- Mọi transition ghi `OrderStatusHistory`.

### Giá & cân ký

- Giá snapshot tại thời điểm tạo đơn; thay đổi catalog không ảnh hưởng đơn cũ.
- `LineTotal = UnitPrice × Quantity`; `Subtotal = Σ LineTotal`; `DeliveryFee = số task giao nhận × phí cấu hình`; `Total = Subtotal + DeliveryFee`.
- Phí giao nhận tính lại khi thêm/hủy task lúc đơn chưa `Completed`/`Cancelled`.
- Sửa item (thêm/xóa/số lượng) chỉ khi đơn ở `Pending`/`Confirmed`.
- Cân ký: chỉ sửa `Quantity` khi đơn `PickedUp`/`Processing`; ghi `OrderItemAdjustment`; tính lại tổng; khóa từ `Ready`.
- `Quantity > 0`; `Piece`/`Set` phải là số nguyên; `Kg` cho phép 2 chữ số thập phân.

### Thanh toán

- `PaymentStatus` suy ra từ `net = ΣPayment − ΣRefund`:
  - net = 0 và chưa có payment → `Unpaid`
  - net = 0 và đã có payment → `Refunded`
  - 0 < net < Total → `PartiallyPaid`
  - net ≥ Total → `Paid`
- Payment phải > 0 và không vượt quá `Total − net`.
- Refund chỉ Admin, phải gắn payment gốc, có lý do, và tổng refund không vượt net đã thu.
- Không tích hợp cổng thanh toán online.

### Giao nhận

- Tối đa 1 task `Pickup` + 1 task `Delivery` cho mỗi đơn.
- `ScheduledAt` phải ở tương lai và trong 07:00–20:00 (giờ VN).
- Địa chỉ snapshot tại thời điểm tạo task.
- Staff tự nhận task; chuyển `Scheduled → InProgress → Done|Failed`.
- Đơn có delivery bắt buộc customer có address.

### API

- Base path `/api/v1`, resource phẳng, controller-based `[ApiController]`.
- Đổi trạng thái: `PATCH /orders/{id}/status` body `{ status, note }`.
- Cân ký: `PATCH /orders/{orderId}/items/{itemId}/quantity` body `{ quantity, note }`.
- Thanh toán: `POST /orders/{id}/payments`; refund: `POST /payments/{id}/refund` (Admin).
- Lỗi trả `ProblemDetails` + field `code` (ví dụ `ORDER_INVALID_TRANSITION`, `PHONE_ALREADY_EXISTS`, `PAYMENT_EXCEEDS_REMAINING`, `TASK_TIME_OUT_OF_WINDOW`).
- List trả `{items, page, pageSize, totalItems, totalPages}`; sort `?sort=createdAt:desc`; filter qua query string.
- Swagger bật ở môi trường Development với Bearer auth.

### Xác thực & bảo mật

- JWT HS256; access token 15 phút; refresh token 7 ngày, lưu hash, rotate mỗi lần refresh, revoke khi logout, reuse → revoke toàn bộ token của user.
- Claims tối thiểu: `sub` (userId), `role`, `name`.
- Mật khẩu hash BCrypt; tối thiểu 8 ký tự, có chữ và số.
- Lockout 5 lần sai / 15 phút; rate limit 10 request/phút/IP cho `/auth/*`.
- JWT signing key và connection string nhạy cảm để trong user-secrets khi dev; không commit.

### Validation & lỗi

- DataAnnotations + `IValidatableObject` trên DTO; message tiếng Việt.
- Invariant nghiệp vụ (transition, cân ký, refund, thanh toán) kiểm trong domain/service, không chỉ dựa vào DTO.
- Middleware bắt exception toàn cục, trả ProblemDetails; Serilog log kèm requestId và userId.

### Test & CI

- CI GitHub Actions: restore → build → test trên mỗi push/PR.
- Integration test dùng DB `Laundry_Test`, recreate mỗi lần chạy.

### Tài liệu & quy trình

- README hướng dẫn chạy, tài khoản demo, lệnh migration; GLOSSARY thuật ngữ; 4–5 ADR (layering, JWT/refresh, EF migrations, repository pattern, soft delete).
- Git: `main` + feature branch ngắn hạn, Conventional Commits, commit cả script SQL generated.

## Testing Decisions

### Nguyên tắc

Test chỉ kiểm **hành vi bên ngoài** (HTTP request/response, giá trị trả về của domain), không kiểm private method, không assert cấu trúc nội bộ EF, không mock những thứ không cần thiết. Một test tốt đọc như một câu chuyện nghiệp vụ và chỉ đỏ khi hành vi thực sự sai.

### Seam 1 — HTTP API (chính, cao nhất)

- Dựng app thật bằng `WebApplicationFactory<Program>`, gọi endpoint qua HTTP.
- DB `Laundry_Test` trên cùng instance: `EnsureDeleted` → `Migrate` → seed tối thiểu cho mỗi lần chạy; test chạy tuần tự để tránh tranh chấp DB.
- Đăng nhập qua endpoint thật để lấy token; không giả mạo token trong test.
- Phủ: auth (login/refresh/logout/lockout/rate limit), phân quyền Admin/Staff, customer, catalog, toàn bộ vòng đời đơn, cân ký, payment/refund, delivery task, reports, validation và ProblemDetails.
- Assert trên status code, JSON body và `code` nghiệp vụ.

### Seam 2 — Domain/Application thuần (phụ)

- Unit test không DB, không HTTP cho: `OrderPricingCalculator` (line total, subtotal, delivery fee, làm tròn), transition guard của `Order`, rule cân ký (trạng thái cho phép, quantity > 0, số nguyên cho Piece/Set, khóa sau Ready).
- Dùng xUnit; không mock repository ở seam này.

### Prior art

Repo greenfield, chưa có test nào — bộ test đầu tiên sẽ đặt chuẩn: tên test theo hành vi (`AdjustQuantity_WhenOrderIsReady_IsRejected`), Arrange–Act–Assert, một assertion nghiệp vụ chính mỗi test.

## Out of Scope

- Frontend web/mobile; Swagger/Postman là client demo.
- Tài khoản khách hàng tự đăng nhập, customer portal.
- Role Shipper riêng.
- Voucher, khuyến mãi, giảm giá.
- Quản lý kho vật tư, upload ảnh quần áo.
- SMS/Email/Zalo/push notification.
- Cổng thanh toán online, đối soát ngân hàng tự động.
- Nhiều chi nhánh / multi-tenant.
- Docker, deploy IIS/Azure, hạ tầng production.
- Màn hình Admin sửa cấu hình (Settings table).
- Xuất báo cáo Excel/PDF.
- Audit log tổng quát ngoài các bảng đã nêu.

## Further Notes

- Thứ tự triển khai: Phase 0 scaffold + git + CI → Phase 1 Domain + EF + migration + script SQL (**dừng xin duyệt**) → Phase 2 Auth/JWT → Phase 3 Customer/Service → Phase 4 Order/state/pricing/cân ký → Phase 5 Payment/Delivery → Phase 6 Reports → Phase 7 Tests/seed/docs.
- Giá trị mặc định có thể chỉnh: phí giao nhận 20.000đ/task, giờ làm 07:00–20:00, access 15 phút, refresh 7 ngày, lockout 5 lần/15 phút.
- Seed demo: 1 Admin, 1 Staff, 6–8 dịch vụ, 10 khách, ~20 đơn trải đủ trạng thái, vài payment và delivery task; mật khẩu demo ghi trong README.
- Repo đích đang rỗng, public: `github.com/nhan-trinh/LaudrySystemManagerment`; push lên `main`.
- Chưa được implement khi chưa có duyệt của người dùng; mốc duyệt bắt buộc sau Phase 1.
