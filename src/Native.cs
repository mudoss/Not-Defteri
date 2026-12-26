using System;
using System.Runtime.InteropServices;

namespace NotDefteri
{
    internal static class Native
    {
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_CLEAR = 0x0303;
        public const int EM_GETLINECOUNT = 0x00BA;
        public const int EM_LINEINDEX = 0x00BB;
        public const int EM_REPLACESEL = 0x00C2;
        public const int EM_LINEFROMCHAR = 0x00C9;
        public const int EM_SETTABSTOPS = 0x00CB;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        public static extern int SetWindowTheme(IntPtr hWnd, string subAppName, string subIdList);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        /// <summary>Dark title bar (Windows 10 1809+).</summary>
        public static void DarkTitleBar(IntPtr hwnd)
        {
            try
            {
                int v = 1;
                if (DwmSetWindowAttribute(hwnd, 20, ref v, 4) != 0)
                    DwmSetWindowAttribute(hwnd, 19, ref v, 4);
            }
            catch { }
        }

        /// <summary>Dark scroll bars for a native control.</summary>
        public static void DarkScroll(IntPtr hwnd)
        {
            try { SetWindowTheme(hwnd, "DarkMode_Explorer", null); } catch { }
        }

        /// <summary>Tab stops every 'dlu' dialog units (32 = 8 average characters, like Notepad).</summary>
        public static void SetTabStops(IntPtr hwnd, int dlu)
        {
            IntPtr p = Marshal.AllocHGlobal(4);
            try
            {
                Marshal.WriteInt32(p, dlu);
                SendMessage(hwnd, EM_SETTABSTOPS, (IntPtr)1, p);
            }
            finally { Marshal.FreeHGlobal(p); }
        }
    }
}
