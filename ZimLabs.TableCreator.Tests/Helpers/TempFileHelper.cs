namespace ZimLabs.TableCreator.Tests.Helpers;

internal static class TempFileHelper
{
    public static string CreateTempFilePath(string extension = ".txt")
    {
        return Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}{extension}");
    }

    public static void DeleteIfExists(string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}