using System;
using System.Windows;
using System.Windows.Controls;

namespace DesktopApp;

public partial class ResetPasswordDialog : Window
{
    public string NewPassword => NewPasswordBox.Password;
    public string ConfirmPassword => ConfirmPasswordBox.Password;

    public ResetPasswordDialog()
    {
        InitializeComponent();
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateInputs())
        {
            return;
        }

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
        var isValid = true;

        if (string.IsNullOrWhiteSpace(NewPasswordBox.Password))
        {
            SetError(NewPasswordError, "New password is required.");
            isValid = false;
        }
        else if (NewPasswordBox.Password.Length < 6)
        {
            SetError(NewPasswordError, "Password must be at least 6 characters.");
            isValid = false;
        }
        else
        {
            SetError(NewPasswordError, null);
        }

        if (!string.Equals(NewPasswordBox.Password, ConfirmPasswordBox.Password, StringComparison.Ordinal))
        {
            SetError(ConfirmPasswordError, "Passwords do not match.");
            isValid = false;
        }
        else
        {
            SetError(ConfirmPasswordError, null);
        }

        return isValid;
    }

    private static void SetError(TextBlock target, string? message)
    {
        target.Text = message ?? string.Empty;
        target.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;
    }
}
