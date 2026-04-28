using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace DesktopApp;

public static class DialogService
{
    public static DialogOutcome ShowDialog(DialogOptions options)
    {
        if (Application.Current is null)
        {
            return DialogOutcome.None;
        }

        if (Application.Current.Dispatcher.CheckAccess())
        {
            return ShowInternal(options);
        }

        return Application.Current.Dispatcher.Invoke(() => ShowInternal(options));
    }

    public static Task<DialogOutcome> ShowDialogAsync(DialogOptions options)
    {
        return Task.Run(() => ShowDialog(options));
    }

    public static void ShowInformation(string title, string message, string okText = "OK")
    {
        ShowDialog(DialogOptions.Information(title, message, okText));
    }

    public static void ShowSuccess(string title, string message, string okText = "Great")
    {
        ShowDialog(DialogOptions.Success(title, message, okText));
    }

    public static void ShowWarning(string title, string message, string okText = "Got it")
    {
        ShowDialog(DialogOptions.Warning(title, message, okText));
    }

    public static void ShowError(string title, string message, string okText = "Close")
    {
        ShowDialog(DialogOptions.Error(title, message, okText));
    }

    public static bool ShowConfirmation(string title, string message, string confirmText = "Yes", string cancelText = "No")
    {
        var outcome = ShowDialog(DialogOptions.Confirmation(title, message, confirmText, cancelText));
        return outcome == DialogOutcome.Primary;
    }

    private static DialogOutcome ShowInternal(DialogOptions options)
    {
        var dialog = new CustomDialogWindow(options);
        var owner = ResolveOwnerWindow(dialog);
        if (owner != null)
        {
            dialog.Owner = owner;
        }

        var result = dialog.ShowDialog();
        return result == true ? dialog.Outcome : DialogOutcome.Cancelled;
    }

    private static Window? ResolveOwnerWindow(Window dialog)
    {
        if (Application.Current is null)
        {
            return null;
        }

        var activeWindow = Application.Current.Windows
            .OfType<Window>()
            .Where(w => w != dialog)
            .FirstOrDefault(w => w.IsActive);

        return activeWindow ?? Application.Current.MainWindow;
    }
}
