using System.Net.Http.Json;
using System.Text.Json;
using DynamicPortal.TEST.Contracts;
using DynamicPortal.TEST.DTOs;
using DynamicPortal.TEST.State;

namespace DynamicPortal.TEST.Services;

public sealed class AuthService : IAuthService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly UserSessionState _sessionState;
    private readonly ILogger<AuthService> _logger;

    public AuthService(HttpClient httpClient, UserSessionState sessionState, ILogger<AuthService> logger)
    {
        _httpClient = httpClient;
        _sessionState = sessionState;
        _logger = logger;
    }

    public async Task<ApiResult<UserSessionDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Login request started. User={UserName}, Endpoint={Endpoint}", request.Username, "/vconnect/v1/auth/login");

            using var response = await _httpClient.PostAsJsonAsync("/vconnect/v1/auth/login", request, JsonOptions, cancellationToken);
            var rawBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogInformation("Login response received. User={UserName}, StatusCode={StatusCode}, Success={IsSuccessStatusCode}",
                request.Username,
                (int)response.StatusCode,
                response.IsSuccessStatusCode);

            ApiResult<LoginResponseDto>? result = null;
            if (!string.IsNullOrWhiteSpace(rawBody))
            {
                result = JsonSerializer.Deserialize<ApiResult<LoginResponseDto>>(rawBody, JsonOptions);
            }

            if (!response.IsSuccessStatusCode || result is null || !result.Success || result.Data is null)
            {
                _logger.LogWarning("Login failed. User={UserName}, StatusCode={StatusCode}, Message={Message}, ResponseBody={ResponseBody}",
                    request.Username,
                    (int)response.StatusCode,
                    result?.Message,
                    Truncate(rawBody));

                return ApiResult<UserSessionDto>.Fail(result?.Message ?? "Đăng nhập không thành công.");
            }

            var user = result.Data.User;
            var session = new UserSessionDto
            {
                UserId = user?.UserName ?? request.Username,
                DisplayName = string.IsNullOrWhiteSpace(user?.FullName) ? request.Username : user.FullName,
                Token = result.Data.AccessToken,
                RefreshToken = result.Data.RefreshToken,
                FunctionIds = user?.FunctionSettings
                    .Select(x => x.FunctionId)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new HashSet<string>()
            };

            _sessionState.SignIn(session);
            _logger.LogInformation("Login succeeded. User={UserName}, DisplayName={DisplayName}, FunctionCount={FunctionCount}",
                session.UserId,
                session.DisplayName,
                session.FunctionIds.Count);

            return ApiResult<UserSessionDto>.Ok(session, result.Message);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login request failed before receiving a valid response. User={UserName}", request.Username);

            return ApiResult<UserSessionDto>.Fail("Không thể kết nối dịch vụ đăng nhập.", new ApiError
            {
                Code = "CLIENT_ERROR",
                Message = ex.Message
            });
        }
    }

    public async Task<ApiResult<bool>> LogoutAsync(CancellationToken cancellationToken = default)
    {
        var refreshToken = _sessionState.CurrentUser?.RefreshToken;

        try
        {
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                var url = $"/vconnect/v1/auth/logout?refresh_token={Uri.EscapeDataString(refreshToken)}";
                _logger.LogInformation("Logout request started. Endpoint={Endpoint}, HasRefreshToken={HasRefreshToken}", "/vconnect/v1/auth/logout", true);

                using var response = await _httpClient.PostAsync(url, null, cancellationToken);
                var rawBody = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("Logout response received. StatusCode={StatusCode}, Success={IsSuccessStatusCode}",
                    (int)response.StatusCode,
                    response.IsSuccessStatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Logout failed. StatusCode={StatusCode}, ResponseBody={ResponseBody}", (int)response.StatusCode, Truncate(rawBody));
                    return ApiResult<bool>.Fail(string.IsNullOrWhiteSpace(rawBody) ? "Đăng xuất không thành công." : rawBody);
                }
            }
            else
            {
                _logger.LogInformation("Logout skipped remote API because refresh token is empty.");
            }

            return ApiResult<bool>.Ok(true, "Đăng xuất thành công.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Logout request failed before receiving a valid response.");

            return ApiResult<bool>.Fail("Không thể kết nối dịch vụ đăng xuất.", new ApiError
            {
                Code = "CLIENT_ERROR",
                Message = ex.Message
            });
        }
        finally
        {
            _sessionState.SignOut();
        }
    }

    private static string Truncate(string? value, int maxLength = 1000)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value.Length <= maxLength ? value : value[..maxLength] + "...";
    }
}
