using DynamicPortal.TEST.DTOs;

namespace DynamicPortal.TEST.Services;

public sealed class ConfigurationMenuService : IMenuService
{
    public Task<IReadOnlyList<FunctionMenuItemDto>> GetMenuAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FunctionMenuItemDto> items =
        [
            new() { FunctionId = "dashboard", Title = "Dashboard", Url = "/", Icon = "dashboard", Level = 1, Order = 1 },
            new() { FunctionId = "system", Title = "Quản trị hệ thống", Icon = "settings", Level = 1, Order = 2 },
            new() { FunctionId = "system.users", ParentId = "system", Title = "Người dùng", Url = "/system/users", Level = 2, Order = 1 },
            new() { FunctionId = "system.roles", ParentId = "system", Title = "Vai trò & Quyền", Url = "/system/roles", Level = 2, Order = 2 },
            new() { FunctionId = "issuer", Title = "Tổ chức phát hành", Icon = "corporate_fare", Level = 1, Order = 3 },
            new() { FunctionId = "issuer.unassigned", ParentId = "issuer", Title = "DS CK chưa gán quyền", Url = "/issuer/unassigned", Icon = "radio_button_unchecked", Level = 2, Order = 1 },
            new() { FunctionId = "issuer.organizations", ParentId = "issuer", Title = "Quản lý TCPH", Url = "/issuer/organizations", Icon = "radio_button_unchecked", Level = 2, Order = 2 },
            new() { FunctionId = "issuer.sent", ParentId = "issuer", Title = "Thông tin gửi TCPH", Url = "/issuer/sent", Icon = "radio_button_unchecked", Level = 2, Order = 3 },
            new() { FunctionId = "issuer.other", ParentId = "issuer", Title = "Hồ sơ khác từ TCPH", Url = "/issuer/other-files", Icon = "radio_button_unchecked", Level = 2, Order = 4 },
            new() { FunctionId = "issuer.securities", ParentId = "issuer", Title = "Quản lý mã CK", Url = "/issuer/securities", Icon = "radio_button_unchecked", Level = 2, Order = 5 },
            new() { FunctionId = "issuer.fees", ParentId = "issuer", Title = "Quản lý biểu phí", Url = "/issuer/fees", Icon = "radio_button_unchecked", Level = 2, Order = 6 },
            new() { FunctionId = "issuer.first", ParentId = "issuer", Title = "Hồ sơ đăng ký lần đầu", Url = "/admin/forms", Icon = "radio_button_unchecked", Level = 2, Order = 7 },
            new() { FunctionId = "report", Title = "Báo cáo & Tra cứu", Icon = "description", Level = 1, Order = 4 },
            new() { FunctionId = "news", Title = "Quản trị tin tức", Url = "/news", Icon = "newspaper", Level = 1, Order = 5 }
        ];

        return Task.FromResult(items);
    }
}
