using DynamicPortal.TEST.DTOs;
using DynamicPortal.TEST.Options;
using DynamicPortal.TEST.Services;
using Microsoft.Extensions.Options;

namespace DynamicPortal.TEST.State;

public sealed class CatalogState
{
    private readonly ICatalogService _catalogService;
    private readonly CatalogOptions _options;
    private readonly SemaphoreSlim _reloadLock = new(1, 1);
    private CatalogSnapshot _snapshot = new();

    public CatalogState(ICatalogService catalogService, IOptions<CatalogOptions> options)
    {
        _catalogService = catalogService;
        _options = options.Value;
    }

    public event Action? Changed;

    public CatalogSnapshot Snapshot => _snapshot;

    public bool IsLoaded => _snapshot.LoadedAt != DateTimeOffset.MinValue;

    public bool IsExpired => !IsLoaded || DateTimeOffset.UtcNow - _snapshot.LoadedAt > TimeSpan.FromMinutes(_options.TtlMinutes);

    public async Task EnsureLoadedAsync(CancellationToken cancellationToken = default)
    {
        if (!IsExpired)
        {
            return;
        }

        await RefreshAsync(cancellationToken);
    }

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        await _reloadLock.WaitAsync(cancellationToken);
        try
        {
            _snapshot = await _catalogService.LoadAsync(cancellationToken);
            Changed?.Invoke();
        }
        finally
        {
            _reloadLock.Release();
        }
    }

    public IReadOnlyList<AllCodeItemDto> GetAllCodes(string cdName, string cdType)
    {
        return _snapshot.AllCodes
            .Where(x => string.Equals(x.CdName, cdName, StringComparison.OrdinalIgnoreCase)
                && string.Equals(x.CdType, cdType, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Order)
            .ThenBy(x => x.Content)
            .ToList();
    }

    public string? GetSysParam(string name)
    {
        return _snapshot.SysParams.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase))?.Value;
    }
}
