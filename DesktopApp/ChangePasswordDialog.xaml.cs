using Muslim.Domain.Users.Dtos;


namespace DesktopApp;

public partial class ChangePasswordDialog : Window
{
    public string CurrentPassword => CurrentPasswordBox.Password;
    public string NewPassword => NewPasswordBox.Password;
    public string ConfirmPassword => ConfirmPasswordBox.Password;

    public ChangePasswordDialog() { InitializeComponent(); }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateInputs()) return;
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private bool ValidateInputs()
    {
        ClearErrors();
        var dto = new ChangePasswordDto
        {
            CurrentPassword = CurrentPasswordBox.Password,
            NewPassword = NewPasswordBox.Password,
            ConfirmPassword = ConfirmPasswordBox.Password
        };

        List<ValidatorError> validatorErrors = ValidateResult.Errors(dto, out var isValid);

        if (!isValid)
        {
            foreach (var error in validatorErrors)
            {
                switch (error.PropertyName)
                {
                    case nameof(dto.CurrentPassword):
                        SetError(CurrentPasswordError, error.ErrorMessage);
                        break;
                    case nameof(dto.NewPassword):
                        SetError(NewPasswordError, error.ErrorMessage);
                        break;
                    case nameof(dto.ConfirmPassword):
                        SetError(ConfirmPasswordError, error.ErrorMessage);
                        break;
                }
            }
        }


        return isValid;
    }

    private void ClearErrors()
    {
        SetError(CurrentPasswordError, null);
        SetError(NewPasswordError, null);
        SetError(ConfirmPasswordError, null);
    }

    private static void SetError(TextBlock target, string? message)
    {
        target.Text = message ?? string.Empty;
        target.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;
    }
}
