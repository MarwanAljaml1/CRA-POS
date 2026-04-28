using Muslim.Application.InvoiceLogs;
using Muslim.Application.Invoices;
using Muslim.Application.Users;
using Muslim.Domain.Invoices;
using Muslim.Domain.Invoices.Dtos;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;

namespace DesktopApp
{
    public partial class InvoicesView : BaseUserControl
    {
        private readonly ObservableCollection<ListInvoiceDto> _invoices = [];
        private IInvoiceService _service { get => (default(IInvoiceService).Inject()!); }
        private IInvoiceLogService _logService { get => (default(IInvoiceLogService).Inject()!); }
        private ICustomCurrentUser _currentUser { get => (default(ICustomCurrentUser).Inject()!); }
        private IUserService _userService { get => (default(IUserService).Inject()!); }

        private InvoiceFilter Filter = new();
        private int _currentPageIndex = 1;
        private int _pageSize = 10;
        private int? _totalPages;
        private int? _totalCount;
        private bool _suppressPageSizeChanged;

        public InvoicesView()
        {
            InitializeComponent();
            InvoicesDataGrid.ItemsSource = _invoices;
            InitializeAccountMenu();
            Loaded += OnLoaded;
        }

        private void InitializeAccountMenu()
        {
            if (AccountNameText == null || UserManagementMenuItem == null) return;


            var displayName = _currentUser?.UserName;
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = _currentUser?.Email;
            }

            AccountNameText.Text = string.IsNullOrWhiteSpace(displayName) ? "Account" : displayName;

            var isAdmin = string.Equals(_currentUser?.UserType, UserType.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
            UserManagementMenuItem.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }
        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;
            _pageSize = GetSelectedPageSize();
            await LoadInvoicesAsync();
        }

        private async void ApplyFilterButton_Click(object sender, RoutedEventArgs e)
        {
            Filter = new InvoiceFilter
            {
                Search = NormalizeSearch(FilterTextBox.Text),
                Status = GetSelectedInvoiceStatus()
            };

            _currentPageIndex = 1;
            await LoadInvoicesAsync();
        }

        private async void ResendButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedInvoice = (ListInvoiceDto)InvoicesDataGrid.SelectedItem;

            if (selectedInvoice == null)
            {
                DialogService.ShowWarning("No invoice selected", "Please select an invoice to resend.");
                return;
            }

            var response = await _service.SendInvoive(selectedInvoice.Id);

            if (!response.IsSuccess && response.Error?.Any() == true)
            {

                ToastService.ShowError(string.Join(Environment.NewLine, response.Error!));
                await LoadInvoicesAsync(_currentPageIndex);

                return;
            }

