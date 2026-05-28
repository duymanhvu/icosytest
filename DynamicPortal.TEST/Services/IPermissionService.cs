namespace DynamicPortal.TEST.Services;

public interface IPermissionService
{
    bool HasPermission(string? functionId);
}
