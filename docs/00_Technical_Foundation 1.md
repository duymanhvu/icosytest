# Giai đoạn 0: Xây dựng Nền tảng Kỹ thuật (Technical Foundation Base)

Trước khi code UI hay gọi API, cấu trúc ứng dụng cần được thiết lập các chuẩn mực xử lý lỗi, quản lý trạng thái toàn cục, định nghĩa hằng số và chốt cách giao tiếp giữa UI với backend.

## Mục tiêu
- Có khung chạy ổn định để các phase sau chỉ tập trung vào nghiệp vụ.
- Không lặp lại logic lỗi, loading, cấu hình, map trạng thái ở từng màn hình.
- Chốt trước các quy ước dữ liệu để tránh phải sửa hàng loạt khi hệ thống lớn dần.

## 1. Global Exception Handling & Logging (Xử lý lỗi toàn cục)
Thay vì trang nào gọi API cũng phải `try...catch`, bạn cần xây dựng cơ chế xử lý tập trung:
- **`HttpClient Interceptor` (hoặc `DelegatingHandler`):** Chặn mọi request gửi đi để tự động đính kèm Token xác thực. Chặn mọi response trả về để bắt lỗi. Nếu API trả về 401 (Hết hạn token) -> Tự động redirect ra trang Login. Nếu trả về 500 -> Bắn ra Toast Notification thông báo lỗi hệ thống.
- **`<ErrorBoundary>` của Blazor:** Bọc toàn bộ `<Router>` bằng ErrorBoundary. Khi một Component bị crash (ví dụ lỗi NullReference), toàn bộ trang web không bị sập trắng trang (White screen of death) mà sẽ hiển thị UI thân thiện báo lỗi cho user.

## 2. Quản lý trạng thái hệ thống (State Management)
Có những dữ liệu không nên gọi lại API mỗi lần chuyển trang:
- **Global State Container:** Bạn cần viết một Service (đăng ký `Singleton` hoặc `Scoped` DI) để lưu trữ các tham số hệ thống từ bảng `SYSPARAMS` [1] và danh mục dùng chung từ bảng `ALLCODE` [2]. 
- Khi ứng dụng khởi động, nạp các tham số này vào State. Bất kỳ Component nào cần đọc cấu hình (như lấy tỷ giá, tham số cấu hình hiển thị `DISPLAYSETTING` [1]) chỉ cần đọc từ RAM ra, giảm thiểu tối đa tải cho Controller.

## 3. Định nghĩa Constants & Enums (Tối kỵ "Magic Strings")
Hệ thống QLDN sử dụng rất nhiều trạng thái dạng số hoặc mã ký tự. Nếu code cứng vào UI sẽ rất dễ sai sót. Cần tạo 1 folder `/Constants` để map với CSDL:
- **Enum User Status:** `STATUS` trong bảng `AU_USER` (1: Đang hoạt động, 2: Dừng, 3: Tạm khóa, 4: Bị khóa) [3].
- **Enum Project/Transaction Status:** `STATUS` trong bảng `PROJECT` và `TRANSACTIONLOG` ("DRAF": Lưu tạm, "SENT": Gửi duyệt, "COMP": Hoàn thành...) [4, 5].
- **Enum Data Types:** `DATATYPE` trong định nghĩa trường (C: string, N: number, D: date...) [6].
- **Constants cho AllCode:** Các chuỗi như `CDNAME = "SYSPARAMS"` hoặc `"COMMON"` [1].

## 4. Phân tách Model & DTO (Data Transfer Object)
- Không dùng chung Model CSDL thẳng cho UI. Cần tạo các file `RequestDTO` (khi form submit) và `ResponseDTO` (khi lấy dữ liệu về). 
- Ví dụ: Bảng `AU_USER` lưu mật khẩu mã hóa [3], khi truyền DTO xuống Blazor tuyệt đối không chứa trường Password này trừ khi ở form Đổi mật khẩu.

## 5. Cơ sở cho Đa ngôn ngữ (Localization) - Trù bị dài hạn
- Trong tài liệu thiết kế bảng `ALLCODE`, cấu trúc đã hỗ trợ sẵn `CONTENT` (tiếng Việt) và `CONTENTOTHER` (tiếng Anh) [2]. Do đó, Base của bạn cần setup sẵn `IStringLocalizer` của .NET. Hiện tại chưa cần làm style hay dịch thuật, nhưng các đoạn text hiển thị cần được bọc qua Localizer (VD: `@Loc["ProjectName"]`) để sau này bật cờ đa ngôn ngữ là hệ thống tự chạy, không phải bới lại từng dòng code.

## 6. Quy ước nền bắt buộc cho vòng đời dài
- Chốt lớp cấu hình bằng `appsettings` + `Options pattern` cho các nhóm như API endpoint, cache TTL, logging, feature flags.
- Chuẩn hóa một kiểu response chung cho mọi API hoặc service call, tối thiểu gồm: `Success`, `Message`, `Data`, `Errors`, `TotalCount` khi paging.
- Quy định sớm cách xử lý `Loading`, `Empty`, `NotFound`, `Unauthorized`, `Forbidden`, `ServerError` để mọi màn hình dùng chung.
- Định nghĩa chiến lược làm mới `ALLCODE` và `SYSPARAMS`: nạp khi khởi động, refresh theo TTL hoặc theo nút reload cấu hình.
- Nếu backend chưa chốt, phải ghi `Need Verify` ngay ở tài liệu để tránh xây nhầm theo giả định.

## Definition of Done
- App khởi động được với error handling tập trung.
- Có container trạng thái cho `ALLCODE` và `SYSPARAMS`.
- Có folder `Constants` và `DTO` rõ ràng, không bind thẳng UI vào model DB.
- Có điểm móc cho localization, logging và contract response chung.

## Trạng Thái Hiện Tại
- Đã đồng bộ trong code phần nền: `Options`, `Contracts`, `DTOs`, `Constants`, `State`, `Localization` và app shell cơ bản.
- `Program.cs` đã có `AddLocalization`, `AddAuthorizationCore`, `AddCascadingAuthenticationState`, binding cấu hình cho `Api`, `Catalog`, `Localization`, và preload catalog theo `RefreshOnStartup`.
- `App.razor` và `Routes.razor` đã chốt hướng nền: `lang` lấy từ `UiLocalizationOptions`, `CascadingAuthenticationState`, `ErrorBoundary` và route fallback an toàn.
- `CatalogState` đã được nâng lên singleton, có TTL, invalidate/refresh và giữ snapshot nền cho `ALLCODE`/`SYSPARAMS`.
- `BaseApiService<T>` đã có auth-aware request pipeline: gắn token từ session state, map 401/403 nhất quán và tự sign out khi unauthorized.
- `ALLCODE` và `SYSPARAMS` hiện được bootstrap từ cấu hình/provider, chưa phải nguồn API thật.
- Logging/telemetry pipeline thật, refresh token flow và external API contract vẫn để `Need Verify` cho phase backend tiếp theo.
