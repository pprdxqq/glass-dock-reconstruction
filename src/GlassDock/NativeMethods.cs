using System.Runtime.InteropServices;
namespace GlassDock;
internal static class NativeMethods
{
    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy { public int State; public int Flags; public int GradientColor; public int AnimationId; }
    [StructLayout(LayoutKind.Sequential)]
    private struct WindowCompositionAttributeData { public int Attribute; public IntPtr Data; public int SizeOfData; }
    [DllImport("user32.dll")]
    private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);
    public static void TryEnableBlur(IntPtr hwnd)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763)) return;
        var policy = new AccentPolicy { State = 4, Flags = 2, GradientColor = unchecked((int)0xCC202632) };
        var size = Marshal.SizeOf<AccentPolicy>();
        var memory = Marshal.AllocHGlobal(size);
        try {
            Marshal.StructureToPtr(policy, memory, false);
            var data = new WindowCompositionAttributeData { Attribute = 19, Data = memory, SizeOfData = size };
            _ = SetWindowCompositionAttribute(hwnd, ref data);
        }
        finally { Marshal.FreeHGlobal(memory); }
    }
}