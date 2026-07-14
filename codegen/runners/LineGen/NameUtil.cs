using System.Text.RegularExpressions;

namespace LineGen;

internal static class NameUtil
{
    public static string ToPascal(string value)
    {
        var parts = Regex.Split(value, @"[-_\s]+").Where(p => p.Length > 0);
        return string.Concat(parts.Select(p => char.ToUpper(p[0]) + p[1..]));
    }
}
