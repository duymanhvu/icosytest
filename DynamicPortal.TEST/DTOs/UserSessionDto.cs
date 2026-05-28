namespace DynamicPortal.TEST.DTOs;

public sealed class UserSessionDto
{
    public string UserId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? Token { get; set; }

    public string? RefreshToken { get; set; }

    public IReadOnlySet<string> FunctionIds { get; set; } = new HashSet<string>();
}
