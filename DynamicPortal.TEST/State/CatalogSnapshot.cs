using DynamicPortal.TEST.DTOs;

namespace DynamicPortal.TEST.State;

public sealed class CatalogSnapshot
{
    public IReadOnlyList<AllCodeItemDto> AllCodes { get; init; } = Array.Empty<AllCodeItemDto>();

    public IReadOnlyList<SysParamDto> SysParams { get; init; } = Array.Empty<SysParamDto>();

    public DateTimeOffset LoadedAt { get; init; } = DateTimeOffset.MinValue;
}
