using Nextcalibur.Core.Configuration;

namespace Nextcalibur.App;

/// <summary>
/// The list behind the bell. Every toast and tray balloon is written here as
/// it is said - one held back during a game too, at the time it happened -
/// so it can be read in the window after Windows has taken it away.
/// </summary>
internal static class Notices
{
    private static (string Title, DateTime At)? _failedToast;

    public static NoticeHistory History { get; } = new();

    /// <summary>A toast that is in the list but could not be shown: the balloon said in its place is not a second notice.</summary>
    public static void ToastFailed(string title) => _failedToast = (title, DateTime.UtcNow);

    /// <summary>From the tray's balloon.</summary>
    public static void Said(string title, string body)
    {
        var standsInForToast = _failedToast is { } failed && failed.Title == title && DateTime.UtcNow - failed.At < TimeSpan.FromSeconds(5);
        _failedToast = null;
        if (!standsInForToast) History.Add(title, body);
    }
}
