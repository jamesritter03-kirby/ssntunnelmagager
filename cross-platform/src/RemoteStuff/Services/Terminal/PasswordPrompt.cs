using System.Text.RegularExpressions;

namespace RemoteStuff.Services.Terminal;

internal static class PasswordPrompt
{
    public static bool IsAuthentication(string line) =>
        Regex.IsMatch(line.Trim(),
            @"\A(?:password:|[^\s@]+@[^\s]+'s password:|(?:\[sudo\] )?password for [^\s:]+:)\z",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}
