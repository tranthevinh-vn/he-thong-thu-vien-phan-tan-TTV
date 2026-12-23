# Hệ thống thư viện và đặt mượn sách phân tán

Bài tập lớn học phần **Phát triển ứng dụng phân tán** — Đề tài 20.

## Kiến trúc

```
Client (ASP.NET Core MVC) -> Library API (Minimal API) -> RabbitMQ -> Reservation Worker -> PostgreSQL
        |                         |  \                                     |
        |                         |   +--> Redis (cache, lock, rate limit) |
        |                         +--------------> PostgreSQL <------------+
        |                                      |
        +--> Mailpit (email demo)       Audit/Statistics
```

## Công nghệ

- C# / .NET 10
- ASP.NET Core Minimal API (backend), ASP.NET Core MVC (client)
- PostgreSQL 16 + EF Core 10
- RabbitMQ 3.13 + `RabbitMQ.Client` 7.x
- Outbox pattern, idempotent consumer, correlation ID, health check, Serilog, retry/DLQ
- Optimistic concurrency (PostgreSQL `xmin`), tự động giải phóng đơn giữ sách hết hạn
- SignalR (thông báo trạng thái realtime), Testcontainers (test tích hợp)
- Cookie authentication + mật khẩu băm PBKDF2 (`PasswordHasher`), đăng ký tài khoản, hồ sơ cá nhân
- Redis 7: cache danh mục, distributed lock, rate limit đăng nhập/đăng ký (fail-open khi Redis lỗi)
- Mailpit: hộp thư demo SMTP, sẵn sàng cho email nhắc hạn ở phase sau
- API key nội bộ giữa MVC client và API
- HttpClient resilience (timeout, không retry POST để tránh tạo đơn trùng)
- Docker + Docker Compose

## Cấu trúc

```
src/
  Library.Contracts/    DTO, event, enum dùng chung
  Library.Data/         Entity, DbContext, migration
  Library.Api/          Minimal API + Outbox publisher
  Library.Worker/       Consumer xử lý đặt mượn
  Library.Audit/        Consumer audit/thống kê
  Library.Client.Web/   ASP.NET Core MVC client + SignalR hub
tests/Library.Tests/    Unit test
tests/Library.IntegrationTests/  Test tích hợp (Testcontainers PostgreSQL)
docs/                   Tài liệu, đề bài
docker-compose.infra.yml  PostgreSQL + RabbitMQ (dev)
docker-compose.yml        Full stack (demo)
```

## Yêu cầu môi trường

- .NET SDK 10
- Docker + Docker Compose v2 (chạy trong VM Ubuntu hoặc Docker Desktop)
- Visual Studio (workload ASP.NET and web development) hoặc VS Code

## Cấu hình

Sao chép `.env.example` thành `.env` và điền thông tin:

```bash
cp .env.example .env
```

- Dev (Windows -> VM): đặt `POSTGRES_HOST` / `RABBITMQ_HOST` = IP của VM (chế độ Bridged).
- Demo (trong VM): dùng service name `postgres` / `rabbitmq`.
- API key nội bộ: `LIBRARY_API_KEY` (mặc định `dev-internal-key-change-me`), map vào `ApiKey__Value`
  của API và `LibraryApi__ApiKey` của client.

### Đăng nhập demo

Client dùng cookie authentication; người dùng đăng nhập bằng email + mật khẩu, có thể tự đăng ký tài khoản bạn đọc mới và cập nhật hồ sơ/đổi mật khẩu tại **Hồ sơ**.

| Vai trò | Email | Mật khẩu |
|---------|-------|----------|
| Bạn đọc | `an@example.com`, `binh@example.com`, `cuong@example.com` | `ThuVien@123` |
| Thủ thư | `admin@example.com` | `ThuVien@123` |

Chỉ thủ thư được **Xác nhận mượn** / **Trả sách**. Các thao tác ghi vào API yêu cầu header
`X-Api-Key`; client tự gửi kèm `X-User-Id` của người đang đăng nhập.

