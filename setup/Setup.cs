using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NotDefteriKurulum
{
    static class Program
    {
        public static bool Tr;
        public static string L(string tr, string en) { return Tr ? tr : en; }

        [STAThread]
        static void Main(string[] args)
        {
            Tr = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr";
            C.Init();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool uninstall = args.Length > 0 && (args[0] == "--uninstall" || args[0] == "/uninstall");
            if (uninstall)
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
                if (MessageBox.Show(L("Not Defteri kaldırılsın mı?", "Remove Not Defteri?"), L("Kaldır", "Remove"), MessageBoxButtons.YesNo) == DialogResult.Yes)
                    Uninstall(dir);
                return;
            }
            Application.Run(new SetupForm());
        }

        static readonly string[] IfeoKeys = new string[]
        {
            @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\notepad.exe",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\notepad.exe"
        };

        public static void ApplyHook(string dir)
        {
            string launcher = Path.Combine(dir, "NotDefteriLauncher.exe");
            string hook = "\"" + launcher + "\"";
            foreach (string keyPath in IfeoKeys)
            {
                try
                {
                    using (RegistryKey k = Registry.LocalMachine.CreateSubKey(keyPath))
                    {
                        string cur = k.GetValue("Debugger") as string;
                        string prev = k.GetValue("NotDefteri_Previous") as string;
                        if (!string.IsNullOrEmpty(cur) && cur.IndexOf("NotDefteriLauncher.exe", StringComparison.OrdinalIgnoreCase) < 0 && string.IsNullOrEmpty(prev))
                            k.SetValue("NotDefteri_Previous", cur);
                        k.SetValue("Debugger", hook);
                    }
                }
                catch { }
            }
        }

        public static void RevertHook()
        {
            foreach (string keyPath in IfeoKeys)
            {
                try
                {
                    using (RegistryKey k = Registry.LocalMachine.OpenSubKey(keyPath, true))
                    {
                        if (k == null) continue;
                        string dbg = k.GetValue("Debugger") as string;
                        if (dbg != null && dbg.IndexOf("NotDefteriLauncher.exe", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string prev = k.GetValue("NotDefteri_Previous") as string;
                            if (!string.IsNullOrEmpty(prev)) k.SetValue("Debugger", prev);
                            else k.DeleteValue("Debugger", false);
                        }
                        k.DeleteValue("NotDefteri_Previous", false);
                        try
                        {
                            if (k.ValueCount == 0 && k.SubKeyCount == 0)
                                Registry.LocalMachine.DeleteSubKey(keyPath, false);
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }

        static void Uninstall(string dir)
        {
            RevertHook();
            string exe = Path.Combine(dir, "NotDefteri.exe");
            try { if (File.Exists(exe)) Process.Start(new ProcessStartInfo(exe, "--unregister") { UseShellExecute = false, CreateNoWindow = true }).WaitForExit(5000); } catch { }
            try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\NotDefteri", false); } catch { }
            string desktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Not Defteri.lnk");
            string startMenu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), @"Programs\Not Defteri.lnk");
            try { if (File.Exists(desktop)) File.Delete(desktop); } catch { }
            try { if (File.Exists(startMenu)) File.Delete(startMenu); } catch { }
            string self = Assembly.GetExecutingAssembly().Location;
            foreach (string f in Directory.GetFiles(dir))
            {
                if (string.Equals(f, self, StringComparison.OrdinalIgnoreCase)) continue;
                try { File.Delete(f); } catch { }
            }
            try
            {
                string cmd = "ping 127.0.0.1 -n 3 >nul & del /f /q \"" + self + "\" & rmdir /s /q \"" + dir + "\"";
                Process.Start(new ProcessStartInfo("cmd.exe", "/c " + cmd) { UseShellExecute = false, CreateNoWindow = true });
            }
            catch { }
        }
    }

    static class C
    {
        public static Color Bg, Panel, Panel2, Border, Text, Dim, Accent, AccentDark, AccentLight, TextOnAccent;
        public static bool Dark, Win11Style;
        public static float Scale = 1f;
        public static int S(int v) { return (int)Math.Round(v * Scale); }
        static Color Cc(int rgb) { return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }
        static Color Blend(Color a, Color b, double t)
        {
            return Color.FromArgb(255, (int)(a.R * t + b.R * (1 - t)), (int)(a.G * t + b.G * (1 - t)), (int)(a.B * t + b.B * (1 - t)));
        }
        public static void Init()
        {
            try { using (var g = Graphics.FromHwnd(IntPtr.Zero)) Scale = g.DpiX / 96f; } catch { }
            Dark = false;
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    if (k != null) Dark = Convert.ToInt32(k.GetValue("AppsUseLightTheme", 1)) == 0;
            }
            catch { }
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    int b;
                    if (k != null && int.TryParse(k.GetValue("CurrentBuildNumber") as string, out b)) Win11Style = b >= 22000;
                }
            }
            catch { }
            Color acc = Cc(0x0078D4);
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent"))
                {
                    var pal = k != null ? k.GetValue("AccentPalette") as byte[] : null;
                    if (pal != null && pal.Length >= 20)
                        acc = Color.FromArgb(255, pal[12], pal[13], pal[14]);
                }
            }
            catch { }
            Accent = acc;
            AccentDark = Blend(acc, Color.Black, 0.78);
            AccentLight = Blend(acc, Color.White, Dark ? 0.55 : 0.75);
            double lum = 0.299 * acc.R + 0.587 * acc.G + 0.114 * acc.B;
            TextOnAccent = lum > 150 ? Color.Black : Color.White;
            if (Dark) { Bg = Cc(0x202020); Panel = Cc(0x2B2B2B); Panel2 = Cc(0x323232); Border = Cc(0x4E4E4E); Text = Cc(0xF2F2F2); Dim = Cc(0xAAAAAA); }
            else { Bg = Cc(0xF9F9F9); Panel = Cc(0xF3F3F3); Panel2 = Cc(0xFFFFFF); Border = Cc(0xD1D1D1); Text = Cc(0x1B1B1B); Dim = Cc(0x5F5F5F); }
        }
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        public static void StyleTitleBar(Form f)
        {
            if (f == null || !f.IsHandleCreated) return;
            try
            {
                int v = Dark ? 1 : 0;
                DwmSetWindowAttribute(f.Handle, 20, ref v, 4);
                int c = Win11Style ? 2 : 1;
                DwmSetWindowAttribute(f.Handle, 33, ref c, 4);
            }
            catch { }
        }
    }

    class SetupForm : Form
    {
        readonly TextBox folderBox;
        readonly Button btnBrowse, btnInstall, btnCancel, btnOpen;
        readonly Label statusLbl, doneLbl;
        string targetExe;

        public SetupForm()
        {
            const int W = 640;
            const int margin = 28;
            const int contentW = W - margin * 2;
            const int boxH = 32;
            const int btnH = 32;

            Text = Program.L("Not Defteri - Kurulum", "Not Defteri - Setup");
            BackColor = C.Bg; ForeColor = C.Text;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(C.S(W), C.S(380));
            MaximizeBox = false; MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5f);
            HandleCreated += (s, e) => C.StyleTitleBar(this);

            var head = new Panel { Left = 0, Top = 0, Width = C.S(W), Height = C.S(72), BackColor = C.Panel };
            var titleLbl = new Label { Text = "Not Defteri", Left = C.S(margin), Top = C.S(14), Width = C.S(contentW), Height = C.S(30), Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = C.Text, BackColor = Color.Transparent };
            var subLbl = new Label { Text = Program.L("Kurulum", "Setup"), Left = C.S(margin), Top = C.S(46), Width = C.S(contentW), Height = C.S(20), ForeColor = C.Dim, BackColor = Color.Transparent };
            head.Controls.Add(titleLbl); head.Controls.Add(subLbl);
            Controls.Add(head);

            var lblFolder = new Label { Text = Program.L("Kurulum klasörü:", "Installation folder:"), Left = C.S(margin), Top = C.S(88), Width = C.S(contentW), Height = C.S(20), ForeColor = C.Text };
            Controls.Add(lblFolder);

            int browseW = C.S(110);
            int boxW = C.S(contentW) - browseW - C.S(8);
            folderBox = new TextBox { Left = C.S(margin), Top = C.S(112), Width = boxW, Height = C.S(boxH), BackColor = C.Panel2, ForeColor = C.Text, BorderStyle = BorderStyle.FixedSingle, Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Not Defteri") };
            Controls.Add(folderBox);
            btnBrowse = new Button { Text = Program.L("Göz at", "Browse"), Left = C.S(margin) + boxW + C.S(8), Top = C.S(112), Width = browseW, Height = C.S(btnH), FlatStyle = FlatStyle.Flat, BackColor = C.Panel, ForeColor = C.Text, Font = new Font("Segoe UI", 9.5f) };
            btnBrowse.FlatAppearance.BorderSize = 1;
            btnBrowse.FlatAppearance.BorderColor = C.Border;
            btnBrowse.Click += (s, e) => { using (var d = new FolderBrowserDialog()) { d.SelectedPath = folderBox.Text; if (d.ShowDialog() == DialogResult.OK) folderBox.Text = d.SelectedPath; } };
            Controls.Add(btnBrowse);

            statusLbl = new Label { Text = Program.L("Hazır.", "Ready."), Left = C.S(margin), Top = C.S(160), Width = C.S(contentW), Height = C.S(36), ForeColor = C.Dim };
            Controls.Add(statusLbl);
            doneLbl = new Label { Text = "", Left = C.S(margin), Top = C.S(200), Width = C.S(contentW), Height = C.S(24), ForeColor = C.AccentLight, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            Controls.Add(doneLbl);

            int bw = C.S(110), bh = C.S(btnH);
            int btnTop = C.S(320);
            btnCancel = new Button { Text = Program.L("Vazgeç", "Cancel"), Left = C.S(margin) + C.S(contentW) - bw - C.S(8) - bw, Top = btnTop, Width = bw, Height = bh, FlatStyle = FlatStyle.Flat, BackColor = C.Panel, ForeColor = C.Text, Font = new Font("Segoe UI", 9.5f) };
            btnCancel.FlatAppearance.BorderSize = 1; btnCancel.FlatAppearance.BorderColor = C.Border;
            btnCancel.Click += (s, e) => Close();
            btnInstall = new Button { Text = Program.L("Kur", "Install"), Left = C.S(margin) + C.S(contentW) - bw, Top = btnTop, Width = bw, Height = bh, FlatStyle = FlatStyle.Flat, BackColor = C.Accent, ForeColor = C.TextOnAccent, Font = new Font("Segoe UI", 9.5f) };
            btnInstall.FlatAppearance.BorderSize = 1; btnInstall.FlatAppearance.BorderColor = C.AccentDark;
            btnInstall.Click += (s, e) => DoInstall();
            btnOpen = new Button { Text = Program.L("Aç", "Open"), Left = C.S(margin) + C.S(contentW) - bw, Top = btnTop, Width = bw, Height = bh, FlatStyle = FlatStyle.Flat, BackColor = C.Accent, ForeColor = C.TextOnAccent, Font = new Font("Segoe UI", 9.5f), Visible = false };
            btnOpen.FlatAppearance.BorderSize = 1; btnOpen.FlatAppearance.BorderColor = C.AccentDark;
            btnOpen.Click += (s, e) => { try { Process.Start(targetExe); } catch { } Close(); };
            Controls.Add(btnCancel); Controls.Add(btnInstall); Controls.Add(btnOpen);
        }

        void DoInstall()
        {
            string dir = folderBox.Text.Trim();
            if (string.IsNullOrEmpty(dir)) { statusLbl.Text = Program.L("Bir klasör seçin.", "Select a folder."); return; }
            btnInstall.Enabled = false; btnBrowse.Enabled = false;
            try
            {
                Directory.CreateDirectory(dir);
                var asm = Assembly.GetExecutingAssembly();

                targetExe = Path.Combine(dir, "NotDefteri.exe");
                ExtractResource(asm, "NotDefteri.exe", targetExe);
                string launcherExe = Path.Combine(dir, "NotDefteriLauncher.exe");
                ExtractResource(asm, "NotDefteriLauncher.exe", launcherExe);

                string desktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Not Defteri.lnk");
                MakeShortcut(desktop, targetExe, dir);
                string sm = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs");
                Directory.CreateDirectory(sm);
                MakeShortcut(Path.Combine(sm, "Not Defteri.lnk"), targetExe, dir);

                try
                {
                    using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\NotDefteri"))
                    {
                        k.SetValue("DisplayName", "Not Defteri");
                        k.SetValue("DisplayVersion", "1.0.2");
                        k.SetValue("InstallLocation", dir);
                        k.SetValue("DisplayIcon", targetExe + ",0");
                        k.SetValue("UninstallString", "\"" + Assembly.GetExecutingAssembly().Location + "\" --uninstall");
                    }
                }
                catch { }

                Program.ApplyHook(dir);

                statusLbl.Text = Program.L("Kurulum tamamlandı.", "Installation completed.");
                doneLbl.Text = dir;
                btnOpen.Visible = true; btnInstall.Visible = false;
                btnCancel.Text = Program.L("Kapat", "Close");
            }
            catch (Exception ex)
            {
                statusLbl.Text = Program.L("Hata: ", "Error: ") + ex.Message;
                btnInstall.Enabled = true;
            }
        }

        static void ExtractResource(Assembly asm, string suffix, string dest)
        {
            string found = null;
            foreach (string rn in asm.GetManifestResourceNames())
                if (rn.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) { found = rn; break; }
            if (found == null) throw new FileNotFoundException("Kaynak bulunamadı: " + suffix);
            using (Stream st = asm.GetManifestResourceStream(found))
            {
                if (st == null) throw new FileNotFoundException("Kaynak akışı açılamadı: " + found);
                using (var fs = new FileStream(dest, FileMode.Create, FileAccess.Write))
                    st.CopyTo(fs);
            }
        }

        static void MakeShortcut(string lnk, string target, string workdir)
        {
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(shellType);
                object sc = shellType.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                Type scType = sc.GetType();
                scType.InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { target });
                scType.InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { workdir });
                scType.InvokeMember("IconLocation", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { target + ",0" });
                scType.InvokeMember("Description", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { "Not Defteri" });
                scType.InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, sc, null);
            }
            catch { }
        }
    }
}
