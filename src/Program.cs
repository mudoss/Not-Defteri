using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace NotDefteri
{
    /// <summary>Quote-aware command-line helpers (Notepad treats the rest of the line as the file name).</summary>
    internal static class CmdLine
    {
        public static string Skip(string s)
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

        public static string First(string s)
        {
            s = s.TrimStart();
            if (s.Length == 0) return "";
            if (s[0] == '"')
            {
                int j = s.IndexOf('"', 1);
                return j < 0 ? s.Substring(1) : s.Substring(1, j - 1);
            }
            int i = 0;
            while (i < s.Length && !char.IsWhiteSpace(s[i])) i++;
            return s.Substring(0, i);
        }

        public static List<string> Split(string s)
        {
            List<string> l = new List<string>();
            s = s.Trim();
            while (s.Length > 0)
            {
                l.Add(First(s));
                s = Skip(s);
            }
            return l;
        }
    }

    internal static class Program
    {
        public const string Version = "1.0.2";

        [STAThread]
        static int Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate (object s, System.Threading.ThreadExceptionEventArgs e) { Crash(e.Exception); };
            AppDomain.CurrentDomain.UnhandledException += delegate (object s, UnhandledExceptionEventArgs e) { Crash(e.ExceptionObject as Exception); };

            try
            {
                ToolStripManager.Renderer = new DarkRenderer();
                Settings.Load();

                string rest = CmdLine.Skip(Environment.CommandLine).Trim();

                // notepad /p file          -> print to the default printer
                // notepad /pt file printer -> print to the named printer
                List<string> t = CmdLine.Split(rest);
                if (t.Count >= 2 &&
                    (string.Equals(t[0], "/p", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(t[0], "/pt", StringComparison.OrdinalIgnoreCase)))
                {
                    string printer = (t.Count >= 3 && string.Equals(t[0], "/pt", StringComparison.OrdinalIgnoreCase)) ? t[2] : null;
                    return PrintFile(t[1], printer);
                }

                // /a and /w only select the default encoding in the original; ignored here
                while (rest.Length >= 2 && rest[0] == '/' && "aAwW".IndexOf(rest[1]) >= 0 &&
                       (rest.Length == 2 || char.IsWhiteSpace(rest[2])))
                    rest = CmdLine.Skip(rest);

                string path = null;
                if (rest.Length > 0) path = rest[0] == '"' ? CmdLine.First(rest) : rest;

                Application.Run(new MainForm(path));
                return 0;
            }
            catch (Exception ex)
            {
                Crash(ex);
                return 1;
            }
        }

        static int PrintFile(string file, string printer)
        {
            try
            {
                Enc enc;
                Eol eol;
                string text = DocIO.Load(file, true, Enc.Utf8, out enc, out eol);
                TextPrinter.Print(null, text, null, Path.GetFileName(file), Settings.MakeFont(), false, printer);
                return 0;
            }
            catch (Exception ex)
            {
                DarkMsg.Show(null, string.Format(L.T("{0} yazdırılamıyor."), file) + "\r\n\r\n" + ex.Message, L.T("Not Defteri"), 0, L.T("Tamam"));
                return 1;
            }
        }

        static void Crash(Exception ex)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NotDefteri");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "errors.log"), DateTime.Now.ToString("s") + "  " + ex + "\r\n\r\n");
            }
            catch { }
            try
            {
                MessageBox.Show(L.T("Not Defteri beklenmeyen bir hatayla karşılaştı:\r\n\r\n") + (ex != null ? ex.Message : L.T("bilinmiyor")) +
                                L.T("\r\n\r\nAyrıntılar %APPDATA%\\NotDefteri\\errors.log dosyasına yazıldı."),
                                L.T("Not Defteri"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch { }
        }
    }
}