## Chạy hạ tầng khi dev (trong VM Ubuntu)

```bash
docker compose -f docker-compose.infra.yml up -d
```

Kiểm tra: PostgreSQL `:5432`, RabbitMQ `:5672`, management `http://<VM_IP>:15672`.

Trên Windows kiểm tra kết nối:

```powershell
Test-NetConnection <VM_IP> -Port 5432
Test-NetConnection <VM_IP> -Port 5672
```

## Chạy ứng dụng (dev)

```bash
dotnet run --project src/Library.Api
dotnet run --project src/Library.Worker
dotnet run --project src/Library.Audit
dotnet run --project src/Library.Client.Web
```

Chạy kiểm thử:

```bash
dotnet test
```

Test tích hợp dùng Testcontainers (cần Docker đang chạy) và mặc định được bỏ qua:

```powershell
$env:RUN_INTEGRATION_TESTS = "1"
dotnet test tests/Library.IntegrationTests
```

Bộ unit test hiện có 89 test, bao phủ state machine, seed data, messaging, API key filter,
claims/role, nhãn trạng thái, view model sách, `LibraryApiClient`, các HTTP handler,
chính sách mật khẩu và cơ chế fail-open của rate limiter.

Bộ test tích hợp hiện có 31 test, kiểm tra API sách, đặt mượn, hủy đơn, mượn/trả, gia hạn,
thông báo, chi nhánh, luân chuyển, audit, thống kê, metadata bìa/đọc thử và luồng
đăng nhập/đăng ký/đổi mật khẩu/cập nhật hồ sơ trên PostgreSQL thật qua Testcontainers.

## Tính năng mới (đa chi nhánh, hàng chờ, thông báo, quản trị)

- **Đa chi nhánh & luân chuyển**: bản sách thuộc một chi nhánh (seed sẵn “Chi nhánh Trung tâm”);
  mỗi sách có `/books/{id}` kèm `WaitlistCount` và tồn kho theo chi nhánh. Yêu cầu đặt mượn có thể
  chọn `BranchId`; Worker ưu tiên bản sách đúng chi nhánh rồi mới đến chi nhánh khác.
  Thủ thư tạo/duyệt/từ chối/hoàn tất luân chuyển tại `/Admin/Transfers`.
- **Danh sách chờ giữ chỗ**: nếu không còn bản sách `Available`, Worker chuyển đơn sang
  `Waitlisted` và tạo `WaitlistEntry`; khi sách được trả/hủy/hết hạn giữ chỗ, `WaitlistAllocator`
  tự cấp bản sách cho người đầu hàng chờ và tạo thông báo “đến lượt nhận sách”.
  Người đọc thấy `WaitlistPosition` trong danh sách/chi tiết đơn và có thể hủy đơn đang chờ.
- **Gia hạn online**: chủ đơn tự gia hạn đơn `Borrowed` còn hạn, tối đa 1 lần (cấu hình
  `Reminders:MaxRenewals`), cộng thêm 14 ngày; không cho gia hạn nếu sách đang có người chờ.
- **Thông báo & email**: `/Notifications` liệt kê thông báo, đánh dấu đã đọc/tất cả đã đọc.
  `ReminderService` gửi thông báo + email nhắc sắp đến hạn (48 giờ) hoặc quá hạn qua SMTP;
  môi trường Docker dùng Mailpit (`http://localhost:8025`) để xem email demo.
- **Quản trị đầy đủ**: thêm/sửa/lưu trữ/khôi phục sách, upload ảnh bìa (JPG/PNG/WEBP ≤ 5MB,
  lưu volume `library_uploads`), quản lý bản sách theo chi nhánh, kệ sách và chi nhánh,
  nhập/xuất CSV đầu sách tại `/Admin/Books`, `/Admin/Inventory`, `/Admin/Branches`.
