using DynamicPortal.TEST.DTOs;

namespace DynamicPortal.TEST.Services;

public interface IMenuService
{
    Task<IReadOnlyList<FunctionMenuItemDto>> GetMenuAsync(CancellationToken cancellationToken = default);
}