            await LoadInvoicesAsync(_currentPageIndex);
            ToastService.ShowSuccess("Invoice sent successfully.");
        }


        private void LogButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedInvoice = (ListInvoiceDto)InvoicesDataGrid.SelectedItem;
            if (selectedInvoice != null)
            {
                if (_logService.Any(x => x.Invoice.BusinessInvoiceId == selectedInvoice.Id) == 0)
                {
                    ToastService.ShowInfo("No log available \nThere is no log for this invoice yet.");
                    return;
                }

                if (Application.Current.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.NavigateToLogView(selectedInvoice.Id);
                }
            }
            else
            {
                DialogService.ShowWarning("No invoice selected", "Please select an invoice to view its log.");
            }
        }

        private async Task LoadInvoicesAsync(int pageIndex = 1)
        {
            _currentPageIndex = pageIndex < 1 ? 1 : pageIndex;

            var requestFilter = new InvoiceFilter
            {
                Search = Filter.Search,
                Status = Filter.Status,
                PageIndex = _currentPageIndex,
                PageSize = _pageSize
            };

            var result = await Task.Run(() => _service.Find<ListInvoiceDto>(requestFilter));

            if (!result.IsSuccess)
            {
                _invoices.Clear();
                UpdateTotals(null, null);
                UpdatePaginationControls();

                if (result.Error?.Any() == true)
                {
                    ToastService.ShowError(string.Join(Environment.NewLine, result.Error!));
                }
                else
                {
                    ToastService.ShowError("Load failed \nFailed to retrieve invoices.");
                }

                return;
            }

            _invoices.Clear();
            if (result.Response != null)
            {
                foreach (var invoice in result.Response)
                {
                    _invoices.Add(invoice);
                }
            }

            var page = result.Page;
            UpdateTotals(page?.NumberOfPages, page?.Count);

            if (_totalPages.HasValue && _totalPages.Value > 0 && _currentPageIndex > _totalPages.Value)
            {
                await LoadInvoicesAsync(_totalPages.Value);
                return;
            }

            if (page?.PageSize is int resolvedPageSize && resolvedPageSize > 0)
            {
                _pageSize = resolvedPageSize;
                SyncPageSizeSelection();
            }

            if (_invoices.Count > 0)
            {
                InvoicesDataGrid.SelectedIndex = 0;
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
            var effectiveTotalPages = _totalPages ?? ((_totalCount.HasValue && _pageSize > 0)
                ? Math.Max(1, (int)Math.Ceiling((double)_totalCount.Value / _pageSize))
                : (_invoices.Count > 0 ? 1 : 0));

            var totalCount = _totalCount ?? _invoices.Count;

            if (_invoices.Count == 0)
            {
                PaginationInfoText.Text = "No invoices found.";
            }
            else
            {
                PaginationInfoText.Text = effectiveTotalPages > 0
                    ? $"Page {_currentPageIndex} of {effectiveTotalPages} Total {totalCount}"
                    : $"Page {_currentPageIndex} Total {totalCount}";
            }

            PreviousPageButton.IsEnabled = _currentPageIndex > 1;

            var canMoveNext = false;
            if (_totalPages.HasValue)
            {
                canMoveNext = _currentPageIndex < _totalPages.Value;
            }
            else if (_invoices.Count > 0)
            {
                canMoveNext = _invoices.Count >= _pageSize;
            }

            NextPageButton.IsEnabled = canMoveNext;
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
            _currentPageIndex = 1;
            await LoadInvoicesAsync();
        }

        private async void PreviousPageButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPageIndex <= 1)
            {
                return;
            }

            await LoadInvoicesAsync(_currentPageIndex - 1);
        }

        private async void NextPageButton_Click(object sender, RoutedEventArgs e)
        {
            if (_totalPages.HasValue && _currentPageIndex >= _totalPages.Value)
            {
                return;
            }

            await LoadInvoicesAsync(_currentPageIndex + 1);
        }

        private void AccountButton_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuPopup.IsOpen = !AccountMenuPopup.IsOpen;
        }

        private void AccountMenuPopup_MouseLeave(object sender, MouseEventArgs e)
        {
            AccountMenuPopup.IsOpen = false;
        }

        private void UserManagementMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuPopup.IsOpen = false;
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToView(new UserManagementView(this));
            }
        }

        private async void ChangePasswordMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuPopup.IsOpen = false;

            var dialog = new ChangePasswordDialog
            {
                Owner = Application.Current.MainWindow
            };


            var dialogResult = dialog.ShowDialog();
            if (dialogResult != true) return;


            var result = await _userService.ChangePasswordAsync(new ChangePasswordDto
            {
                CurrentPassword = dialog.CurrentPassword,
                NewPassword = dialog.NewPassword,
                ConfirmPassword = dialog.ConfirmPassword
            });

            if (!result.IsSuccess && result.Error?.Any() == true)
            {
                DialogService.ShowError("Change password failed", string.Join(Environment.NewLine, result.Error!));
                return;
            }

            ToastService.ShowSuccess("Password changed successfully.");
        }

        private void LogoutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AccountMenuPopup.IsOpen = false;
            var confirmed = DialogService.ShowConfirmation("Logout", "Are you sure you want to logout?", "Logout", "Cancel");
            if (!confirmed) return;

            CurrentUserHelper.Clear();
            GoToLogin();
        }

        private async void RefreshResendButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RefreshResendButton.IsEnabled = false;
                RefreshResendButton.Content = "Syncing...";

                var result = await _service.CreateInvoice();

                if (!result.IsSuccess)
                {
                    if (result.Error?.Any() == true)
                    {
                        DialogService.ShowError("D365 sync failed", string.Join(Environment.NewLine, result.Error!));
                    }
                    else
                    {
                        DialogService.ShowError("D365 sync failed", "Failed to sync with D365.");
                    }
                    return;
                }

                // Refresh the invoice list to show updated data
                await LoadInvoicesAsync(_currentPageIndex);

                // Show success message
                var syncCount = result.Response?.Count ?? 0;
                if (syncCount > 0)
                {
                    ToastService.ShowSuccess($"Successfully synced {syncCount} invoice(s) from D365.");
                }
                else
                {
                    ToastService.ShowSuccess("Sync completed. No new invoices found.");
                }
            }
            catch (Exception ex)
            {
                DialogService.ShowError("D365 sync failed", $"An error occurred during D365 sync");
            }
            finally
            {
                // Re-enable the button
                RefreshResendButton.IsEnabled = true;
                RefreshResendButton.Content = "Refresh/Resend";
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RefreshButton.IsEnabled = false;
                RefreshButton.Content = "Syncing...";

                var result = await _service.RefreshInvoice();

                if (!result.IsSuccess)
                {
                    if (result.Error?.Any() == true)
                    {
                        DialogService.ShowError("D365 sync failed", string.Join(Environment.NewLine, result.Error!));
                    }
                    else
                    {
                        DialogService.ShowError("D365 sync failed", "Failed to sync with D365.");
                    }
                    return;
                }

                // Refresh the invoice list to show updated data
                await LoadInvoicesAsync(_currentPageIndex);

                // Show success message
                var syncCount = result.Response?.Count ?? 0;
                if (syncCount > 0)
                {
                    ToastService.ShowSuccess($"Successfully get {syncCount} invoice(s) from D365.");
                }
                else
                {
                    ToastService.ShowSuccess("Sync completed. No new invoices found.");
                }
            }
            catch (Exception ex)
            {
                DialogService.ShowError("D365 sync failed", $"An error occurred during D365 sync");
            }
            finally
            {
                // Re-enable the button
                RefreshButton.IsEnabled = true;
                RefreshButton.Content = "Refresh";
            }
        }

        private Status? GetSelectedInvoiceStatus()
        {
            if (InvoiceStatusFilterComboBox?.SelectedValue is Status status)
            {
                return status;
            }

            return null;
        }

        private static string? NormalizeSearch(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}













