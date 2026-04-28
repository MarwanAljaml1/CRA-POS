using Muslim.Application.Users;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;

namespace DesktopApp
{
    public partial class RegisterView : BaseUserControl
    {
        private IUserService _service { get => (default(IUserService).Inject())!; }

        private RegisterDto NewUser { get; set; } = new RegisterDto { UserType = UserType.User };
        public RegisterView() { Loaded += OnLoaded; InitializeComponent(); }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;
            RoleComboBox.ItemsSource = Enum.GetValues<UserType>();
        }
        private void OnUserTypeChange(object sender, SelectionChangedEventArgs e)
            => NewUser.UserType = (UserType)RoleComboBox.SelectedItem;

        private async void OnSubmit(object sender, RoutedEventArgs e)
        {


            NewUser.Email = EmailTextBox.Text;
            NewUser.Password = PasswordBox.Password;
            NewUser.ConfirmPassword = ConfirmPasswordBox.Password;


            var result = await _service.Register(NewUser);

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
            ToastService.ShowSuccess("Registration successful! Please log in.");
            GoToLogin();
        }

        protected override void OnValidatorError(List<ValidatorError> validatorError)
        {

            ClearErrors([EmailErrorText, PasswordErrorText, ConfirmPasswordErrorText, RoleErrorText]);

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
                    case "ConfirmPassword":
                        SetError(ConfirmPasswordErrorText, error.ErrorMessage);
                        break;
                    case "UserType":
                        SetError(RoleErrorText, error.ErrorMessage);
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
}
