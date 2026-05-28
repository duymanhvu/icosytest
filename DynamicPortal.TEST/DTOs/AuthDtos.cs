using System.Text.Json.Serialization;

namespace DynamicPortal.TEST.DTOs;

public sealed class LoginRequestDto
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("grant_type")]
    public string GrantType { get; set; } = "password";

    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; set; } = string.Empty;
}

public sealed class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTimeOffset? AccessTokenExpiredAtUtc { get; set; }

    public DateTimeOffset? RefreshTokenExpiredAtUtc { get; set; }

    public LoginUserDto? User { get; set; }
}

public sealed class LoginUserDto
{
    [JsonPropertyName("user_Name")]
    public string UserName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    [JsonPropertyName("com_Id")]
    public string ComId { get; set; } = string.Empty;

    [JsonPropertyName("user_Type")]
    public int UserType { get; set; }

    [JsonPropertyName("department_Id")]
    public int DepartmentId { get; set; }

    public int Use2FA { get; set; }

    public IReadOnlyList<FunctionSettingDto> FunctionSettings { get; set; } = Array.Empty<FunctionSettingDto>();
}

public sealed class FunctionSettingDto
{
    public string FunctionId { get; set; } = string.Empty;
}
