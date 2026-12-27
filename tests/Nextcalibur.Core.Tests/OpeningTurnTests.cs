using Nextcalibur.Core.Configuration;
using Xunit;

namespace Nextcalibur.Core.Tests;

public class OpeningTurnTests
{
    private readonly string _name = "nc-test-" + Guid.NewGuid().ToString("N");

    /// <summary>Holds the name on a thread of its own - a mutex belongs to one - until told to let go.</summary>
    private Thread Hold(ManualResetEventSlim held, ManualResetEventSlim letGo, bool release = true)
    {
        var thread = new Thread(() =>
        {
            Assert.False(Elevation.AnotherIsAsking(_name, TimeSpan.Zero, out var turn));
            held.Set();
            letGo.Wait();
            if (release) turn!.ReleaseMutex();
        }) { IsBackground = true };
        thread.Start();
        Assert.True(held.Wait(5000));
        return thread;
    }

    [Fact]
    public void The_first_press_asks()
    {
        Assert.False(Elevation.AnotherIsAsking(_name, TimeSpan.Zero, out var turn));
        Assert.NotNull(turn);
        turn.ReleaseMutex();
        turn.Dispose();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]   // a process that ends holds nothing back
    public void A_second_press_leaves_it_to_the_first(bool released)
    {
        using var held = new ManualResetEventSlim();
        using var letGo = new ManualResetEventSlim();
        var first = Hold(held, letGo, released);
        _ = Task.Run(async () => { await Task.Delay(150); letGo.Set(); });
        Assert.True(Elevation.AnotherIsAsking(_name, TimeSpan.FromSeconds(5), out var turn));
        Assert.Null(turn);
        first.Join();
    }

    [Fact]
    public void A_name_held_for_good_does_not_keep_the_application_shut()
    {
        using var held = new ManualResetEventSlim();
        using var letGo = new ManualResetEventSlim();
        var squatter = Hold(held, letGo);
        Assert.False(Elevation.AnotherIsAsking(_name, TimeSpan.FromMilliseconds(100), out _));
        letGo.Set();
        squatter.Join();
    }
}
