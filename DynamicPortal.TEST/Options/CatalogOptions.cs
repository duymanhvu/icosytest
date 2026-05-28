namespace DynamicPortal.TEST.Options;

public sealed class CatalogOptions
{
    public int TtlMinutes { get; set; } = 30;

    public bool RefreshOnStartup { get; set; } = true;
}
