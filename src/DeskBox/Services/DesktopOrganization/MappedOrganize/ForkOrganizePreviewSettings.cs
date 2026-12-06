using System.Text.Json;

namespace DeskBox.Services;

/// <summary>
/// GOXF/DeskBox fork: 「整理桌面前先显示预览」 (settings page → 桌面整理).
/// Off (default) = 「整理桌面」 finishes in one click (ForkOneClickOrganizer);
/// on = it opens the organize preview first, as upstream does. Stored in its
/// own small file next to <c>fork-organize.json</c> for the same reason as
/// <see cref="ForkOrganizeModeSettings"/>: no upstream settings-model or IPC
/// surface, read at use time by the main process.
/// </summary>
public static class ForkOrganizePreviewSettings
{
    internal const string FileName = "fork-organize-preview.json";
    private const string ShowPreviewProperty = "showPreviewFirst";

    internal static string FilePath =>
        Path.Combine(DeskBoxDataPathService.Current.RootPath, FileName);

    /// <summary>Show the preview before organizing? Missing or unreadable = false (one click).</summary>
    public static bool LoadShowPreviewFirst()
    {
        try
        {
            return LoadShowPreviewFirst(FilePath);
        }
        catch (Exception)
        {
            return false;
        }
    }

    internal static bool LoadShowPreviewFirst(string filePath)
    {
        try
        {
            return File.Exists(filePath) && Parse(File.ReadAllText(filePath));
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static bool TrySave(bool showPreviewFirst)
    {
        try
        {
            return TrySave(showPreviewFirst, FilePath);
        }
        catch (Exception)
        {
            return false;
        }
    }

    internal static bool TrySave(bool showPreviewFirst, string filePath)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.WriteAllText(filePath, Serialize(showPreviewFirst));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public static bool Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind == JsonValueKind.Object &&
                   doc.RootElement.TryGetProperty(ShowPreviewProperty, out JsonElement value) &&
                   value.ValueKind == JsonValueKind.True;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static string Serialize(bool showPreviewFirst) =>
        "{\"" + ShowPreviewProperty + "\":" + (showPreviewFirst ? "true" : "false") + "}";
}
