using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

// Windows starts "<Debugger> <original command line>" when notepad.exe is launched
// (Image File Execution Options). This tiny launcher drops the first token (the path of
// notepad.exe) and starts NotDefteri.exe with the remaining arguments, unchanged.
internal static class Launcher
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    static string Skip(string s)
    {
        s = s.TrimStart();
        if (s.Length == 0) return s;
        int i = 0;
        if (s[0] == '"')
        {
            i = 1;
            while (i < s.Length && s[i] != '"') i++;
            i++;
        }
        else
        {
            while (i < s.Length && !char.IsWhiteSpace(s[i])) i++;
        }
        return i >= s.Length ? "" : s.Substring(i).TrimStart();
    }

    static int Main()
    {
        string exe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NotDefteri.exe");
        if (!File.Exists(exe))
        {
            bool tr = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr";
            MessageBox(IntPtr.Zero,
                tr ? "NotDefteri.exe başlatıcının yanında bulunamadı.\r\n\r\nÖzgün Not Defteri'ni geri yüklemek için \"Revert to Windows Notepad.cmd\" dosyasını çalıştırın."
                   : "NotDefteri.exe was not found next to the launcher.\r\n\r\nRun \"Revert to Windows Notepad.cmd\" to restore the original Notepad.",
                "Not Defteri", 0x10);
            return 1;
        }
        string rest = Skip(Skip(Environment.CommandLine));
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo(exe, rest);
            psi.UseShellExecute = false;
            Process.Start(psi);
            return 0;
        }
        catch (Exception ex)
        {
            MessageBox(IntPtr.Zero, ex.Message, "Not Defteri", 0x10);
            return 1;
        }
    }
}
