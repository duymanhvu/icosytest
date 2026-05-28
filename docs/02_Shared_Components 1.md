# Giai đoạn 2: Xây dựng Shared Components (Các Component dùng chung)

Đây là các khối block UI sẽ lặp lại ở mọi trang. Xây dựng tốt phần này sẽ giảm 50% thời gian code các trang sau.

## Mục tiêu
- Tạo bộ component nền có thể tái dùng trên toàn bộ hệ thống.
- Giảm tình trạng mỗi màn hình tự viết một kiểu bảng, một kiểu form, một kiểu dialog.
- Giữ UI nhất quán về hành vi, không bắt buộc nhất quán về style ở giai đoạn này.

## 1. Dynamic Menu (Menu động)
- **Nguồn dữ liệu:** Lấy từ Controller trả về bảng `AU_FUNCTION` [3].
- **Logic Code:** 
  - Lọc các bản ghi có `DISPLAYONMENU = 1` [3].
  - Dựa vào trường `ParentID` và `LEV` (Cấp chức năng) để viết một đệ quy (Recursive Component) trong Blazor render ra menu Đa cấp [3].

## 2. Base DataGrid (Bảng dữ liệu chuẩn)
- Tạo component `<BaseTable>` nhận vào `List<T>`.
- **Tính năng cần có:** 
  - Phân trang (Pagination) gọi API theo trang.
  - Sắp xếp (Sorting).
  - Component tìm kiếm chung.
  - Cột Actions (Sửa/Xóa/Xem chi tiết).
  - Hỗ trợ trạng thái loading, empty, lỗi và không có quyền.

## 3. System Dropdown (Danh sách chọn từ ALLCODE)
- Bảng `ALLCODE` sinh ra để chứa các danh mục tĩnh [4].
- Viết một component `<AllCodeSelect>` truyền vào tham số `CDNAME` và `CDTYPE` [4]. 
- Component này sẽ gọi API lấy danh sách và tự render thẻ `<select><option value="CDVAL">CONTENT</option></select>` [4].
- Cần có bản dùng lại cho `readonly`, `disabled`, `searchable` nếu sau này form nhiều.

## 4. Page Shell
- Tạo khung trang chuẩn cho tiêu đề, mô tả ngắn, breadcrumb và nhóm hành động trên cùng.
- Mọi trang chính nên đi qua cùng một shell để dễ mở rộng về sau.

## 5. Feedback Components
- `LoadingState`: Hiển thị khi đang đợi dữ liệu.
- `EmptyState`: Hiển thị khi chưa có dữ liệu hoặc không có kết quả lọc.
- `ErrorState`: Hiển thị khi có lỗi tải dữ liệu hoặc lỗi nghiệp vụ.
- `ConfirmDialog`: Xác nhận xóa, hủy, chuyển trạng thái.
- `Toast/Notification host`: Nhận thông báo thành công, lỗi, cảnh báo.

## 6. Form Shell
- `FormShell`: Khung form chuẩn với vùng nội dung, footer và nút lưu/hủy.
- `FieldShell`: Wrapper cho label, hint, validation message và trạng thái bắt buộc.
- `ValidationSummary`: Hiển thị lỗi tổng hợp cho form dài.

## 7. Modal Shell
- Khung modal chuẩn cho xem chi tiết, edit nhanh, confirm hoặc tra cứu.
- Nên dùng một chuẩn duy nhất để không sinh ra nhiều kiểu modal khó bảo trì.

## 8. Permission Gate
- Component/Directive để ẩn hoặc khóa nút, tab, field theo quyền.
- Không hardcode quyền trong từng màn hình.

## 9. DoD
- Có `BaseTable`, `AllCodeSelect`, `PageShell`, `FormShell`, `ConfirmDialog`.
- Có handling cho loading/empty/error/permission state.
- Các component dùng chung hoạt động độc lập với style, chỉ dựa vào hành vi.

## Trạng Thái Hiện Tại
- Đã có trong code: `BaseTable`, `AllCodeSelect`, `PageShell`, `FormShell`, `ModalShell`, `ConfirmDialog`, `PermissionGate`, `LoadingState`, `EmptyState`, `ErrorState`, `FieldShell`.
- Các component này đã có contract nền rõ hơn: loading/empty/error, retry, modal open/close two-way, label/hint/error cho field, và pager cơ bản cho table.
- `AllCodeSelect` đã đọc dữ liệu từ `CatalogState`, có trạng thái loading/error/retry, nhưng `searchable`, `readonly` nâng cao hoặc nguồn API thật vẫn để mở.
- `BaseTable` hiện hỗ trợ loading/empty/error/pager cơ bản; sorting/search/actions column chuẩn vẫn là phần tiếp theo.
- `ModalShell` và `ConfirmDialog` đã bỏ khỏi kiểu scaffold cũ, có backdrop/close flow rõ hơn nhưng vẫn giữ contract mở cho nghiệp vụ.
- `Dynamic Menu`, `Toast/Notification host` và `ValidationSummary` vẫn chưa được dựng thật, nên tiếp tục coi là phần còn lại của phase 02 hoặc phase kế tiếp.
