using System.Runtime.InteropServices;
using DeskBox.Helpers;

namespace DeskBox.Platform;

/// <summary>Result of <see cref="DesktopListViewProbeNativeMethods.HitTest"/>.</summary>
internal readonly record struct DesktopListViewHit(bool Succeeded, int ItemIndex, string? ItemText, string? Failure)
{
    internal static DesktopListViewHit Fail(string failure) => new(false, -1, null, failure);
}

/// <summary>
/// GOXF fork, 「拖到桌面 = 放回桌面」: a three-state hit test of the desktop
/// list view (blank / which icon / could not tell). The upstream
/// <c>DesktopBlankHitTest</c> folds "icon" and "hit test failed" into one
/// <c>false</c>; this probe keeps them apart and also reads the label of the
/// icon that was hit, so a drop on the dragged entry's own (visible-hidden)
/// icon is not mistaken for a drop on a folder.
/// <para>
/// Uses MSAA (<c>AccessibleObjectFromWindow</c> + <c>IAccessible::accHitTest</c>
/// / <c>get_accName</c>) like upstream <see cref="DesktopListViewAccessibilityInterop"/>
/// since 1.6.3: no cross-process memory allocation or writes into explorer.exe
/// (AntivirusBehaviorGuardrailTests). Runs on a bounded STA worker with a
/// short watchdog so an Explorer stall never blocks the drag.
/// </para>
/// </summary>
internal static unsafe partial class DesktopListViewProbeNativeMethods
{
    private const uint ObjIdClient = 0xFFFFFFFCu;
    private const ushort VtEmpty = 0;
    private const ushort VtI4 = 3;
    private const ushort VtDispatch = 9;
    private const int ChildIdSelf = 0;
    private const int AccNameSlot = 10;   // IUnknown 3 + IDispatch 4 + get_accName (IAccessible #3)
    private const int AccHitTestSlot = 24; // IUnknown 3 + IDispatch 4 + accHitTest (IAccessible #17)

    private static readonly Guid IidIAccessible =
        new("618736E0-3C3D-11CF-810C-00AA00389B71");

    private static readonly BoundedStaOperationRunner s_probeStaRunner = new(
        maxConcurrency: 1,
        maxQueued: 4,
        queueTimeout: TimeSpan.FromMilliseconds(120),
        threadName: "DeskBox.MappedDropProbeSta");

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeVariant
    {
        public ushort Vt;
        public ushort Reserved1;
        public ushort Reserved2;
        public ushort Reserved3;
        public nint Data1;
        public nint Data2;
    }

    [LibraryImport("oleacc.dll")]
    private static partial int AccessibleObjectFromWindow(
        IntPtr hwnd,
        uint dwId,
        in Guid riid,
        out nint ppvObject);

    [LibraryImport("oleaut32.dll")]
    private static partial int VariantClear(ref NativeVariant pvarg);

    internal static DesktopListViewHit HitTest(IntPtr listView, Win32Helper.POINT screenPoint)
    {
        if (listView == IntPtr.Zero)
        {
            return DesktopListViewHit.Fail("no-list-view");
        }

        try
        {
            var watchdog = new StaOperationWatchdog(
                TimeSpan.FromMilliseconds(250),
                pollInterval: TimeSpan.FromMilliseconds(25));
            StaOperationResult<DesktopListViewHit> result = s_probeStaRunner.RunAsync(
                    () => HitTestOnStaThread(listView, screenPoint.X, screenPoint.Y),
                    CancellationToken.None,
                    watchdog)
                .GetAwaiter()
                .GetResult();
            return result.Started ? result.Value : DesktopListViewHit.Fail("sta-busy");
        }
        catch (StaOperationAbandonedException)
        {
            return DesktopListViewHit.Fail("timeout");
        }
        catch (Exception ex)
        {
            return DesktopListViewHit.Fail("error:" + ex.GetType().Name);
        }
    }

    /// <summary>Maps an accHitTest result to blank / item / failure (unit-tested).</summary>
    internal static DesktopListViewHit Classify(int hresult, ushort variantType, int childId, string? itemText)
    {
        if (hresult < 0)
        {
            return DesktopListViewHit.Fail("hit-test-hr");
        }

        return variantType switch
        {
            VtI4 when childId == ChildIdSelf => new DesktopListViewHit(true, -1, null, null),
            VtI4 when childId > 0 => new DesktopListViewHit(true, childId - 1, itemText, null),
            VtDispatch => new DesktopListViewHit(true, 0, itemText, null),
            VtEmpty => DesktopListViewHit.Fail("outside"),
            _ => DesktopListViewHit.Fail("hit-test-vt"),
        };
    }

    private static DesktopListViewHit HitTestOnStaThread(IntPtr listView, int screenX, int screenY)
    {
        int hr = AccessibleObjectFromWindow(listView, ObjIdClient, in IidIAccessible, out nint accessible);
        if (hr < 0 || accessible == 0)
        {
            return DesktopListViewHit.Fail("no-accessible");
        }

        try
        {
            NativeVariant hit = default;
            try
            {
                nint* vtable = *(nint**)accessible;
                var accHitTest = (delegate* unmanaged[Stdcall]<nint, int, int, NativeVariant*, int>)vtable[AccHitTestSlot];
                int hitHr = accHitTest(accessible, screenX, screenY, &hit);
                int childId = unchecked((int)hit.Data1);
                string? text = null;
                if (hitHr >= 0 && hit.Vt == VtI4 && childId > 0)
                {
                    text = ReadName(accessible, childId);
                }
                else if (hitHr >= 0 && hit.Vt == VtDispatch && hit.Data1 != 0)
                {
                    text = ReadName(hit.Data1, ChildIdSelf);
                }

                return Classify(hitHr, hit.Vt, childId, text);
            }
            finally
            {
                _ = VariantClear(ref hit); // releases a VT_DISPATCH child
            }
        }
        finally
        {
            Marshal.Release(accessible);
        }
    }

    private static string? ReadName(nint accessible, int childId)
    {
        nint* vtable = *(nint**)accessible;
        var getName = (delegate* unmanaged[Stdcall]<nint, NativeVariant, nint*, int>)vtable[AccNameSlot];
        NativeVariant child = new() { Vt = VtI4, Data1 = childId };
        nint bstr = 0;
        int hr = getName(accessible, child, &bstr);
        if (bstr == 0)
        {
            return null;
        }

        try
        {
            return hr >= 0 ? Marshal.PtrToStringBSTR(bstr) : null;
        }
        finally
        {
            Marshal.FreeBSTR(bstr);
        }
    }
}
