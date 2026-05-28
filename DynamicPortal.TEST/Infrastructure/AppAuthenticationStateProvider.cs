using System.Security.Claims;
using DynamicPortal.TEST.State;
using Microsoft.AspNetCore.Components.Authorization;

namespace DynamicPortal.TEST.Infrastructure;

public sealed class AppAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private readonly UserSessionState _sessionState;

    public AppAuthenticationStateProvider(UserSessionState sessionState)
    {
        _sessionState = sessionState;
        _sessionState.Changed += HandleSessionChanged;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = _sessionState.CurrentUser;
        if (user is null)
        {
            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId),
            new(ClaimTypes.Name, user.DisplayName)
        };

        claims.AddRange(user.FunctionIds.Select(functionId => new Claim("function", functionId)));

        var identity = new ClaimsIdentity(claims, "DynamicPortalSession");
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
    }

    private void HandleSessionChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void Dispose()
    {
        _sessionState.Changed -= HandleSessionChanged;
    }
}
