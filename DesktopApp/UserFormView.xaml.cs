using System;
using System.Linq;
using Muslim.Application.Users;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;
using Muslim.Inject;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace DesktopApp;

public partial class UserFormView : UserControl
{
    private readonly UserManagementView _parentView;
    private IUserService _userService { get; set; }

    public UserFormView(UserManagementView parentView)
    {
        _userService = _userService.Inject()!;
        _parentView = parentView;
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        PopulateSelectors();
        InitializeForm();
    }

    private void PopulateSelectors()
    {
        RoleComboBox.ItemsSource = Enum.GetValues<UserType>();
    }

    private void InitializeForm()
    {
        FormTitle.Text = "Create User";
        FormSubtitle.Text = "Add a new user to the system";
        PasswordSection.Visibility = Visibility.Visible;
        RoleComboBox.SelectedItem = UserType.User;

        ClearErrors();
    }

    private void ClearErrors()
    {
        SetError(EmailErrorText, null);
        SetError(PasswordErrorText, null);
        SetError(ConfirmPasswordErrorText, null);
        SetError(RoleErrorText, null);
    }

    private static void SetError(TextBlock target, string? message)
    {
        if (target == null)
        {
            return;
        }

        target.Text = message ?? string.Empty;
        target.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;
    }

    private bool ValidateForm()
    {
        ClearErrors();
        var isValid = true;

        if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
        {
            SetError(EmailErrorText, "Email is required.");
            isValid = false;
        }
        else if (!Regex.IsMatch(EmailTextBox.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            SetError(EmailErrorText, "Invalid email format.");
            isValid = false;
        }

        if (RoleComboBox.SelectedItem is not UserType)
        {
            SetError(RoleErrorText, "Select a role.");
            isValid = false;
        }

        return isValid;
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateForm())
        {
            return;
        }

        await CreateUserAsync();
    }

    private async Task CreateUserAsync()
    {
        var dto = new CreateUserDto
        {
            Email = EmailTextBox.Text!.Trim(),
            Password = PasswordBox.Password,
            ConfirmPassword = ConfirmPasswordBox.Password,
            UserType = (UserType)RoleComboBox.SelectedItem!,
        };

        var result = await _userService.CreateAsync(dto);
        if (!HandleResultErrors(result))
        {
            return;
        }

        ToastService.ShowSuccess("User created successfully.");
        await _parentView.ReloadAsync();
        ReturnToParent();
    }






    private bool HandleResultErrors<T>(Muslim.Result.Result<T> result)
    {
        if (result.IsSuccess)
        {
            return true;
        }

        if (result.ValidatorError?.Any() == true)
        {
            var messages = result.ValidatorError.Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            DialogService.ShowWarning("Validation issue", string.Join(Environment.NewLine, messages));
            return false;
        }

        if (result.Error?.Any() == true)
        {
            DialogService.ShowError("Operation failed", string.Join(Environment.NewLine, result.Error));
            return false;
        }

        DialogService.ShowError("Operation failed", "Operation failed. Please try again.");
        return false;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        ReturnToParent();
    }

    private void ReturnToParent()
    {
        if (Application.Current.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateToView(_parentView);
        }
    }
}



