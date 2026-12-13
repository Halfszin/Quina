using System;
using System.Runtime.InteropServices;

namespace Quina;

static class Native
{
    public const int WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;
    const int GWL_EXSTYLE = -20, SM_SWAPBUTTON = 23, VK_LBUTTON = 0x01, VK_RBUTTON = 0x02;

    public struct POINT { public int X, Y; }

    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern uint GetDpiForSystem();
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int index);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetWindowLongPtr(IntPtr hwnd, int index);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern IntPtr SetWindowLongPtr(IntPtr hwnd, int index, IntPtr value);
    [DllImport("shell32.dll")] static extern int SHQueryUserNotificationState(out int state);

    // GetAsyncKeyState lê o botão físico; com botões trocados, o principal é o direito.
    public static bool PrimaryButtonDown() =>
        (GetAsyncKeyState(GetSystemMetrics(SM_SWAPBUTTON) != 0 ? VK_RBUTTON : VK_LBUTTON) & 0x8000) != 0;

    // 2 = app em tela cheia, 3 = jogo Direct3D em tela cheia, 4 = modo apresentação.
    public static bool IsFullscreenAppRunning() =>
        SHQueryUserNotificationState(out int s) == 0 && s is 2 or 3 or 4;

    public static void AddExStyle(IntPtr hwnd, int flags) =>
        SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)((long)GetWindowLongPtr(hwnd, GWL_EXSTYLE) | flags));

    public static void SetClickThrough(IntPtr hwnd, bool on)
    {
        long style = (long)GetWindowLongPtr(hwnd, GWL_EXSTYLE);
        style = on ? style | WS_EX_TRANSPARENT : style & ~WS_EX_TRANSPARENT;
        SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)style);
    }
}
