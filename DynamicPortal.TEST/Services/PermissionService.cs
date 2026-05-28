using DynamicPortal.TEST.State;

namespace DynamicPortal.TEST.Services;

public sealed class PermissionService : IPermissionService
{
    private readonly UserSessionState _sessionState;

    public PermissionService(UserSessionState sessionState)
    {
        _sessionState = sessionState;
    }

    public bool HasPermission(string? functionId)
    {
        return _sessionState.HasPermission(functionId);
    }
}
