using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopApp;

public partial class CustomDialogWindow : Window
{
    private readonly SolidColorBrush _primaryBrush = new((Color)ColorConverter.ConvertFromString("#6366F1"));
    private readonly SolidColorBrush _secondaryBrush = new((Color)ColorConverter.ConvertFromString("#374151"));

    public CustomDialogWindow(DialogOptions options)
    {
        InitializeComponent();
        Configure(options);
    }

    public DialogOutcome Outcome { get; private set; } = DialogOutcome.None;

    private void Configure(DialogOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        TitleTextBlock.Text = options.Title ?? string.Empty;
        MessageTextBlock.Text = options.Message ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(options.Caption))
        {
            CaptionTextBlock.Text = options.Caption!;
            CaptionTextBlock.Visibility = Visibility.Visible;
        }
        else
        {
            CaptionTextBlock.Visibility = Visibility.Collapsed;
        }

        ConfigureIcon(options.Icon);
        BuildButtons(options.Actions);
    }

    private void ConfigureIcon(DialogIcon icon)
    {
        if (icon == DialogIcon.None)
        {
            IconBadge.Visibility = Visibility.Collapsed;
            return;
        }

        IconBadge.Visibility = Visibility.Visible;
        IconGlyph.Text = DialogIconGlyphs.GetGlyph(icon);
        IconBadge.Background = new SolidColorBrush(DialogIconGlyphs.GetBackground(icon));
    }

    private void BuildButtons(IReadOnlyList<DialogAction> actions)
    {
        var resolvedActions = (actions != null && actions.Count > 0)
            ? actions
            : new[] { DialogAction.Primary("OK", DialogOutcome.Primary) };

        ButtonsPanel.Children.Clear();
        var first = true;

        foreach (var action in resolvedActions)
        {
            var button = CreateButton(action, first);
            ButtonsPanel.Children.Add(button);
            if (first)
            {
                first = false;
            }
        }
    }

    private Button CreateButton(DialogAction action, bool isFirst)
        {
            var button = new Button
            {
                Content = action.Label,
                MinWidth = action.MinWidth ?? 96,
                Style = (Style)FindResource("DialogButtonStyle"),
                Background = action.IsPrimary ? _primaryBrush : (action.CustomBackground ?? _secondaryBrush),
                Foreground = action.CustomForeground ?? Brushes.White,
                Margin = new Thickness(isFirst ? 0 : 12, 0, 0, 0),
                IsDefault = action.IsDefault,
                IsCancel = action.IsCancel
            };

        button.Click += (_, _) =>
        {
            Outcome = action.Outcome;
            DialogResult = true;
            Close();
        };

        return button;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key == Key.Escape)
        {
            Outcome = DialogOutcome.Cancelled;
            DialogResult = false;
            Close();
        }
    }
}

internal static class DialogIconGlyphs
{
    public static string GetGlyph(DialogIcon icon) => icon switch
    {
        DialogIcon.Success => "✔",
        DialogIcon.Warning => "!",
        DialogIcon.Error => "✖",
        DialogIcon.Question => "?",
        DialogIcon.Info => "ℹ",
        _ => string.Empty
    };

    public static Color GetBackground(DialogIcon icon) => icon switch
    {
        DialogIcon.Success => (Color)ColorConverter.ConvertFromString("#10B981"),
        DialogIcon.Warning => (Color)ColorConverter.ConvertFromString("#F59E0B"),
        DialogIcon.Error => (Color)ColorConverter.ConvertFromString("#EF4444"),
        DialogIcon.Question => (Color)ColorConverter.ConvertFromString("#4F8EF7"),
        DialogIcon.Info => (Color)ColorConverter.ConvertFromString("#4F8EF7"),
        _ => (Color)ColorConverter.ConvertFromString("#4F8EF7")
    };
}

public enum DialogOutcome
{
    None = 0,
    Primary = 1,
    Secondary = 2,
    Alternate = 3,
    Cancelled = 4
}

public enum DialogIcon
{
    None = 0,
    Info = 1,
    Success = 2,
    Warning = 3,
    Error = 4,
    Question = 5
}

public sealed record DialogAction(
    string Label,
    DialogOutcome Outcome,
    bool IsPrimary = false,
    bool IsDefault = false,
    bool IsCancel = false,
    Brush? CustomBackground = null,
    Brush? CustomForeground = null,
    double? MinWidth = null)
{
    public static DialogAction Primary(string label, DialogOutcome outcome = DialogOutcome.Primary, bool isDefault = true) =>
        new(label, outcome, IsPrimary: true, IsDefault: isDefault);

    public static DialogAction Secondary(string label, DialogOutcome outcome = DialogOutcome.Secondary, bool isCancel = false) =>
        new(label, outcome, IsPrimary: false, IsDefault: false, IsCancel: isCancel);
}

public sealed class DialogOptions
{
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? Caption { get; init; }
    public DialogIcon Icon { get; init; } = DialogIcon.None;
    public IReadOnlyList<DialogAction> Actions { get; init; } = Array.Empty<DialogAction>();

    public static DialogOptions Information(string title, string message, string okText = "OK") => new()
    {
        Title = title,
        Message = message,
        Icon = DialogIcon.Info,
        Actions = new[] { DialogAction.Primary(okText) }
    };

    public static DialogOptions Success(string title, string message, string okText = "Great") => new()
    {
        Title = title,
        Message = message,
        Icon = DialogIcon.Success,
        Actions = new[] { DialogAction.Primary(okText) }
    };

    public static DialogOptions Warning(string title, string message, string okText = "Got it") => new()
    {
        Title = title,
        Message = message,
        Icon = DialogIcon.Warning,
        Actions = new[] { DialogAction.Primary(okText) }
    };

    public static DialogOptions Error(string title, string message, string okText = "Close") => new()
    {
        Title = title,
        Message = message,
        Icon = DialogIcon.Error,
        Actions = new[] { DialogAction.Primary(okText) }
    };

    public static DialogOptions Confirmation(string title, string message, string confirmText = "Yes", string cancelText = "No") => new()
    {
        Title = title,
        Message = message,
        Icon = DialogIcon.Question,
        Actions = new[]
        {
            DialogAction.Primary(confirmText, DialogOutcome.Primary),
            DialogAction.Secondary(cancelText, DialogOutcome.Cancelled, isCancel: true)
        }
    };
}
