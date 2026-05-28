# Giai đoạn 1: Xây dựng Core Architecture (Phần Core & Base)

Giai đoạn này thiết lập nền tảng giao tiếp với Controller và quản lý State của ứng dụng.

## Mục tiêu
- Có lớp core đủ chuẩn để các module sau chỉ cần lắp ghép.
- Tách rõ dữ liệu, service, state và UI để tránh phụ thuộc vòng tròn.
- Giữ khả năng mở rộng khi sau này tách thành nhiều module hoặc nhiều backend.

## 1. Cấu trúc thư mục (Folder Structure)
- `/Contracts`: Định nghĩa request/response chung, paging, error envelope, permission model.
- `/DTOs`: Dữ liệu vào/ra cho form và API.
- `/Models`: Class map dữ liệu domain hoặc data model nội bộ.
- `/Services`: Lớp gọi API, auth service, state loader, catalog service.
- `/State`: State container cho `ALLCODE`, `SYSPARAMS`, user context, permissions.
- `/Components`: Các UI control dùng chung (bảng, nút bấm, modal, shell).
- `/Pages`: Các trang giao diện chức năng chính.
- `/Infrastructure`: Http pipeline, storage, adapter, mapper, logging helper.
- `/Constants`: Enum, status map, cache keys, route keys.
- `/Features`: Nhóm theo module nếu project bắt đầu lớn.

## 2. Base API Service (Giao tiếp Controller)
Tạo một `BaseApiService<T>` sử dụng `HttpClient` để thực hiện các lời gọi chuẩn CRUD (GET, POST, PUT, DELETE) xuống Controller hoặc API backend. Việc này giúp bạn không phải viết lại code gọi API cho từng bảng `PROJECT`, `AU_USER`, `DEPARTMENT`, v.v.

- Nên chuẩn hóa thêm các hàm `GetPagedAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`.
- Paging, sorting, filtering và cancellation token phải đi qua một contract chung.
- Nếu API trả về lỗi, service phải map được sang một kiểu lỗi dùng chung cho UI.
- Không cho UI gọi thẳng `HttpClient` ở từng component.

## 3. Quản lý Xác thực & Phân quyền (Authentication & Authorization)
- Kế thừa lớp `AuthenticationStateProvider` của Blazor để quản lý trạng thái đăng nhập.
- Khi user đăng nhập thành công, lưu thông tin Token/Cookie và gọi Controller để lấy danh sách quyền từ bảng `AU_USER_ROLE` [1] và `AU_ROLE_FUNCTION` [2].
- Viết một Custom Attribute hoặc Component `<AuthorizeView>` để bọc các nút bấm/chức năng. Nếu user không có `FUNCTIONID` tương ứng trong bảng `AU_ROLE_FUNCTION`, giao diện sẽ tự động ẩn nút đó đi [2].

## 4. Quy ước State và Session
- Có `UserContext` riêng cho user hiện tại, role hiện tại và danh sách quyền đang có.
- Có `CatalogState` riêng cho `ALLCODE` và `SYSPARAMS`.
- Không để component tự fetch lại các dữ liệu nền nếu state đã có sẵn.
- Nếu trạng thái thay đổi sau khi đăng nhập hoặc đổi ngữ cảnh, phải có cơ chế reload chủ động.

## 5. Quy ước DTO và Validation
- Không truyền model DB trực tiếp xuống form.
- Request DTO chỉ mang dữ liệu cần thiết cho thao tác hiện tại.
- Response DTO chỉ mang dữ liệu cần hiển thị.
- Validation đặt ở tầng form và tầng application để tránh dữ liệu bẩn đi sâu hơn vào hệ thống.

## 6. DoD
- Có cấu trúc thư mục rõ ràng cho core, state, contract và UI.
- Có `BaseApiService<T>` hoặc tương đương với contract dùng chung.
- Có auth state provider và permission service cơ bản.
- Có quy ước paging, error response và DTO thống nhất.

## Trạng Thái Hiện Tại
- Đã đồng bộ trong code: `BaseApiService<T>`, `ApiResult<T>`, `PagedRequest`, `PagedResult<T>`, `CatalogSnapshot`.
- `AuthenticationStateProvider` dạng custom đã có qua `AppAuthenticationStateProvider`, và session state tách riêng cho user/token/quyền.
- `ICatalogService`, `ConfigurationCatalogProvider`, `CatalogState` và `UserSessionState` đã có để giữ state và catalog bootstrap có TTL.
- `PermissionGate` và `HasPermission` đã có để làm nền cho ẩn/khóa chức năng.
- `BaseApiService<T>` đã gắn auth header từ session state và map lỗi 401/403 theo contract thống nhất, nhưng backend contract thật vẫn cần khớp khi API chính thức xuất hiện.
- Token storage bền vững hơn, refresh token và policy phân quyền chi tiết hơn vẫn chưa triển khai, nên tiếp tục xem là `Need Verify`.
