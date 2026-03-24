namespace RoboTupiniquim.ConsoleApp;

using System.Text.RegularExpressions;

internal static partial class RobotRegex
{
    [GeneratedRegex(@"^\d+[ ,]+\d+[ ,]+[NSLO]$", RegexOptions.IgnoreCase)]
    public static partial Regex ValidPositionFormat();
    [GeneratedRegex(@"^[DEM]+$", RegexOptions.IgnoreCase)]
    public static partial Regex ValidCommandSequence();
    [GeneratedRegex(@"[ ,]+")]
    public static partial Regex CleanPositionFormat();
}