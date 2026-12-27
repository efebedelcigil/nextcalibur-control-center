using Nextcalibur.Core.Configuration;
using Nextcalibur.Core.Hardware;
using Xunit;

namespace Nextcalibur.Core.Tests;

public class WindowsOwnProgramTests
{
    private static readonly string Windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

    [Fact]
    public void The_Windows_folder_and_Defender_are_Windows_own()
    {
        Assert.True(WindowsOwnProgram.IsPath(Path.Combine(Windows, "System32", "SearchIndexer.exe")));
        Assert.True(WindowsOwnProgram.IsPath((Windows + @"\SystemApps\x.exe").ToUpperInvariant()));
        Assert.True(WindowsOwnProgram.IsPath(@"C:\ProgramData\Microsoft\Windows Defender\Platform\4.18\MsMpEng.exe"));
        Assert.True(WindowsOwnProgram.IsPath(null));
    }

    [Theory]
    [InlineData(@"C:\Program Files\MATLAB\R2026a\bin\win64\MATLAB.exe")]
    [InlineData(@"C:\Program Files\WindowsApps\Some.App\app.exe")]
    public void A_program_of_the_persons_is_not(string path) => Assert.False(WindowsOwnProgram.IsPath(path));

    [Fact]
    public void A_folder_whose_name_only_begins_like_Windows_is_not() =>
        Assert.False(WindowsOwnProgram.IsPath(Windows + @"-tools\loop.exe"));

    [Fact]
    public void The_exceptions_start_empty() => Assert.Empty(new AppSettings().HeatExceptions);
}