- **Tìm kiếm nâng cao & gợi ý**: lọc theo `author`, `publisher`, `yearFrom`, `yearTo`, `branchId`,
  `sort`, `includeArchived`; `/books/{id}/recommendations` gợi ý sách cùng thể loại/kệ.
- **Trạng thái mới**: `ReservationStatus.Waitlisted`, `BookCopyStatus.InTransit`;
  thông báo realtime/toast/badge đã hỗ trợ các trạng thái này.

## Chạy toàn hệ thống bằng Docker (demo)

```bash
docker compose up -d --build
```

- Client: `http://<VM_IP>:8081`
- API: `http://<VM_IP>:8080`
- Health check: `http://<VM_IP>:8080/health` (live: `/health/live`, ready: `/health/ready`)
- RabbitMQ management: `http://<VM_IP>:15672`
- Mailpit UI (email demo): `http://<VM_IP>:8025` — SMTP `:1025`
- Redis: `:6379` (cache/lock/rate limit; API và client fail-open nếu Redis không sẵn sàng)
- Khi chạy Docker, API tự động chạy migration (`Database__AutoMigrate=true`).

## API tối thiểu

| Method | Endpoint |
|--------|----------|
| POST | `/auth/login` (yêu cầu `X-Api-Key`) |
| POST | `/auth/register` (yêu cầu `X-Api-Key`) |
| POST | `/auth/change-password` (yêu cầu `X-Api-Key`, `X-User-Id`) |
| GET | `/users/{userId}` |
| PUT | `/users/{userId}/profile` (yêu cầu `X-Api-Key`, `X-User-Id`) |
| GET | `/books` (lọc `q`, `category`, `shelfId`, `availableOnly`, `author`, `publisher`, `yearFrom`, `yearTo`, `branchId`, `sort`, `includeArchived`) |
| GET | `/books/{id}` (kèm tồn kho theo chi nhánh, số người chờ) |
| GET | `/books/{id}/recommendations` |
| GET | `/books/categories` |
| GET | `/shelves` |
| GET | `/branches` |
| POST/PUT | `/branches`, `/branches/{id}` (thủ thư) |
| GET | `/users` |
| POST | `/reservations` (có thể kèm `branchId`) |
| GET | `/reservations?status=&take=100` |
| GET | `/reservations/{id}` |
| GET | `/reservations/recent?take=20` |
| GET | `/reservations/{id}/audit` |
| GET | `/users/{userId}/reservations` |
| POST | `/reservations/{id}/cancel` |
| POST | `/reservations/{id}/borrow` |
| POST | `/reservations/{id}/return` |
| POST | `/reservations/{id}/renew` (`X-User-Id` là chủ đơn) |
| GET | `/notifications`, `/notifications/unread-count`, `/notifications/recent` |
| POST | `/notifications/{id}/read`, `/notifications/read-all` |
| GET/POST | `/transfers`, `/transfers/{id}/approve|reject|complete` |
| CRUD | `/admin/books`, `/admin/books/{id}/archive|restore`, `/admin/copies`, `/admin/copies/{id}/archive|restore`, `/admin/shelves` |
| GET/POST | `/admin/books/export`, `/admin/books/import` (CSV) |
| GET | `/statistics/reservations` |
| GET | `/health` |

## Thông báo realtime, thống kê & bảo trì

- `Library.Client.Web` host SignalR hub tại `/hubs/notifications`; mỗi kết nối đã đăng nhập
  tự vào nhóm `user:{userId}` (thủ thư thêm nhóm `librarians`).
- `ReservationMonitorService` poll `/reservations/recent` mỗi 5 giây và phát `reservationUpdated`
  tới đúng nhóm của chủ đơn, không gửi cho người dùng khác.
- Cùng sự kiện được phát tới nhóm `librarians` dưới tên `adminReservationUpdated` để trang quản trị
  hiện nút **Tải lại** khi có thay đổi mới.
