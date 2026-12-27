using System.Diagnostics;

namespace Nextcalibur.Core.Hardware;

/// <summary>
/// Whether a program is Windows itself - what it does is Windows' business, and
/// Nextcalibur says nothing about it (the owner's rule of 28 December 2026).
/// </summary>
public static class WindowsOwnProgram
{
    /// <summary>
    /// True when every process by the name is Windows' own. One that has ended
    /// in between is nobody's to be told about either.
    /// </summary>
    public static bool Is(string processName)
    {
        foreach (var p in Process.GetProcessesByName(processName))
        {
            using (p)
            {
                if (!IsPath(TestPreflight.ImagePath(p.Id))) return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Under the Windows folder, or Defender's; and one with no file to be read:
    /// the kernel's own, like the memory of a virtual machine.
    /// </summary>
    public static bool IsPath(string? path)
    {
        if (string.IsNullOrEmpty(path)) return true;
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        return path.StartsWith(windows, StringComparison.OrdinalIgnoreCase)
            || path.Contains(@"\Windows Defender\", StringComparison.OrdinalIgnoreCase);
    }
}
