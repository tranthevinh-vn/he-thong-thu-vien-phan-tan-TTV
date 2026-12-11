# Hệ thống thư viện và đặt mượn sách phân tán

Bài tập lớn học phần **Phát triển ứng dụng phân tán** — Đề tài 20.

## Kiến trúc

```
Client (ASP.NET Core MVC) -> Library API (Minimal API) -> RabbitMQ -> Reservation Worker -> PostgreSQL
                                  |                                        |
                                  +--------------> PostgreSQL <------------+
                                  |
                            Audit/Statistics
```

## Công nghệ

- C# / .NET 10
- ASP.NET Core Minimal API (backend), ASP.NET Core MVC (client)
- PostgreSQL 16 + EF Core 10
- RabbitMQ 3.13 + `RabbitMQ.Client` 7.x
- Outbox pattern, idempotent consumer, correlation ID, health check, Serilog, retry/DLQ
- Optimistic concurrency (PostgreSQL `xmin`), tự động giải phóng đơn giữ sách hết hạn
- SignalR (thông báo trạng thái realtime), Testcontainers (test tích hợp)
- Cookie authentication (demo) + API key nội bộ giữa MVC client và API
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

Client dùng cookie authentication với danh sách tài khoản seed sẵn (chưa có mật khẩu):

| Vai trò | Email |
|---------|-------|
| Bạn đọc | `an@example.com`, `binh@example.com`, `chi@example.com` |
| Thủ thư | `admin@example.com` |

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

Bộ unit test hiện có 74 test, bao phủ state machine, seed data, messaging, API key filter,
claims/role, nhãn trạng thái, view model sách, `LibraryApiClient` và các HTTP handler.

## Chạy toàn hệ thống bằng Docker (demo)

```bash
docker compose up -d --build
```

- Client: `http://<VM_IP>:8081`
- API: `http://<VM_IP>:8080`
- Health check: `http://<VM_IP>:8080/health` (live: `/health/live`, ready: `/health/ready`)
- RabbitMQ management: `http://<VM_IP>:15672`
- Khi chạy Docker, API tự động chạy migration (`Database__AutoMigrate=true`).

## API tối thiểu

| Method | Endpoint |
|--------|----------|
| GET | `/books` (lọc `q`, `category`, `shelfId`, `availableOnly`) |
| GET | `/books/{id}` |
| GET | `/books/categories` |
| GET | `/shelves` |
| GET | `/users` |
| POST | `/reservations` |
| GET | `/reservations?status=&take=100` |
| GET | `/reservations/{id}` |
| GET | `/reservations/recent?take=20` |
| GET | `/reservations/{id}/audit` |
| GET | `/users/{userId}/reservations` |
| POST | `/reservations/{id}/cancel` |
| POST | `/reservations/{id}/borrow` |
| POST | `/reservations/{id}/return` |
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
- Người đọc có thể hủy đơn khi còn `Pending`; API kiểm tra `X-User-Id` khớp chủ đơn và trả `403` nếu khác.
- `GET /statistics/reservations` trả tổng số đơn theo từng trạng thái và số đơn tạo trong ngày.
- `ReservationExpiryService` tự chuyển đơn `Reserved` quá hạn giữ sách sang `Rejected`
  (lý do "Hết hạn giữ sách"), trả bản sách về `Available` và phát `reservation.status-changed`.
- `MaintenanceService` dọn `OutboxMessages`/`ProcessedMessages` cũ theo thời hạn lưu trữ.
- Cấu hình trong `appsettings.json` của `Library.Api`:

```json
"Reservations": { "HoldHours": 48, "ExpiryCheckMinutes": 5 },
"Maintenance": { "IntervalMinutes": 60, "RetentionDays": 7 }
```

- `Borrow`/`Return` dùng optimistic concurrency `xmin`; nếu hai thao tác cập nhật cùng lúc,
  request sau trả `409 Conflict` thay vì ghi đè.

## Bảo mật & độ ổn định

- `POST /reservations`, `POST /reservations/{id}/cancel`, `POST /reservations/{id}/borrow`,
  `POST /reservations/{id}/return` yêu cầu header `X-Api-Key` khớp `ApiKey:Value` của API.
- MVC client đăng nhập bằng cookie; `ReservationsController` yêu cầu đăng nhập, riêng
  Borrow/Return yêu cầu role `Librarian`. Người đọc chỉ xem được đơn của mình.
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
- Trang chi tiết sách hiển thị bìa gradient, metadata, nhà xuất bản, số trang, kệ và tình trạng bản sách.

## Trạng thái đặt mượn

`Pending -> Reserved -> Borrowed -> Returned` (hoặc `Rejected` khi hết bản/không hợp lệ,
hoặc `Cancelled` khi người đọc tự hủy lúc còn `Pending`).

## Trang quản trị

- `/Admin` (role `Librarian`) hiển thị thẻ thống kê theo trạng thái đơn, số đơn tạo hôm nay
  và quy mô tài nguyên (đầu sách, kệ, tài khoản).
- Danh sách đơn toàn hệ thống có tên/email bạn đọc, lọc theo trạng thái, tối đa 100 đơn gần nhất.
- Trang chi tiết đơn của thủ thư hiển thị thêm bạn đọc và bảng **Lịch sử xử lý** từ `AuditLogs`
  (sự kiện, trạng thái, correlation id).
- Khi có đơn đổi trạng thái, dashboard hiện banner nhắc tải lại thay vì tự động reload.

## Kịch bản demo

1. Trong VM: `docker compose up -d --build` (dev hạ tầng: `docker compose -f docker-compose.infra.yml up -d`).
2. Mở client `http://<VM_IP>:8081`, bấm **Đăng nhập** và chọn tài khoản demo.
3. Vào **Sách** → **Chi tiết** → **Đặt mượn** (đơn gắn với tài khoản đang đăng nhập).
4. Ở trang **Đặt mượn**, mở chi tiết đơn `Pending` và thử **Hủy đơn**; badge đổi sang `Cancelled`.
5. API lưu đơn `Pending` + outbox trong cùng transaction; OutboxPublisher phát `reservation.requested`.
6. Worker khoá bản sách bằng `FOR UPDATE SKIP LOCKED`, cập nhật `Reserved`/`Rejected` và ghi outbox `reservation.processed`.
7. Audit nhận cả hai event và ghi `AuditLogs`; theo dõi đơn ở mục **Đặt mượn**.
8. Đăng nhập bằng tài khoản thủ thư, mở **Quản trị** để xem thống kê, lọc đơn toàn hệ thống,
   xem lịch sử audit và **Xác nhận mượn** / **Trả sách**.
9. Quan sát toast thông báo trạng thái realtime chỉ trên tài khoản sở hữu đơn; dashboard quản trị
   hiện banner tải lại; kiểm tra `GET /statistics/reservations` và `/reservations/{id}/audit`.
10. Kiểm tra `http://<VM_IP>:8080/health`, RabbitMQ management `http://<VM_IP>:15672`, log Serilog của 4 tiến trình.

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
