namespace DesktopApp;

public static class ToastService
{
    private static readonly List<ToastNotificationWindow> ActiveToasts = new();
    private static readonly object SyncRoot = new();

    public static void ShowSuccess(string message) => Show(message, "#10B981");

    public static void ShowError(string message) => Show(message, "#EF4444");

    public static void ShowInfo(string message) => Show(message, "#3B82F6");
    private static void Show(string message, string backgroundHex)
    {
        if (Application.Current == null)
        {
            return;
        }

        Application.Current.Dispatcher.Invoke(() =>
        {
            var toast = new ToastNotificationWindow(message, backgroundHex);
            toast.Loaded += (_, _) => RepositionToasts();
            toast.Closed += (_, _) =>
            {
                lock (SyncRoot)
                {
                    ActiveToasts.Remove(toast);
                }
                RepositionToasts();
            };

            lock (SyncRoot)
            {
                ActiveToasts.Add(toast);
            }

            RepositionToasts();
            toast.Show();
        });
    }

    private static void RepositionToasts()
    {
        if (Application.Current == null)
        {
            return;
        }

        Application.Current.Dispatcher.BeginInvoke(new Action(() =>
        {
            lock (SyncRoot)
            {
                var origin = GetOrigin();
                double offset = 0;
                for (var index = ActiveToasts.Count - 1; index >= 0; index--)
                {
                    var toast = ActiveToasts[index];
                    if (!toast.IsVisible)
                    {
                        continue;
                    }

                    var height = toast.GetCurrentHeight();
                    if (height <= 0)
                    {
                        height = 80;
                    }

                    var top = origin.Y - height - offset;
                    toast.UpdatePosition(origin.X, top);
                    offset += height + 12;
                }
            }
        }));
    }

    private static Point GetOrigin()
    {
        var mainWindow = Application.Current?.MainWindow;
        double right = SystemParameters.WorkArea.Right - 20;
        double bottom = SystemParameters.WorkArea.Bottom - 20;

        if (mainWindow != null && mainWindow.IsVisible)
        {
            right = mainWindow.Left + mainWindow.ActualWidth - 20;
            bottom = mainWindow.Top + mainWindow.ActualHeight - 100;
        }

        return new Point(right, bottom);
    }
}