- Trình duyệt hiển thị toast và cập nhật badge trạng thái; trang chi tiết tự tải lại sau khi trạng thái đổi.
- Người đọc có thể hủy đơn khi còn `Pending` hoặc `Reserved`; hủy đơn `Reserved` trả bản sách về `Available`.
  API kiểm tra `X-User-Id` khớp chủ đơn và trả `403` nếu khác.
- Mỗi bạn đọc chỉ có tối đa một đơn đang hoạt động (`Pending`/`Reserved`/`Borrowed`) cho cùng một cuốn sách;
  API trả `409` và database có filtered unique index để chống trùng kể cả khi request đến đồng thời.
- `GET /statistics/reservations` trả tổng số đơn theo từng trạng thái và số đơn tạo trong ngày.
- `ReservationExpiryService` tự chuyển đơn `Reserved` quá hạn giữ sách sang `Rejected`
  (lý do "Hết hạn giữ sách"), trả bản sách về `Available` và phát `reservation.status-changed`.
- `MaintenanceService` dọn `OutboxMessages`/`ProcessedMessages` cũ theo thời hạn lưu trữ.
- Cấu hình trong `appsettings.json` của `Library.Api`:

```json
"Reservations": { "HoldHours": 48, "ExpiryCheckMinutes": 5, "LoanDays": 14 },
"Maintenance": { "IntervalMinutes": 60, "RetentionDays": 7 }
```

- `Borrow`/`Return` dùng optimistic concurrency `xmin`; nếu hai thao tác cập nhật cùng lúc,
  request sau trả `409 Conflict` thay vì ghi đè.
- `Borrow` chỉ hợp lệ khi đơn `Reserved` và bản sách đang `Reserved`; ghi `BorrowedAt` và hạn trả
  `DueDate = BorrowedAt + LoanDays` (mặc định 14 ngày). `Return` chỉ hợp lệ khi đơn `Borrowed` và bản sách
  đang `Borrowed`; ghi `ReturnedAt` và trả bản sách về `Available`.
- API `Borrow`/`Return` tự kiểm tra `X-User-Id` phải là tài khoản `Librarian`: thiếu header trả `401`,
  không đủ quyền trả `403`. Lỗi nghiệp vụ được trả về dạng `{ "error": "..." }` và client hiển thị nguyên văn.

## Bảo mật & độ ổn định

- `POST /reservations`, `POST /reservations/{id}/cancel`, `POST /reservations/{id}/borrow`,
  `POST /reservations/{id}/return` yêu cầu header `X-Api-Key` khớp `ApiKey:Value` của API.
- MVC client đăng nhập bằng cookie; `ReservationsController` yêu cầu đăng nhập, riêng
  Borrow/Return yêu cầu role `Librarian`. Người đọc chỉ xem được đơn của mình. API cũng xác minh lại
  role `Librarian` của `X-User-Id` cho Borrow/Return, không chỉ dựa vào controller.
- `/Admin` và toàn bộ `AdminController` yêu cầu role `Librarian`.
- `HttpClient` của client dùng timeout 30s và **tắt retry** để tránh gửi lặp yêu cầu tạo đơn.
- API key được so sánh bằng SHA-256 + `FixedTimeEquals`, không dùng so sánh chuỗi thông thường.
- Mọi request API đều có `X-Correlation-Id` (tự sinh nếu thiếu), được gắn vào Serilog và trả lại
  trong response, kể cả response lỗi.
- Exception chưa xử lý ở API trả `application/problem+json`; client có trang lỗi tiếng Việt khi production
  và developer exception page khi development.
- Khi API không sẵn sàng, trang chủ/books/shelves dùng fallback hoặc thông báo; trang đơn đặt mượn
  và chi tiết sách chuyển về danh sách kèm cảnh báo thay vì lỗi 500.
- Trang lỗi, 404 và khu vực giới thiệu đã được Việt hoá.

## Giao diện tra cứu

