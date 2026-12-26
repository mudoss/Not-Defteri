using System;
using System.Drawing;
using Microsoft.Win32;

namespace NotDefteri
{
    /// <summary>
    /// Own settings live in HKCU\Software\NotDefteri. On first run the values of the original
    /// Notepad (HKCU\Software\Microsoft\Notepad) are imported, so font/wrap/margins carry over.
    /// </summary>
    internal static class Settings
    {
        const string Own = @"Software\NotDefteri";
        const string Orig = @"Software\Microsoft\Notepad";

        public static string FontName = "Consolas";
        public static int FontTenths = 110;                 // point size * 10
        public static FontStyle Style = FontStyle.Regular;
        public static bool Wrap = false;
        public static bool StatusBar = true;
        public static bool Maximized = false;
        public static int X, Y, W, H;                       // W == 0 -> no saved placement

        public static string Header = "&f";
        public static string Footer = L.T("Sayfa &p");
        public static string PaperName = "";
        public static bool Landscape = false;
        public static int MarginL = 750, MarginR = 750, MarginT = 1000, MarginB = 1000;   // 1/1000 inch

        public static Font MakeFont()
        {
            return new Font(FontName, FontTenths / 10f, Style, GraphicsUnit.Point);
        }

        public static void SetFont(Font f)
        {
            FontName = f.FontFamily.Name;
            FontTenths = (int)Math.Round(f.SizeInPoints * 10f);
            Style = f.Style & (FontStyle.Bold | FontStyle.Italic);
        }

        static int I(RegistryKey k, string name, int def)
        {
            object v = k.GetValue(name);
            if (v is int) return (int)v;
            int r;
            if (v is string && int.TryParse((string)v, out r)) return r;
            return def;
        }

        static string Str(RegistryKey k, string name, string def)
        {
            string v = k.GetValue(name) as string;
            return v != null ? v : def;
        }

        public static void Load()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Own))
                {
                    if (k != null) { LoadOwn(k); return; }
                }
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Orig))
                {
                    if (k != null) LoadOrig(k);
                }
            }
            catch { }
        }

        static void LoadOwn(RegistryKey k)
        {
            FontName = Str(k, "FontName", FontName);
            FontTenths = I(k, "FontTenths", FontTenths);
            Style = (FontStyle)I(k, "FontStyle", (int)Style);
            Wrap = I(k, "Wrap", 0) != 0;
            StatusBar = I(k, "StatusBar", 1) != 0;
            Maximized = I(k, "Maximized", 0) != 0;
            X = I(k, "X", 0); Y = I(k, "Y", 0); W = I(k, "W", 0); H = I(k, "H", 0);
            Header = Str(k, "Header", Header);
            Footer = Str(k, "Footer", Footer);
            PaperName = Str(k, "PaperName", PaperName);
            Landscape = I(k, "Landscape", 0) != 0;
            MarginL = I(k, "MarginL", MarginL); MarginR = I(k, "MarginR", MarginR);
            MarginT = I(k, "MarginT", MarginT); MarginB = I(k, "MarginB", MarginB);
        }

        static void LoadOrig(RegistryKey k)
        {
            FontName = Str(k, "lfFaceName", FontName);
            int pt = I(k, "iPointSize", FontTenths);
            if (pt >= 10 && pt <= 5000) FontTenths = pt;
            Style = FontStyle.Regular;
            if (I(k, "lfWeight", 400) >= 700) Style |= FontStyle.Bold;
            if (I(k, "lfItalic", 0) != 0) Style |= FontStyle.Italic;
            Wrap = I(k, "fWrap", 0) != 0;
            StatusBar = I(k, "StatusBar", 1) != 0;
            X = I(k, "iWindowPosX", 0); Y = I(k, "iWindowPosY", 0);
            W = I(k, "iWindowPosDX", 0); H = I(k, "iWindowPosDY", 0);
            Header = Str(k, "szHeader", Header);
            Footer = Str(k, "szTrailer", Footer);
            MarginL = I(k, "iMarginLeft", MarginL); MarginR = I(k, "iMarginRight", MarginR);
            MarginT = I(k, "iMarginTop", MarginT); MarginB = I(k, "iMarginBottom", MarginB);
        }

        public static void Save()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Own))
                {
                    k.SetValue("FontName", FontName);
                    k.SetValue("FontTenths", FontTenths, RegistryValueKind.DWord);
                    k.SetValue("FontStyle", (int)Style, RegistryValueKind.DWord);
                    k.SetValue("Wrap", Wrap ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("StatusBar", StatusBar ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("Maximized", Maximized ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("X", X, RegistryValueKind.DWord);
                    k.SetValue("Y", Y, RegistryValueKind.DWord);
                    k.SetValue("W", W, RegistryValueKind.DWord);
                    k.SetValue("H", H, RegistryValueKind.DWord);
                    k.SetValue("Header", Header);
                    k.SetValue("Footer", Footer);
                    k.SetValue("PaperName", PaperName);
                    k.SetValue("Landscape", Landscape ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("MarginL", MarginL, RegistryValueKind.DWord);
                    k.SetValue("MarginR", MarginR, RegistryValueKind.DWord);
                    k.SetValue("MarginT", MarginT, RegistryValueKind.DWord);
                    k.SetValue("MarginB", MarginB, RegistryValueKind.DWord);
                }
            }
            catch { }
        }
    }
}
