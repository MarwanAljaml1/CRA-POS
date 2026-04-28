using Muslim.Application.Users;
using Muslim.Domain.Users.Dtos;

namespace DesktopApp;

public partial class LoginView : BaseUserControl
{
    private IUserService _service { get => (default(IUserService)).Inject()!; }
    public LoginView() => InitializeComponent();

    private async void OnSubmit(object sender, RoutedEventArgs e)
    {

        var result = await _service.Login(new LoginDto
        {
            Email = EmailTextBox.Text,
            Password = PasswordBox.Password
        });



        if (result.IsSuccess)
        {
            OnSuccess();
            return;
        }

        if (result.ValidatorError?.Any() == true)
        {
            OnValidatorError(result.ValidatorError);
            return;

        }

        if (result.Error?.Any() == true)
        {
            OnFail(result.Error);
            return;
        }

    }

    protected override void OnSuccess()
    {
        ToastService.ShowSuccess("Login success");
        GoToInvoice();
    }

    protected override void OnValidatorError(List<ValidatorError> validatorError)
    {

        ClearErrors([EmailErrorText, PasswordErrorText]);

        foreach (var error in validatorError)
        {
            switch (error.PropertyName)
            {
                case "Email":
                    SetError(EmailErrorText, error.ErrorMessage);
                    break;
                case "Password":
                    SetError(PasswordErrorText, error.ErrorMessage);
                    break;
                default:
                    ToastService.ShowError(error.ErrorMessage ?? "error");
                    break;
            }

        }
    }

    protected override void OnFail(List<string> errors)
    {
        ToastService.ShowError("Registration failed");
        base.OnFail(errors);
    }

}
