namespace DynamicPortal.TEST.Services;

public enum ToastKind
{
    Success,
    Error,
    Warning,
    Info
}

public sealed record ToastMessage(Guid Id, ToastKind Kind, string Message, string? Title);

public sealed class ToastService
{
    private readonly List<ToastMessage> _messages = new();

    public event Action? Changed;

    public IReadOnlyList<ToastMessage> Messages => _messages;

    public void Success(string message, string? title = null) => Add(ToastKind.Success, message, title);

    public void Error(string message, string? title = null) => Add(ToastKind.Error, message, title);

    public void Warning(string message, string? title = null) => Add(ToastKind.Warning, message, title);

    public void Info(string message, string? title = null) => Add(ToastKind.Info, message, title);

    public void Dismiss(Guid id)
    {
        _messages.RemoveAll(x => x.Id == id);
        Changed?.Invoke();
    }

    private void Add(ToastKind kind, string message, string? title)
    {
        _messages.Add(new ToastMessage(Guid.NewGuid(), kind, message, title));
        Changed?.Invoke();
    }
}
