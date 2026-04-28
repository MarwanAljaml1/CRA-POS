using System;
using System.Linq;
using Muslim.Application.Users;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;
using Muslim.Inject;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace DesktopApp;

public partial class UserManagementView : UserControl
{
    private readonly ObservableCollection<ListUserDto> _users = new();
    private IUserService _userService { get; set; }
    private readonly UserControl _previousView;

    private UserFilter _filter = new();
    private int _currentPageIndex = 1;
    private int _pageSize = 10;
    private int? _totalPages;
    private int? _totalCount;
    private bool _suppressPageSizeChanged;

    public UserManagementView(UserControl previousView)
    {
        _userService = _userService.Inject()!;
        _previousView = previousView;
        InitializeComponent();
        UsersDataGrid.ItemsSource = _users;
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        _pageSize = GetSelectedPageSize();
        SyncPageSizeSelection();
        await LoadUsersAsync();
    }

    public async Task ReloadAsync()
    {
        await LoadUsersAsync(_currentPageIndex);
    }

    private async Task LoadUsersAsync(int pageIndex = 1)
    {
        _currentPageIndex = pageIndex < 1 ? 1 : pageIndex;

        var requestFilter = new UserFilter
        {
            Search = _filter.Search,
            Status = _filter.Status,
            IsApplyPagination = true,
            PageIndex = _currentPageIndex,
            PageSize = _pageSize
        };

        var result = await Task.Run(() => _userService.Find<ListUserDto>(requestFilter));

        if (!result.IsSuccess)
        {
            _users.Clear();
            UpdateTotals(null, null);
            UpdatePaginationControls();

            if (result.Error?.Any() == true)
            {
                DialogService.ShowError("Failed to load users", string.Join(Environment.NewLine, result.Error!));
            }
            else
            {
                DialogService.ShowError("Failed to load users", "Failed to load users.");
            }

            return;
        }

        _users.Clear();
        if (result.Response != null)
        {
            foreach (var user in result.Response)
            {
                _users.Add(user);
            }
        }

        var page = result.Page;
        UpdateTotals(page?.NumberOfPages, page?.Count);

        if (page?.PageSize is int resolvedPageSize && resolvedPageSize > 0)
        {
            _pageSize = resolvedPageSize;
            SyncPageSizeSelection();
        }

        UpdatePaginationControls();
    }

    private void UpdateTotals(int? totalPages, int? totalCount)
    {
        _totalPages = totalPages;
        _totalCount = totalCount;

        if (!_totalPages.HasValue && _totalCount.HasValue && _pageSize > 0)
        {
            var calculated = (int)System.Math.Ceiling((double)_totalCount.Value / _pageSize);
            _totalPages = calculated == 0 ? null : calculated;
        }
    }

    private void UpdatePaginationControls()
    {
        var effectiveTotalPages = _totalPages ?? ((_totalCount.HasValue && _pageSize > 0)
            ? System.Math.Max(1, (int)System.Math.Ceiling((double)_totalCount.Value / _pageSize))
            : (_users.Count > 0 ? 1 : 0));

        var totalCount = _totalCount ?? _users.Count;

        if (_users.Count == 0)
        {
            PaginationInfoText.Text = "No users found.";
        }
        else
        {
            PaginationInfoText.Text = effectiveTotalPages > 0
                ? $"Page {_currentPageIndex} of {effectiveTotalPages} · Total {totalCount}"
                : $"Page {_currentPageIndex} · Total {totalCount}";
        }

        PreviousPageButton.IsEnabled = _currentPageIndex > 1;

        var canMoveNext = false;
        if (_totalPages.HasValue)
        {
            canMoveNext = _currentPageIndex < _totalPages.Value;
        }
        else if (_users.Count > 0)
        {
            canMoveNext = _users.Count >= _pageSize;
        }

        NextPageButton.IsEnabled = canMoveNext;
        SyncPageSizeSelection();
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
            foreach (var entry in PageSizeComboBox.Items)
            {
                if (entry is ComboBoxItem comboItem &&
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
        await LoadUsersAsync();
    }

    private async void ApplyFilterButton_Click(object sender, RoutedEventArgs e)
    {
        _filter.Search = NormalizeSearch(SearchTextBox.Text);
        _filter.Status = GetSelectedUserStatus();
        _currentPageIndex = 1;
        await LoadUsersAsync();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (Application.Current.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateToView(_previousView);
        }
    }

    private void CreateUserButton_Click(object sender, RoutedEventArgs e)
    {
        if (Application.Current.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateToView(new UserFormView(this));
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not ListUserDto user)
        {
            return;
        }

        var confirmed = DialogService.ShowConfirmation("Delete user", $"Delete user '{user.Name}'?", "Delete", "Cancel");
        if (!confirmed)
        {
            return;
        }

        var deleteResult = await _userService.DeleteAsync(user.Id);
        if (!deleteResult.IsSuccess)
        {
            if (deleteResult.Error?.Any() == true)
            {
                DialogService.ShowError("Delete user", string.Join(Environment.NewLine, deleteResult.Error!));
            }
            else
            {
                DialogService.ShowError("Delete user", "Failed to delete user.");
            }
            return;
        }

        ToastService.ShowSuccess("user is deleted successfully.");


        var targetPage = _users.Count > 1 ? _currentPageIndex : System.Math.Max(1, _currentPageIndex - 1);
        await LoadUsersAsync(targetPage);
    }

    private async void ResetPasswordButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not ListUserDto user)
        {
            return;
        }


        var dialog = new ResetPasswordDialog();
        if (Application.Current.MainWindow is Window ownerWindow)
        {
            dialog.Owner = ownerWindow;
        }
        var dialogResult = dialog.ShowDialog();
        if (dialogResult != true)
        {
            return;
        }

        var resetDto = new ResetPasswordDto
        {
            UserId = user.Id,
            NewPassword = dialog.NewPassword,
            ConfirmNewPassword = dialog.ConfirmPassword
        };

        var resetResult = await _userService.ResetPasswordAsync(resetDto);
        if (!resetResult.IsSuccess)
        {
            if (resetResult.Error?.Any() == true)
            {
                DialogService.ShowError("Reset password", string.Join(Environment.NewLine, resetResult.Error!));
            }
            else
            {
                DialogService.ShowError("Reset password", "Failed to reset password.");
            }
            return;
        }

        ToastService.ShowSuccess("Password reset successfully.");
    }

    private async void PreviousPageButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentPageIndex <= 1)
        {
            return;
        }

        await LoadUsersAsync(_currentPageIndex - 1);
    }

    private async void NextPageButton_Click(object sender, RoutedEventArgs e)
    {
        if (_totalPages.HasValue && _currentPageIndex >= _totalPages.Value)
        {
            return;
        }

        await LoadUsersAsync(_currentPageIndex + 1);
    }

    private ApprovalStatus? GetSelectedUserStatus()
    {
        if (UserStatusFilterComboBox?.SelectedValue is ApprovalStatus status)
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
















