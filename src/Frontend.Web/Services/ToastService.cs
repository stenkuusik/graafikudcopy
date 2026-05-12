namespace Frontend.Web.Services;

public class ToastService
{
    public event Action<ToastMessage>? OnShow;

    public void ShowSuccess(string message)
        => OnShow?.Invoke(new ToastMessage("success", message));

    public void ShowError(string message)
        => OnShow?.Invoke(new ToastMessage("error", message));
}

public record ToastMessage(string Type, string Message);
