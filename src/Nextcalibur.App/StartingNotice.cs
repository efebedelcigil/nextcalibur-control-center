using System.Drawing;
using Rgb = System.Drawing.Color;
using Forms = System.Windows.Forms;
using Rectangle = System.Drawing.Rectangle;

namespace Nextcalibur.App;

/// <summary>
/// "Nextcalibur is starting", while there is no window yet.
///
/// The window is drawn only after the machine has been looked at. That is a
/// few seconds, but on a machine whose disk is busy it was two minutes, after
/// an update that had closed the old window (28 December 2026): nothing on
/// screen, and the icon pressed again and again. It has a thread of its own,
/// because the one that will draw the window is the one that is busy.
///
/// Never takes the focus, and never comes when the start is into the tray or
/// something has the whole screen.
/// </summary>
internal static class StartingNotice
{
    /// <summary>An ordinary start that is ready by then shows nothing.</summary>
    private static readonly TimeSpan OrdinaryStart = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan AtMost = TimeSpan.FromMinutes(5);
    private static readonly ManualResetEventSlim Ready = new(false);

    /// <param name="atOnce">After an update: the person has just seen the window go.</param>
    public static void Begin(bool atOnce, bool dark)
    {
        var text = Strings.Get("S.Starting.Text");
        var since = DateTime.Now - System.Diagnostics.Process.GetCurrentProcess().StartTime;
        var wait = atOnce || since > OrdinaryStart ? TimeSpan.Zero : OrdinaryStart - since;
        var thread = new Thread(() =>
        {
            try
            {
                if (Ready.Wait(wait) || NoticeGate.ShouldWait) return;
                using var form = Build(text, dark);
                var until = DateTime.UtcNow + AtMost;
                using var timer = new Forms.Timer { Interval = 100 };
                timer.Tick += (_, _) => { if (Ready.IsSet || DateTime.UtcNow > until) form.Close(); };
                timer.Start();
                Forms.Application.Run(form);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                // A courtesy: a start without it is still a start.
                Nextcalibur.Core.Configuration.Log.Warn("start", "The starting notice could not be shown: " + ex.Message);
            }
        }) { IsBackground = true, Name = "Starting notice" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }

    /// <summary>The window is there, or is not coming, or something else needs the screen.</summary>
    public static void Done() => Ready.Set();

    internal static Forms.Form Build(string text, bool dark)
    {
        var form = new QuietForm
        {
            FormBorderStyle = Forms.FormBorderStyle.None, ShowInTaskbar = false, StartPosition = Forms.FormStartPosition.CenterScreen,
            BackColor = dark ? Rgb.FromArgb(0x14, 0x16, 0x1C) : Rgb.White, Text = "Nextcalibur", AutoScaleMode = Forms.AutoScaleMode.None,
        };
        var scale = form.DeviceDpi / 96f;
        int Px(int v) => (int)Math.Round(v * scale);
        form.ClientSize = new System.Drawing.Size(Px(300), Px(76));
        form.Paint += (_, e) =>
        {
            using var pen = new System.Drawing.Pen(dark ? Rgb.FromArgb(0x22, 0x25, 0x30) : Rgb.FromArgb(0xD2, 0xD6, 0xE2));
            e.Graphics.DrawRectangle(pen, 0, 0, form.ClientSize.Width - 1, form.ClientSize.Height - 1);
        };
        if (Environment.ProcessPath is { } exe && Icon.ExtractAssociatedIcon(exe) is { } icon)
        {
            var picture = icon.ToBitmap();
            icon.Dispose();
            form.Controls.Add(new Forms.PictureBox
            {
                Image = picture, SizeMode = Forms.PictureBoxSizeMode.Zoom, Bounds = new Rectangle(Px(20), Px(22), Px(32), Px(32)),
            });
        }
        form.Controls.Add(new Forms.Label
        {
            Text = text, AutoSize = false, Bounds = new Rectangle(Px(66), Px(2), Px(224), Px(72)), TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 14f * scale, System.Drawing.FontStyle.Regular, GraphicsUnit.Pixel),
            ForeColor = dark ? Rgb.FromArgb(0xF2, 0xF4, 0xF8) : Rgb.FromArgb(0x16, 0x18, 0x20),
        });
        return form;
    }

    /// <summary>Shown without taking the keyboard from whatever the person is doing meanwhile.</summary>
    private sealed class QuietForm : Forms.Form
    {
        protected override bool ShowWithoutActivation => true;
    }
}
