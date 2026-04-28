namespace DesktopApp.Base;

public abstract class BaseUserControl : UserControl
{

    protected static void SetError(TextBlock target, string? message)
    {
        if (target == null)
        {
            return;
        }

        target.Text = message ?? string.Empty;
        target.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;
    }

    protected static void ClearErrors(params TextBlock[] errorTargets)
    {
        foreach (var target in errorTargets)
        {
            SetError(target, null);
        }
    }

    #region goto methods
    protected void GoToRegister(object sender, RoutedEventArgs e) => GoToRegister();
    protected void GoToRegister() => GoTo<RegisterView>();

    protected void GoToLogin(object sender, RoutedEventArgs e) => GoToLogin();
    protected void GoToLogin() => GoTo<LoginView>();

    protected void GoToHello(object sender, RoutedEventArgs e) => GoToHello();
    protected void GoToHello() => GoTo<HelloView>();

    protected void GoToLog(object sender, RoutedEventArgs e) => GoToLog();
    protected void GoToLog() => GoTo<LogView>();

    protected void GoToInvoice(object sender, RoutedEventArgs e) => GoToInvoice();
    protected void GoToInvoice() => GoTo<InvoicesView>();

    protected void GoTo<T>() where T : UserControl, new()
    {
        ((MainWindow)Application.Current.MainWindow).NavigateToView(new T());
    }
    #endregion

    protected virtual void OnSuccess() => throw new NotImplementedException();

    protected virtual void OnValidatorError(List<ValidatorError> validatorError) => throw new NotImplementedException();

    protected virtual void OnFail(List<string> errors)
    {
        foreach (var error in errors)
        {
            ToastService.ShowError(error);
        }
    }

}
