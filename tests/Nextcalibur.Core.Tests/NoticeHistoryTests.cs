using Nextcalibur.Core.Configuration;
using Xunit;

namespace Nextcalibur.Core.Tests;

public class NoticeHistoryTests
{
    [Fact]
    public void The_newest_is_first_and_unread_until_looked_at()
    {
        var history = new NoticeHistory();
        history.Add("a", "1");
        history.Add("b", "2");
        Assert.Equal(["b", "a"], history.Items.Select(n => n.Title));
        Assert.Equal(2, history.Unread);

        history.MarkAllRead();
        Assert.Equal(0, history.Unread);
        Assert.Equal(2, history.Items.Count);
    }

    [Fact]
    public void The_same_words_again_are_one_line_counted_and_unread_again()
    {
        var history = new NoticeHistory();
        history.Add("heat", "90");
        history.Add("other", "x");
        history.MarkAllRead();
        history.Add("heat", "90");

        Assert.Equal(["heat", "other"], history.Items.Select(n => n.Title));
        Assert.Equal(2, history.Items[0].Times);
        Assert.Equal(1, history.Unread);
    }

    [Fact]
    public void Two_programs_under_one_title_are_two_lines()
    {
        var history = new NoticeHistory();
        history.Add("busy", "one.exe");
        history.Add("busy", "two.exe");
        Assert.Equal(2, history.Items.Count);
    }

    [Fact]
    public void A_button_works_once()
    {
        var history = new NoticeHistory();
        var pressed = 0;
        var notice = history.Add("t", "b", "Do it", () => pressed++);
        Assert.Equal("Do it", notice.ActionText);

        Assert.True(history.Use(notice));
        Assert.False(history.Use(notice));
        Assert.Equal(1, pressed);
        Assert.Null(notice.ActionText);
    }

    [Fact]
    public void Of_two_buttons_one_press_uses_both()
    {
        var history = new NoticeHistory();
        var pressed = "";
        var notice = history.Add("t", "b", "One", () => pressed += "1", secondText: "Two", second: () => pressed += "2");
        Assert.Equal("Two", notice.SecondText);

        Assert.True(history.Use(notice, second: true));
        Assert.False(history.Use(notice));
        Assert.Equal("2", pressed);
        Assert.Null(notice.ActionText);
        Assert.Null(notice.SecondText);
    }

    [Fact]
    public void The_list_is_bounded_and_clears()
    {
        var history = new NoticeHistory();
        for (var i = 0; i < NoticeHistory.Most + 10; i++) history.Add("t", i.ToString());
        Assert.Equal(NoticeHistory.Most, history.Items.Count);
        Assert.Equal((NoticeHistory.Most + 9).ToString(), history.Items[0].Body);

        var told = 0;
        history.Changed += () => told++;
        history.Clear();
        Assert.Empty(history.Items);
        Assert.Equal(1, told);
    }
}
