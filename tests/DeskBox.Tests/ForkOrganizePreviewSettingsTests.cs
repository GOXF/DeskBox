using DeskBox.Services;

namespace DeskBox.Tests;

/// <summary>GOXF fork: 「整理桌面前先显示预览」 switch (default off = one click).</summary>
public sealed class ForkOrganizePreviewSettingsTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("not json", false)]
    [InlineData("[]", false)]
    [InlineData("{\"showPreviewFirst\":\"true\"}", false)]
    [InlineData("{\"showPreviewFirst\":false}", false)]
    [InlineData("{\"showPreviewFirst\":true}", true)]
    public void Parse_DefaultsToOneClick(string? json, bool expected)
    {
        Assert.Equal(expected, ForkOrganizePreviewSettings.Parse(json));
    }

    [Fact]
    public void Serialize_RoundTrips()
    {
        Assert.True(ForkOrganizePreviewSettings.Parse(ForkOrganizePreviewSettings.Serialize(true)));
        Assert.False(ForkOrganizePreviewSettings.Parse(ForkOrganizePreviewSettings.Serialize(false)));
    }

    [Fact]
    public void Setting_IsPersistedToItsOwnFile()
    {
        string directory = Path.Combine(Path.GetTempPath(), "deskbox-fork-preview-tests", Guid.NewGuid().ToString("N"));
        string file = Path.Combine(directory, ForkOrganizePreviewSettings.FileName);
        try
        {
            Assert.False(ForkOrganizePreviewSettings.LoadShowPreviewFirst(file));
            Assert.True(ForkOrganizePreviewSettings.TrySave(true, file));
            Assert.True(ForkOrganizePreviewSettings.LoadShowPreviewFirst(file));
            Assert.True(ForkOrganizePreviewSettings.TrySave(false, file));
            Assert.False(ForkOrganizePreviewSettings.LoadShowPreviewFirst(file));
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
