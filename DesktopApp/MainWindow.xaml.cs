using Muslim.Application.D365;

namespace DesktopApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ID365InfoService _d365InfoService;

        public MainWindow(ID365InfoService d365InfoService)
        {
            _d365InfoService = d365InfoService;
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;

            bool hasSettings;
            try
            {
                hasSettings = await _d365InfoService.HasAnyAsync().ConfigureAwait(false);
            }
            catch
            {
                hasSettings = false;
            }

            await Dispatcher.InvokeAsync(() =>
            {
                if (hasSettings)
                {
                    NavigateToView(new HelloView());
                }
                else
                {
                    NavigateToView(new D365SetupView());
                }
            });
        }

        public void NavigateToView(UserControl view)
        {
            MainContent.Content = view;
        }

        public void NavigateToLogView(string invoiceId)
        {
            var logView = new LogView();
            logView.Initialize(invoiceId);
            MainContent.Content = logView;
        }

        public void NavigateToInvoicesView()
        {
            MainContent.Content = new InvoicesView();
        }

        private void GlobalAboutButton_Click(object sender, RoutedEventArgs e)
        {
            AboutDialogService.ShowAbout();
        }
    }
}