- Trang chủ lấy sách nổi bật và kệ sách từ API; nếu API chưa sẵn sàng thì dùng dữ liệu mẫu.
- `/Books` hiển thị dạng lưới thẻ, tìm theo từ khoá và lọc theo thể loại, kệ sách, sách còn trống.
- `/Shelves` liệt kê kệ chuyên đề; `/Shelves/{id}` hiển thị sách trên kệ kèm phân trang.
- Thẻ sách và trang chi tiết hiển thị ảnh bìa thật lưu cục bộ; nếu ảnh lỗi hoặc thiếu sẽ tự chuyển
  sang bìa gradient theo `CoverTheme` kèm tiêu đề sách.
- Trang chi tiết sách hiển thị metadata, nhà xuất bản, số trang, kệ và tình trạng bản sách; có nút
  **Đọc thử** mở PDF 5 trang công khai (nội dung minh họa tự biên soạn, không phải toàn văn).
- Nếu bạn đọc đã có đơn đang hoạt động cho cuốn sách, trang chi tiết hiển thị trạng thái đơn và liên kết
  đến đơn thay vì form đặt mượn mới; hạn trả và cảnh báo quá hạn hiển thị ở danh sách/chi tiết đơn và trang quản trị.

## Danh mục sách mẫu

- Seed gồm 30 đầu sách thật, mỗi cuốn 3 bản (tổng 90 bản), trải trên 7 kệ: Văn học Việt Nam (6),
  Tủ sách Bác Hồ (4), Khoa học tự nhiên (4), Kỹ năng sống (4), STEM & Sáng tạo (5), Nghệ thuật (3),
  Danh nhân thế giới (4).
- Thông tin thư mục (tác giả, nhà xuất bản, năm, ISBN-13, số trang) được kiểm tra mã kiểm tra ISBN;
  trường `PageCount` để trống nếu nguồn không xác định.
- Ảnh bìa thật nằm tại `src/Library.Client.Web/wwwroot/images/covers/{slug}.jpg`; mỗi đầu sách có
  một PDF đọc thử 5 trang tại `src/Library.Client.Web/wwwroot/previews/{slug}.pdf`, phục vụ công khai
  không cần đăng nhập.

## Trạng thái đặt mượn

`Pending -> Reserved -> Borrowed -> Returned` (hoặc `Rejected` khi hết bản/không hợp lệ,
hoặc `Cancelled` khi người đọc tự hủy lúc còn `Pending` hoặc `Reserved`).

## Trang quản trị

- `/Admin` (role `Librarian`) hiển thị thẻ thống kê theo trạng thái đơn, số đơn tạo hôm nay
  và quy mô tài nguyên (đầu sách, kệ, tài khoản).
- Danh sách đơn toàn hệ thống có tên/email bạn đọc, lọc theo trạng thái, tối đa 100 đơn gần nhất.
- Trang chi tiết đơn của thủ thư hiển thị thêm bạn đọc và bảng **Lịch sử xử lý** từ `AuditLogs`
  (sự kiện, trạng thái, correlation id).
- Khi có đơn đổi trạng thái, dashboard hiện banner nhắc tải lại thay vì tự động reload.
- Tab **Đầu sách** cho phép thêm/sửa/lưu trữ/khôi phục sách, upload ảnh bìa, xuất/nhập CSV.
- Tab **Kho & kệ sách** quản lý bản sách theo chi nhánh và kệ sách.
- Tab **Luân chuyển** tạo/duyệt/từ chối/hoàn tất yêu cầu chuyển bản sách giữa chi nhánh.
- Tab **Chi nhánh** thêm/sửa chi nhánh, bật/tắt hoạt động và xem tồn kho.

## Kịch bản demo

1. Trong VM: `docker compose up -d --build` (dev hạ tầng: `docker compose -f docker-compose.infra.yml up -d`).
2. Mở client `http://<VM_IP>:8081`, bấm **Đăng nhập** và chọn tài khoản demo.
3. Vào **Sách** → **Chi tiết** → **Đặt mượn** (đơn gắn với tài khoản đang đăng nhập).
4. Ở trang **Đặt mượn**, mở chi tiết đơn `Pending` và thử **Hủy đơn**; badge đổi sang `Cancelled`.
   Có thể thử hủy đơn `Reserved` để thấy bản sách được trả về `Available`; đặt lại cùng sách khi đơn cũ đã hủy.
