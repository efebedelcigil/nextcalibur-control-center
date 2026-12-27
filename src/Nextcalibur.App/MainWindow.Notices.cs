using System.Windows;
using System.Windows.Input;
using Nextcalibur.Core.Configuration;
using Button = System.Windows.Controls.Button;
using DockPanel = System.Windows.Controls.DockPanel;
using Dock = System.Windows.Controls.Dock;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;
using Border = System.Windows.Controls.Border;

namespace Nextcalibur.App;

/// <summary>
/// The bell in the title bar and the list under it: what was said in Windows'
/// notifications, to be read - and its button pressed - in the window.
/// </summary>
public partial class MainWindow
{
    private DateTime _noticesClosedAt = DateTime.MinValue;

    private void StartNotices()
    {
        Notices.History.Changed += () => Dispatcher.BeginInvoke(RefreshNotices);
        RefreshNotices();
    }

    private void OnNoticesClick(object sender, RoutedEventArgs e)
    {
        // The press that closed the list (a click anywhere outside it does)
        // was on the bell itself: it closes, and does not open again.
        if (DateTime.UtcNow - _noticesClosedAt < TimeSpan.FromMilliseconds(300)) return;
        NoticesPopup.IsOpen = true;
        RefreshNotices();
        NoticesPanel.Focus();
    }

    private void OnNoticesClosed(object? sender, EventArgs e) => _noticesClosedAt = DateTime.UtcNow;

    private void OnNoticesKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        NoticesPopup.IsOpen = false;
        e.Handled = true;
    }

    private void OnNoticesClear(object sender, RoutedEventArgs e) => Notices.History.Clear();

    private void RefreshNotices()
    {
        if (NoticesPopup.IsOpen)
        {
            Notices.History.MarkAllRead();
            var items = Notices.History.Items;
            NoticeRows.Children.Clear();
            foreach (var notice in items) NoticeRows.Children.Add(NoticeRow(notice));
            NoticesEmpty.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            NoticesClearButton.Visibility = items.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        }
        var unread = Notices.History.Unread;
        NoticesBadge.Visibility = unread == 0 ? Visibility.Collapsed : Visibility.Visible;
        NoticesBadgeText.Text = unread > 9 ? "9+" : unread.ToString();
    }

    private Border NoticeRow(NoticeHistory.Notice notice)
    {
        var when = notice.At.LocalDateTime;
        var time = new TextBlock
        {
            Text = when.ToString(when.Date == DateTime.Today ? "t" : "g") + (notice.Times > 1 ? $"  ×{notice.Times}" : string.Empty),
            Margin = new Thickness(10, 0, 0, 0),
        };
        time.SetResourceReference(StyleProperty, "StatusTextStyle");
        DockPanel.SetDock(time, Dock.Right);

        var title = new TextBlock { Text = notice.Title, TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.SemiBold };
        title.SetResourceReference(StyleProperty, "StatusTextStyle");
        title.SetResourceReference(TextBlock.ForegroundProperty, "Ink");

        var body = new TextBlock { Text = notice.Body, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };
        body.SetResourceReference(StyleProperty, "StatusTextStyle");

        var stack = new StackPanel();
        stack.Children.Add(new DockPanel { Children = { time, title } });
        stack.Children.Add(body);

        var buttons = new System.Windows.Controls.WrapPanel();
        void AddButton(string? text, bool second)
        {
            if (text is null) return;
            var button = new Button
            {
                Content = text, FontSize = 11, Padding = new Thickness(10, 4, 10, 4), Margin = new Thickness(0, 7, 8, 0),
            };
            button.Click += (_, _) =>
            {
                NoticesPopup.IsOpen = false;   // what it opens is not under the list
                Notices.History.Use(notice, second);
            };
            buttons.Children.Add(button);
        }
        AddButton(notice.ActionText, second: false);
        AddButton(notice.SecondText, second: true);
        if (buttons.Children.Count > 0) stack.Children.Add(buttons);

        var row = new Border { Child = stack, Padding = new Thickness(14, 9, 14, 10), BorderThickness = new Thickness(0, 1, 0, 0) };
        row.SetResourceReference(Border.BorderBrushProperty, "Line");
        return row;
    }
}
