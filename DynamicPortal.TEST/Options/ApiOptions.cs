namespace DynamicPortal.TEST.Options;

public sealed class ApiOptions
{
    public string BaseUrl { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; } = 30;
}
