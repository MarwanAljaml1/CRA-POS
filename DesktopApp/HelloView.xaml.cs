using System.Windows;
using System.Windows.Controls;

namespace DesktopApp
{
    public partial class HelloView : UserControl
    {
        public HelloView()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).NavigateToView(new LoginView());
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).NavigateToView(new RegisterView());
        }
    }
}