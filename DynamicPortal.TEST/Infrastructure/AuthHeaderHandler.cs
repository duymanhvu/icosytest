using DynamicPortal.TEST.State;

namespace DynamicPortal.TEST.Infrastructure;

public sealed class AuthHeaderHandler : DelegatingHandler
{
    private readonly UserSessionState _sessionState;

    public AuthHeaderHandler(UserSessionState sessionState)
    {
        _sessionState = sessionState;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(_sessionState.AccessToken))
        {
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _sessionState.AccessToken);
        }

        var response = await base.SendAsync(request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            _sessionState.SignOut();
        }

        return response;
    }
}
