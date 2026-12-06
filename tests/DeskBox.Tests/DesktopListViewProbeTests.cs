using DeskBox.Platform;

namespace DeskBox.Tests;

/// <summary>GOXF fork: three-state desktop list-view probe (MSAA, no cross-process memory).</summary>
public sealed class DesktopListViewProbeTests
{
    [Fact]
    public void Classify_SelfChild_IsBlank()
    {
        DesktopListViewHit hit = DesktopListViewProbeNativeMethods.Classify(0, 3, 0, null);
        Assert.True(hit.Succeeded);
        Assert.Equal(-1, hit.ItemIndex);
    }

    [Fact]
    public void Classify_ChildId_IsItemWithText()
    {
        DesktopListViewHit hit = DesktopListViewProbeNativeMethods.Classify(0, 3, 4, "报告.docx");
        Assert.True(hit.Succeeded);
        Assert.Equal(3, hit.ItemIndex);
        Assert.Equal("报告.docx", hit.ItemText);
    }

    [Theory]
    [InlineData(-2147467259, 3, 0)] // E_FAIL
    [InlineData(1, 0, 0)]           // S_FALSE + VT_EMPTY: outside the list view
    [InlineData(0, 8, 0)]           // unexpected VT_BSTR
    public void Classify_Failures_AreNotBlank(int hr, ushort vt, int childId)
    {
        Assert.False(DesktopListViewProbeNativeMethods.Classify(hr, vt, childId, null).Succeeded);
    }
}
