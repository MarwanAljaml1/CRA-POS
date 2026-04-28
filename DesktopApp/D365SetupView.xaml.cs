using Muslim.Application.D365;
using Muslim.Domain.D365.Dtos;

namespace DesktopApp;

public partial class D365SetupView : BaseUserControl
{
    private readonly ID365InfoService _service = (default(ID365InfoService).Inject()!);

    public D365SetupView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;

        var result = await _service.GetCurrentAsync().ConfigureAwait(false);
        if (!result.IsSuccess || result.Response is not D365InfoDto info)
        {
            return;
        }

        await Dispatcher.InvokeAsync(() =>
        {
            ClientIdTextBox.Text = info.ClientId;
            ClientSecretBox.Password = info.ClientSecret;
            TenantIdTextBox.Text = info.TenantId;
            ResourceUrlTextBox.Text = info.ResourceUrl;
            AuthorityUrlTextBox.Text = info.AuthorityUrl;
            GrantTypeTextBox.Text = string.IsNullOrWhiteSpace(info.GrantType) ? "client_credentials" : info.GrantType;
        });
    }

    private async void OnSubmit(object sender, RoutedEventArgs e)
    {
        SaveButton.IsEnabled = false;

        try
        {

            var result = await _service.SaveAsync(new D365InfoDto
            {
                ClientId = ClientIdTextBox.Text.Trim(),
                ClientSecret = ClientSecretBox.Password,
                TenantId = TenantIdTextBox.Text.Trim(),
                ResourceUrl = ResourceUrlTextBox.Text.Trim(),
                AuthorityUrl = AuthorityUrlTextBox.Text.Trim(),
                GrantType = string.IsNullOrWhiteSpace(GrantTypeTextBox.Text)
                    ? "client_credentials"
                    : GrantTypeTextBox.Text.Trim()
            });


            if (result.IsSuccess)
            {
                OnSuccess();
                return;
            }

            if (result.ValidatorError?.Any() == true)
            {
                OnValidatorError(result.ValidatorError!);
                return;
            }

            if (result.Error?.Any() == true)
            {
                OnFail(result.Error!);
                return;
            }

        }
        finally
        {
            SaveButton.IsEnabled = true;
        }
    }

    protected override void OnSuccess()
    {
        ToastService.ShowSuccess("D365 configuration saved successfully.");
        GoToHello();
    }

    protected override void OnValidatorError(List<ValidatorError> validatorError)
    {
        ClearErrors([ClientIdErrorText, ClientSecretErrorText, TenantIdErrorText, ResourceUrlErrorText, AuthorityUrlErrorText, GrantTypeErrorText]);

        foreach (var error in validatorError)
        {
            switch (error.PropertyName)
            {
                case "ClientId":
                    SetError(ClientIdErrorText, error.ErrorMessage);
                    break;
                case "ClientSecret":
                    SetError(ClientSecretErrorText, error.ErrorMessage);
                    break;
                case "TenantId":
                    SetError(TenantIdErrorText, error.ErrorMessage);
                    break;
                case "ResourceUrl":
                    SetError(ResourceUrlErrorText, error.ErrorMessage);
                    break;
                case "AuthorityUrl":
                    SetError(AuthorityUrlErrorText, error.ErrorMessage);
                    break;
                case "GrantType":
                    SetError(GrantTypeErrorText, error.ErrorMessage);
                    break;
            }
        }
    }

    protected override void OnFail(List<string> errors)
    {
        ToastService.ShowError("Failed to save D365 configuration.");
        base.OnFail(errors);
    }
}
