using System.Runtime.InteropServices;

namespace TS6Overlay;

internal static class NativeMethods
{
    public const int GWL_EXSTYLE = -20;
    public const int WS_EX_LAYERED = 0x80000;
    public const int WS_EX_TRANSPARENT = 0x20;
    public const int WS_EX_TOOLWINDOW = 0x80;
    /// <summary>Окно не забирает активацию: игра не теряет фокус и не показывает курсор.</summary>
    public const int WS_EX_NOACTIVATE = 0x08000000;

    public const int WM_HOTKEY = 0x0312;
    public const int WM_MOUSEACTIVATE = 0x0021;
    /// <summary>Ответ на WM_MOUSEACTIVATE: обработать клик, но окно не активировать.</summary>
    public const int MA_NOACTIVATE = 3;

    public static readonly IntPtr HWND_TOPMOST = new(-1);

    private const int SWP_NOSIZE = 0x0001;
    private const int SWP_NOMOVE = 0x0002;
    private const int SWP_NOACTIVATE = 0x0010;
    private const int SWP_SHOWWINDOW = 0x0040;

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    public struct SIZE { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    public struct BLENDFUNCTION
    {
        public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BitmapInfoHeader
    {
        public uint Size;
        public int Width, Height;
        public ushort Planes, BitCount;
        public uint Compression, SizeImage;
        public int XPelsPerMeter, YPelsPerMeter;
        public uint ClrUsed, ClrImportant;
    }

    [DllImport("user32.dll", EntryPoint = "SetWindowPos")]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint flags);

    [DllImport("user32.dll")]
    public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UpdateLayeredWindow(
        IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
        IntPtr hdcSrc, ref POINT pptSrc, uint crKey, ref BLENDFUNCTION pblend, uint dwFlags);

    [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
    public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern IntPtr CreateDIBSection(IntPtr dc, ref BitmapInfoHeader header,
        uint usage, out IntPtr pixels, IntPtr section, uint offset);

    [DllImport("gdi32.dll", ExactSpelling = true)]
    public static extern bool DeleteDC(IntPtr hdc);

    [DllImport("gdi32.dll")]
    public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

    [DllImport("gdi32.dll", ExactSpelling = true)]
    public static extern bool DeleteObject(IntPtr hObject);

    [DllImport("user32.dll")]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll")]
    public static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hwnd, uint msg, IntPtr wparam, IntPtr lparam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr GetModuleHandle(string lpModuleName);

    public static void SetTopmost(IntPtr hwnd) =>
        SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);

    // Рисуем прямо в 32-битный буфер окна. Верхняя строка идёт первой,
    // каналы цвета уже умножены на альфа-канал, как требует AC_SRC_ALPHA.
    internal sealed class Layer : IDisposable
    {
        private readonly IntPtr _dc, _bitmap, _previous;
        private const uint ULW_ALPHA = 2;
        private const byte AC_SRC_ALPHA = 1;
        public Bitmap Image { get; }
        private bool _disposed;

        public Layer(Size size, int dpi)
        {
            var header = new BitmapInfoHeader {
                Size = (uint)Marshal.SizeOf<BitmapInfoHeader>(),
                Width = size.Width, Height = -size.Height, Planes = 1, BitCount = 32
            };
            try
            {
                _dc = CreateCompatibleDC(IntPtr.Zero);
                if (_dc == IntPtr.Zero) throw new System.ComponentModel.Win32Exception();
                _bitmap = CreateDIBSection(_dc, ref header, 0, out var data, IntPtr.Zero, 0);
                if (_bitmap == IntPtr.Zero) throw new System.ComponentModel.Win32Exception();
                _previous = SelectObject(_dc, _bitmap);
                if (_previous == IntPtr.Zero) throw new System.ComponentModel.Win32Exception();
                Image = new Bitmap(size.Width, size.Height, size.Width * 4,
                    System.Drawing.Imaging.PixelFormat.Format32bppPArgb, data);
                Image.SetResolution(dpi, dpi);
            }
            catch { Dispose(); throw; }
        }

        public void Present(IntPtr handle, Point location)
        {
            var dest = new POINT { X = location.X, Y = location.Y };
            var size = new SIZE { X = Image.Width, Y = Image.Height };
            var origin = new POINT();
            var blend = new BLENDFUNCTION { SourceConstantAlpha = 255, AlphaFormat = AC_SRC_ALPHA };
            if (!UpdateLayeredWindow(handle, IntPtr.Zero, ref dest, ref size, _dc,
                ref origin, 0, ref blend, ULW_ALPHA))
                throw new System.ComponentModel.Win32Exception();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Image?.Dispose();
            if (_previous != IntPtr.Zero) SelectObject(_dc, _previous);
            if (_bitmap != IntPtr.Zero) DeleteObject(_bitmap);
            if (_dc != IntPtr.Zero) DeleteDC(_dc);
        }
    }

    /// <summary>Unlocked: capsules remain visible and draggable, empty pixels transparent.</summary>
    public static void SetPlainWindow(IntPtr hwnd)
    {
        int style = GetWindowLong(hwnd, GWL_EXSTYLE);
        style = (style | WS_EX_LAYERED | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE) & ~WS_EX_TRANSPARENT;
        SetWindowLong(hwnd, GWL_EXSTYLE, style);
        SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
    }

    /// <summary>Клики насквозь (для игры): чернила окна не мешают нажатиям.</summary>
    public static void SetClickThrough(IntPtr hwnd)
    {
        int style = GetWindowLong(hwnd, GWL_EXSTYLE) | WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
        SetWindowLong(hwnd, GWL_EXSTYLE, style);
        SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
    }
}
