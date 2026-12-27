namespace Nextcalibur.Core.Configuration;

/// <summary>
/// What the application has said in Windows' notifications since it started,
/// newest first, for the list in the window. A notification goes away after a
/// few seconds, and one held back during a game may never be noticed at all;
/// here it stays until it is cleared. In memory only: nothing is written.
/// </summary>
public sealed class NoticeHistory
{
    public const int Most = 50;

    private readonly object _lock = new();
    private readonly List<Notice> _items = [];

    /// <summary>One notice. The same words said again move it to the top and are counted.</summary>
    public sealed class Notice
    {
        public required string Title { get; init; }
        public required string Body { get; init; }
        public DateTimeOffset At { get; internal set; }
        public int Times { get; internal set; } = 1;
        public bool Read { get; internal set; }

        /// <summary>The notification's button; null when it had none, or once it has been used.</summary>
        public string? ActionText { get; internal set; }
        internal Action? Action { get; set; }

        /// <summary>A second button beside the first; using either uses both.</summary>
        public string? SecondText { get; internal set; }
        internal Action? Second { get; set; }
    }

    /// <summary>Raised on whichever thread changed the list.</summary>
    public event Action? Changed;

    public int Unread { get { lock (_lock) return _items.Count(n => !n.Read); } }

    public IReadOnlyList<Notice> Items { get { lock (_lock) return [.. _items]; } }

    public Notice Add(string title, string body, string? actionText = null, Action? action = null, DateTimeOffset? at = null,
        string? secondText = null, Action? second = null)
    {
        Notice notice;
        lock (_lock)
        {
            var again = _items.Find(n => n.Title == title && n.Body == body);
            if (again is not null) _items.Remove(again);
            notice = new Notice
            {
                Title = title,
                Body = body,
                At = at ?? DateTimeOffset.Now,
                Times = (again?.Times ?? 0) + 1,
                ActionText = action is null ? null : actionText,
                Action = action,
                SecondText = second is null ? null : secondText,
                Second = second,
            };
            _items.Insert(0, notice);
            if (_items.Count > Most) _items.RemoveRange(Most, _items.Count - Most);
        }
        Changed?.Invoke();
        return notice;
    }

    /// <summary>
    /// Runs the notice's button, once: pressed in the notification or in the
    /// window, it is gone from both. False when it had been used already.
    /// </summary>
    public bool Use(Notice notice, bool second = false)
    {
        Action? action;
        lock (_lock)
        {
            action = second ? notice.Second : notice.Action;
            notice.Action = notice.Second = null;
            notice.ActionText = notice.SecondText = null;
            notice.Read = true;
        }
        if (action is null) return false;
        Changed?.Invoke();
        action();
        return true;
    }

    public void MarkAllRead()
    {
        lock (_lock)
        {
            if (_items.TrueForAll(n => n.Read)) return;
            foreach (var n in _items) n.Read = true;
        }
        Changed?.Invoke();
    }

    public void Clear()
    {
        lock (_lock) _items.Clear();
        Changed?.Invoke();
    }
}
