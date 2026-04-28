using Muslim.Application.InvoiceLogs;
using Muslim.Domain.InvoiceLogs;
using Muslim.HandelResult;
using System.Windows.Media;

namespace DesktopApp
{
    public partial class LogView : UserControl
    {
        private readonly ObservableCollection<InvoiceLog> _logs = new();
        private IInvoiceLogService _service { get; set; }
        private InvoiceLogFilter Filter = new();
        private string? _invoiceId;
        private int _currentPageIndex = 1;
        private int _pageSize = 10;
        private int? _totalPages;
        private int? _totalCount;
        private bool _suppressPageSizeChanged;

        public LogView()
        {
            _service = _service.Inject()!;
            InitializeComponent();
            LogsDataGrid.ItemsSource = _logs;
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;
            _pageSize = GetSelectedPageSize();
            if (!string.IsNullOrWhiteSpace(_invoiceId))
            {
                await LoadLogsAsync();
            }
            else
            {
                UpdateDetailPanel(null);
                UpdateTotals(null, null);
                UpdatePaginationControls();
            }
        }

        public void Initialize(string invoiceId)
        {
            _invoiceId = invoiceId;
            InvoiceIdText.Text = invoiceId;
            if (IsLoaded)
            {
                _ = LoadLogsAsync();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToInvoicesView();
            }
        }

        private async Task LoadLogsAsync(int pageIndex = 1)
        {
            if (string.IsNullOrWhiteSpace(_invoiceId))
            {
                _logs.Clear();
                UpdateDetailPanel(null);
                UpdateTotals(null, null);
                UpdatePaginationControls();
                return;
            }

            _currentPageIndex = pageIndex < 1 ? 1 : pageIndex;
            Filter.InvoiceId = _invoiceId;
            Filter.IsApplyPagination = true;
            Filter.PageIndex = _currentPageIndex;
            Filter.PageSize = _pageSize;

            var result = await _service.FindAsync(Filter);
            var count = await _service.CountAsync(x => x.Invoice.BusinessInvoiceId == _invoiceId);

            result.Page = ResultPage.Create(count, _pageSize);



            if (!result.IsSuccess)
            {
                _logs.Clear();
                UpdateDetailPanel(null);
                UpdateTotals(null, null);
                UpdatePaginationControls();

                if (result.Error?.Any() == true)
                {
                    DialogService.ShowError("Failed to fetch log details", string.Join(Environment.NewLine, result.Error!));
                }
                else
                {
                    DialogService.ShowError("Failed to fetch log details", "Failed to fetch log details.");
                }

                return;
            }

            _logs.Clear();
            if (result.Response != null)
            {
                foreach (var log in result.Response)
                {
                    _logs.Add(log);
                }
            }

            var page = result.Page;
            UpdateTotals(page?.NumberOfPages, page?.Count);

            if (_totalPages.HasValue && _totalPages.Value > 0 && _currentPageIndex > _totalPages.Value)
            {
                await LoadLogsAsync(_totalPages.Value);
                return;
            }

            if (page?.PageSize is int resolvedPageSize && resolvedPageSize > 0)
            {
                _pageSize = resolvedPageSize;
                SyncPageSizeSelection();
            }

            if (_logs.Count > 0)
            {
                LogsDataGrid.SelectedIndex = 0;
            }
            else
            {
                UpdateDetailPanel(null);
            }

            UpdatePaginationControls();
        }

        private void UpdateTotals(int? totalPages, int? totalCount)
        {
            _totalPages = totalPages;
            _totalCount = totalCount;

            if (!_totalPages.HasValue && _totalCount.HasValue && _pageSize > 0)
            {
                var calculated = (int)Math.Ceiling((double)_totalCount.Value / _pageSize);
                _totalPages = calculated == 0 ? null : calculated;
            }
        }

        private void UpdatePaginationControls()
        {
            var totalPages = _totalPages ?? ((_totalCount.HasValue && _pageSize > 0)
                ? Math.Max(1, (int)Math.Ceiling((double)_totalCount.Value / _pageSize))
                : (_logs.Count > 0 ? 1 : 0));

            var totalCount = _totalCount ?? _logs.Count;

            if (_logs.Count == 0)
            {
                PaginationInfoText.Text = "No log entries found.";
            }
            else
            {
                PaginationInfoText.Text = totalPages > 0
                    ? $"Page {_currentPageIndex} of {totalPages} • Total {totalCount}"
                    : $"Page {_currentPageIndex} • Total {totalCount}";
            }

            PreviousPageButton.IsEnabled = _currentPageIndex > 1;

            var canMoveNext = false;
            if (_totalPages.HasValue)
            {
                canMoveNext = _currentPageIndex < _totalPages.Value;
            }
            else if (_logs.Count > 0)
            {
                canMoveNext = _logs.Count >= _pageSize;
            }

            NextPageButton.IsEnabled = canMoveNext;
        }

        private void UpdateDetailPanel(InvoiceLog? log)
        {
            try
            {
                LogIdText.Text = log != null ? log.Id.ToString() : string.Empty;
                InvoiceIdText.Text = _invoiceId;

                MessageText.Text = log?.Message ?? string.Empty;

                if (log == null)
                {
                    StatusText.Text = string.Empty;
                    StatusText.Foreground = new SolidColorBrush(Color.FromRgb(170, 178, 189));
                    return;
                }

                if (log.IsSuccess)
                {
                    StatusText.Text = "Success";
                    StatusText.Foreground = new SolidColorBrush(Color.FromRgb(16, 185, 129));
                }
                else
                {
                    StatusText.Text = "Failed";
                    StatusText.Foreground = new SolidColorBrush(Color.FromRgb(239, 68, 68));
                }
            }
            catch (Exception ex)
            {
                DialogService.ShowError("Error", "Error displaying log details");
            }
        }

        private void LogsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDetailPanel(LogsDataGrid.SelectedItem as InvoiceLog);
        }

        private int GetSelectedPageSize()
        {
            if (PageSizeComboBox.SelectedItem is ComboBoxItem item &&
                int.TryParse(item.Content?.ToString(), out var size) &&
                size > 0)
            {
                return size;
            }

            return _pageSize > 0 ? _pageSize : 10;
        }

        private void SyncPageSizeSelection()
        {
            _suppressPageSizeChanged = true;
            try
            {
                foreach (var item in PageSizeComboBox.Items)
                {
                    if (item is ComboBoxItem comboItem &&
                        int.TryParse(comboItem.Content?.ToString(), out var size) &&
                        size == _pageSize)
                    {
                        PageSizeComboBox.SelectedItem = comboItem;
                        return;
                    }
                }
            }
            finally
            {
                _suppressPageSizeChanged = false;
            }
        }

        private async void PageSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || _suppressPageSizeChanged)
            {
                return;
            }

            var selectedSize = GetSelectedPageSize();
            if (selectedSize == _pageSize)
            {
                return;
            }

            _pageSize = selectedSize;
            await LoadLogsAsync();
        }

        private async void PreviousPageButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPageIndex <= 1)
            {
                return;
            }

            await LoadLogsAsync(_currentPageIndex - 1);
        }

        private async void NextPageButton_Click(object sender, RoutedEventArgs e)
        {
            if (_totalPages.HasValue && _currentPageIndex >= _totalPages.Value)
            {
                return;
            }

            await LoadLogsAsync(_currentPageIndex + 1);
        }

        public async Task LoadLogDetails(string invoiceId)
        {
            Initialize(invoiceId);
            if (IsLoaded)
            {
                await LoadLogsAsync();
            }
        }
    }
}






