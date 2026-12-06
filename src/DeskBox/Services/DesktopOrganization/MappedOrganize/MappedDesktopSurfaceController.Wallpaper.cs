using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DeskBox.Platform;
using static DeskBox.Platform.MappedDesktopSurfaceNativeMethods;

namespace DeskBox.Services;

/// <summary>
/// The replacement view is an ordinary child window, so nothing paints the wallpaper under its
/// transparent (CLR_NONE) list view and the default window background shows instead. Each window in
/// the chain from the list view to the host paints the desktop wallpaper as its background.
/// </summary>
internal sealed partial class MappedDesktopSurfaceController
{
    private const uint WmEraseBackground = 0x0014;
    private const uint WmNonClientDestroy = 0x0082;
    private const uint WmPrintClient = 0x0318;
    private const nuint WallpaperSubclassId = 0x44425750; // "DBWP"

    private void EnsureWallpaperBackdrop(IntPtr listView)
    {
        for (IntPtr window = listView; window != IntPtr.Zero && window != _host; window = Win32Helper.GetParent(window))
        {
            // Re-registering the same procedure and id only refreshes it, so this is safe on every tick.
            if (!TrySubclassForWallpaper(window))
            {
                Fail("Could not paint the wallpaper under the desktop surface.");
                return;
            }
        }
    }

    private static unsafe bool TrySubclassForWallpaper(IntPtr window) =>
        SetWindowSubclass(window,
            (IntPtr)(delegate* unmanaged[Stdcall]<IntPtr, uint, IntPtr, IntPtr, nuint, nuint, IntPtr>)&WallpaperSubclassProcedure,
            WallpaperSubclassId, 0);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe IntPtr WallpaperSubclassProcedure(IntPtr window, uint message, IntPtr wParam, IntPtr lParam,
        nuint id, nuint data)
    {
        if ((message == WmEraseBackground || message == WmPrintClient) && PaintWallpaper(window, wParam))
        {
            return new IntPtr(1);
        }

        if (message == WmNonClientDestroy)
        {
            RemoveWindowSubclass(window,
                (IntPtr)(delegate* unmanaged[Stdcall]<IntPtr, uint, IntPtr, IntPtr, nuint, nuint, IntPtr>)&WallpaperSubclassProcedure,
                id);
        }

        return DefSubclassProc(window, message, wParam, lParam);
    }

    /// <summary>Paints the desktop wallpaper into <paramref name="deviceContext"/>, aligned to the screen.</summary>
    internal static bool PaintWallpaper(IntPtr window, IntPtr deviceContext)
    {
        if (deviceContext == IntPtr.Zero)
        {
            return false;
        }

        // A window DC is already screen-aligned. A buffered-paint or print DC starts at the client
        // origin, so shift it by the window's screen position first.
        if (WindowFromDC(deviceContext) != IntPtr.Zero)
        {
            return PaintDesktop(deviceContext);
        }

        Win32Helper.POINT origin = default;
        if (!Win32Helper.ClientToScreen(window, ref origin) ||
            !OffsetViewportOrgEx(deviceContext, -origin.X, -origin.Y, out Win32Helper.POINT previous))
        {
            return false;
        }

        try
        {
            return PaintDesktop(deviceContext);
        }
        finally
        {
            SetViewportOrgEx(deviceContext, previous.X, previous.Y, out _);
        }
    }
}
