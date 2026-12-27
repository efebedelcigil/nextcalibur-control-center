using Nextcalibur.Core.Hardware;
using Nextcalibur.Core.Power;
using Xunit;

namespace Nextcalibur.Core.Tests;

public class IdleLoadPickerTests
{
    private static RunningItem Bg(string name, double cpu) => new(RunningKind.Background, name, 100, @"C:\Apps\" + name + ".exe", cpu, 0, null);
    private static RunningItem App(string name, double cpu) => new(RunningKind.App, name, 200, @"C:\Apps\" + name + ".exe", cpu, 0, null);

    [Fact]
    public void Busy_on_two_scans_in_a_row_is_picked() =>
        Assert.Equal(["Updater"], IdleLoadPicker.Choose([Bg("Updater", 2)], [Bg("Updater", 3)], [], []));

    [Theory]
    [InlineData(SystemMode.Office, true, false, true)]
    [InlineData(SystemMode.Office, false, true, false)]
    [InlineData(SystemMode.Balanced, true, false, false)]
    [InlineData(SystemMode.Balanced, false, true, true)]
    [InlineData(SystemMode.Gaming, true, true, false)]
    [InlineData(SystemMode.Performance, true, true, false)]
    [InlineData(null, true, true, false)]
    public void Each_saving_mode_by_its_own_switch_and_never_in_the_fast_ones(SystemMode? mode, bool inPowerSaver, bool inBalanced, bool works) =>
        Assert.Equal(works, IdleLoadPicker.AppliesIn(mode, inPowerSaver, inBalanced));

    [Fact]
    public void Power_Saver_starts_on_and_Balanced_off()
    {
        var fresh = new Nextcalibur.Core.Configuration.AppSettings();
        Assert.True(fresh.EfficiencyModeAutoPowerSaver);
        Assert.False(fresh.EfficiencyModeAutoBalanced);
    }

    [Fact]
    public void Busy_once_is_not() =>
        Assert.Empty(IdleLoadPicker.Choose([], [Bg("Updater", 5)], [], []));

    [Fact]
    public void A_program_with_a_window_is_never_picked() =>
        Assert.Empty(IdleLoadPicker.Choose([App("Editor", 9)], [App("Editor", 9)], [], []));

    [Fact]
    public void Below_the_threshold_is_not_picked() =>
        Assert.Empty(IdleLoadPicker.Choose([Bg("Sync", 0.5)], [Bg("Sync", 0.6)], [], []));

    [Fact]
    public void One_the_person_took_out_is_never_picked_again() =>
        Assert.Empty(IdleLoadPicker.Choose([Bg("Sync", 4)], [Bg("Sync", 4)], [], ["sync"]));

    [Fact]
    public void One_already_on_is_not_picked_twice() =>
        Assert.Empty(IdleLoadPicker.Choose([Bg("Sync", 4)], [Bg("Sync", 4)], ["Sync"], []));

    [Fact]
    public void At_most_a_few_at_a_time_the_busiest_first()
    {
        var before = Enumerable.Range(1, 6).Select(i => Bg("P" + i, i)).ToList();
        var now = Enumerable.Range(1, 6).Select(i => Bg("P" + i, i)).ToList();
        Assert.Equal(["P6", "P5", "P4"], IdleLoadPicker.Choose(before, now, [], [], processors: 4));
    }

    // 27 December 2026: all nineteen of a browser's processes, the one in front
    // too, had been put at the lowest priority for its helpers' sake.
    [Fact]
    public void A_program_whose_other_process_has_a_window_is_not_picked() =>
        Assert.Empty(IdleLoadPicker.Choose([Bg("browser", 2), App("browser", 0)], [Bg("browser", 2), App("browser", 0)], [], [], processors: 16));

    // The same night a computation left running, one whole core of sixteen.
    [Fact]
    public void Half_a_core_or_more_is_work_not_idle_load()
    {
        Assert.Empty(IdleLoadPicker.Choose([Bg("solver", 6.3)], [Bg("solver", 6.3)], [], [], processors: 16));
        Assert.Empty(IdleLoadPicker.Choose([Bg("solver", 6.3)], [Bg("solver", 1.5)], [], [], processors: 16));
        Assert.Equal(["helper"], IdleLoadPicker.Choose([Bg("helper", 2)], [Bg("helper", 2)], [], [], processors: 16));
    }

    [Fact]
    public void Work_split_over_several_processes_is_still_work() =>
        Assert.Empty(IdleLoadPicker.Choose([Bg("w", 2), Bg("w", 2)], [Bg("w", 2), Bg("w", 2)], [], [], processors: 16));

    // A tool started again and again is somebody's work, not something that sits there.
    [Fact]
    public void Another_process_by_the_same_name_is_not_the_same_program_still_busy() =>
        Assert.Empty(IdleLoadPicker.Choose([Bg("find", 2)], [Bg("find", 2) with { Pid = 101 }], [], []));

    [Fact]
    public void Nextcalibur_itself_is_never_picked() =>
        Assert.Empty(IdleLoadPicker.Choose([Bg("NextcaliburHelper", 4)], [Bg("NextcaliburHelper", 4)], [], []));
}
