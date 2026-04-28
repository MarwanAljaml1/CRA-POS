using Muslim.Application.Users;
using System.Windows;

namespace DesktopApp
{
    public partial class BaseWindow : Window
    {
        public BaseWindow()
        {
            InitializeComponent();
        }

        public new void Show()
        {
            base.Show();
        }

        public new void Close()
        {
            base.Close();
        }

        public new WindowState WindowState
        {
            get => base.WindowState;
            set => base.WindowState = value;
        }

        protected void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        protected void MaximizeRestoreButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
            }
            else
            {
                this.WindowState = WindowState.Maximized;
            }
        }

        protected void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUserHelper.Clear();
            this.Close();
        }
    }
}