namespace ZimLabs.TableCreator.Tests.Helpers;

internal static class LineEndingHelper
{
    public static string Normalize(string value)
    {
        return value.Replace("\r\n", "\n");
    }
}