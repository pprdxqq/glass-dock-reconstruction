using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace GlassDock;

internal sealed class WindowsKeyHook : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WmKeyDown = 0x0100;
    private const int WmKeyUp = 0x0101;
    private const int WmSysKeyDown = 0x0104;
    private const int WmSysKeyUp = 0x0105;
    private const int VkLWin = 0x5B;
    private const int VkRWin = 0x5C;
    private const long DoubleTapWindowMs = 550;

    private delegate IntPtr HookProcedure(int code, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardData
    {
        public uint VirtualKey;
        public uint ScanCode;
        public uint Flags;
        public uint Time;
        public IntPtr ExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, HookProcedure callback, IntPtr module, uint threadId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hook);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? moduleName);

    private readonly Dispatcher _dispatcher;
    private readonly HookProcedure _callback;
    private IntPtr _hook;
    private long _lastWindowsKeyTick;
    private bool _windowsKeyIsDown;

    public event Action? DoubleTapped;

    public WindowsKeyHook(Dispatcher dispatcher)
    {
        _dispatcher = dispatcher;
        _callback = HookCallback;
    }

    public bool Start()
    {
        if (_hook != IntPtr.Zero) return true;
        _hook = SetWindowsHookEx(WhKeyboardLl, _callback, GetModuleHandle(null), 0);
        return _hook != IntPtr.Zero;
    }

    private IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0)
        {
            var message = wParam.ToInt32();
            var key = Marshal.PtrToStructure<KeyboardData>(lParam).VirtualKey;
            if (key == VkLWin || key == VkRWin)
            {
                if (message == WmKeyUp || message == WmSysKeyUp)
                    _windowsKeyIsDown = false;
                else if ((message == WmKeyDown || message == WmSysKeyDown) && !_windowsKeyIsDown)
                {
                    _windowsKeyIsDown = true;
                    var now = Stopwatch.GetTimestamp();
                    if (_lastWindowsKeyTick != 0 &&
                        Stopwatch.GetElapsedTime(_lastWindowsKeyTick, now).TotalMilliseconds <= DoubleTapWindowMs)
                    {
                        _lastWindowsKeyTick = 0;
                        _dispatcher.BeginInvoke(new Action(() => DoubleTapped?.Invoke()));
                    }
                    else _lastWindowsKeyTick = now;
                }
            }
        }
        return CallNextHookEx(_hook, code, wParam, lParam);
    }

    public void Dispose()
    {
        if (_hook == IntPtr.Zero) return;
        _ = UnhookWindowsHookEx(_hook);
        _hook = IntPtr.Zero;
    }
}