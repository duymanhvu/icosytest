using DynamicPortal.TEST.DTOs;

namespace DynamicPortal.TEST.State;

public sealed class UserSessionState
{
    private UserSessionDto? _currentUser;

    public event Action? Changed;

    public UserSessionDto? CurrentUser => _currentUser;

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(_currentUser?.UserId);

    public string? AccessToken => _currentUser?.Token;

    public IReadOnlySet<string> FunctionIds => _currentUser?.FunctionIds ?? new HashSet<string>();

    public void SignIn(UserSessionDto user)
    {
        _currentUser = user;
        Changed?.Invoke();
    }

    public void SignOut()
    {
        _currentUser = null;
        Changed?.Invoke();
    }

    public bool HasPermission(string? functionId)
    {
        return string.IsNullOrWhiteSpace(functionId)
            || FunctionIds.Count == 0
            || FunctionIds.Contains(functionId, StringComparer.OrdinalIgnoreCase);
    }
}
