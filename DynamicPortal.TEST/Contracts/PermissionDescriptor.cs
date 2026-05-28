namespace DynamicPortal.TEST.Contracts;

public sealed class PermissionDescriptor
{
    public string FunctionId { get; set; } = string.Empty;

    public bool CanView { get; set; } = true;

    public bool CanCreate { get; set; }

    public bool CanUpdate { get; set; }

    public bool CanDelete { get; set; }
}
