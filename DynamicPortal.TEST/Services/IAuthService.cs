using DynamicPortal.TEST.Contracts;
using DynamicPortal.TEST.DTOs;

namespace DynamicPortal.TEST.Services;

public interface IAuthService
{
    Task<ApiResult<UserSessionDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> LogoutAsync(CancellationToken cancellationToken = default);
}
