using DynamicPortal.TEST.State;

namespace DynamicPortal.TEST.Services;

public interface ICatalogService
{
    Task<CatalogSnapshot> LoadAsync(CancellationToken cancellationToken = default);
}
