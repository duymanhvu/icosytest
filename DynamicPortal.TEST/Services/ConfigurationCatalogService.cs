using DynamicPortal.TEST.DTOs;
using DynamicPortal.TEST.State;

namespace DynamicPortal.TEST.Services;

public sealed class ConfigurationCatalogService : ICatalogService
{
    public Task<CatalogSnapshot> LoadAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = new CatalogSnapshot
        {
            LoadedAt = DateTimeOffset.UtcNow,
            AllCodes =
            [
                new AllCodeItemDto { CdName = "COMMON", CdType = "STATUS", CdVal = "ACTIVE", Content = "Kích hoạt", ContentOther = "Active", Order = 1 },
                new AllCodeItemDto { CdName = "COMMON", CdType = "STATUS", CdVal = "INACTIVE", Content = "Tạm ngắt", ContentOther = "Inactive", Order = 2 },
                new AllCodeItemDto { CdName = "FORM", CdType = "FIELD_TYPE", CdVal = "textbox", Content = "Ô nhập text", ContentOther = "Textbox", Order = 1 },
                new AllCodeItemDto { CdName = "FORM", CdType = "FIELD_TYPE", CdVal = "number", Content = "Số", ContentOther = "Number", Order = 2 },
                new AllCodeItemDto { CdName = "FORM", CdType = "FIELD_TYPE", CdVal = "datetime", Content = "Ngày giờ", ContentOther = "Date time", Order = 3 }
            ],
            SysParams =
            [
                new SysParamDto { Name = "DISPLAYSETTING", Value = "DEFAULT", Description = "Need Verify: nguồn SYSPARAMS thật từ backend" }
            ]
        };

        return Task.FromResult(snapshot);
    }
}