5. API lưu đơn `Pending` + outbox trong cùng transaction; OutboxPublisher phát `reservation.requested`.
6. Worker khoá bản sách bằng `FOR UPDATE SKIP LOCKED`, cập nhật `Reserved` (hoặc `Waitlisted` + hàng chờ nếu hết bản) và ghi outbox `reservation.processed`.
7. Audit nhận cả hai event và ghi `AuditLogs`; theo dõi đơn ở mục **Đặt mượn**. Đặt một cuốn đã hết bản để thấy trạng thái **Chờ sách** và vị trí hàng chờ; trả sách để hệ thống tự cấp cho người chờ đầu tiên và gửi thông báo.
8. Đăng nhập bằng tài khoản thủ thư, mở **Quản trị** để xem thống kê, lọc đơn toàn hệ thống,
   xem lịch sử audit và **Xác nhận mượn** / **Trả sách**. Sau khi mượn, bạn đọc mở chi tiết đơn để **Gia hạn**;
   sau khi trả, đơn chuyển `Returned`, hiển thị ngày trả và bản sách về `Available`.
9. Thử tab **Đầu sách** (thêm sách, upload ảnh bìa, xuất/nhập CSV), **Kho & kệ sách**, **Luân chuyển**
   (tạo → duyệt → hoàn tất) và **Chi nhánh**; kiểm tra `/Notifications`.
10. Quan sát toast thông báo trạng thái realtime chỉ trên tài khoản sở hữu đơn; dashboard quản trị
    hiện banner tải lại; kiểm tra `GET /statistics/reservations`, `/reservations/{id}/audit` và Mailpit `http://<VM_IP>:8025`.
11. Kiểm tra `http://<VM_IP>:8080/health`, RabbitMQ management `http://<VM_IP>:15672`, log Serilog của 4 tiến trình.

## Lộ trình

- [x] Tuần 1: Khởi tạo solution, hạ tầng Docker
- [x] Tuần 2: Domain + EF migration + seed
- [x] Tuần 3: Read API + MVC tra cứu
- [x] Tuần 4: Reservation + Outbox
- [x] Tuần 5: Worker + chống oversell + idempotent + retry/DLQ
- [x] Tuần 6: Borrow/Return + Audit + Correlation ID
- [x] Tuần 7: Docker hóa full stack + resilience
- [x] Tuần 8: Test + báo cáo + demo
- [x] Tuần 9: Landing page, thông báo realtime, thống kê, test tích hợp
- [x] Tuần 10: Metadata sách/kệ, đăng nhập demo, API key, resilience, trang lỗi tiếng Việt
- [x] Tuần 11: Landing dùng dữ liệu thật, danh mục sách dạng thẻ, lọc thể loại/kệ/còn trống, trang kệ sách
- [x] Tuần 12: Hủy đơn Pending, realtime theo từng người dùng, cập nhật badge/toast đúng chủ đơn
- [x] Tuần 13: Dashboard quản trị, thống kê, danh sách đơn toàn hệ thống, lịch sử audit cho thủ thư
- [x] Tuần 14: Gia cố ổn định, correlation ID toàn API, ProblemDetails, API key constant-time, mở rộng unit test
- [x] Tuần 15: Danh mục 30 sách thật (90 bản), ảnh bìa thật cục bộ, PDF đọc thử 5 trang công khai
- [x] Tuần 16: Đăng nhập mật khẩu + hồ sơ, Redis cache/lock/rate limit, Mailpit/resilience
- [x] Tuần 17: Đa chi nhánh, hàng chờ giữ chỗ, luân chuyển, gia hạn online, thông báo/email nhắc hạn,
  quản trị CRUD + upload bìa + CSV, tìm kiếm nâng cao và gợi ý sách
