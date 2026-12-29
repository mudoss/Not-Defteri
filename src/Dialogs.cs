using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace NotDefteri
{
    // ------------------------------------------------------------ message box

    internal static class DarkMsg
    {
        /// <summary>Shows a dark message box; returns the index of the pressed button.</summary>
        public static int Show(IWin32Window owner, string text, string title, int cancelIndex, params string[] buttons)
        {
            using (MsgForm f = new MsgForm(text, title, cancelIndex, buttons))
            {
                f.ShowDialog(owner);
                return f.Result;
            }
        }
    }

    internal class MsgForm : DarkForm
    {
        public int Result;

        public MsgForm(string text, string title, int cancelIndex, string[] buttons)
        {
            AutoScaleMode = AutoScaleMode.None;
            MakeDialog();
            Text = title;
            Result = cancelIndex;

            int pad = Theme.S(22);
            Size ts = TextRenderer.MeasureText(text, Font, new Size(Theme.S(380), 0),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            int bw = Theme.S(88), bh = Theme.S(28), gap = Theme.S(8), vpad = Theme.S(12);
            int btnsW = buttons.Length * bw + (buttons.Length - 1) * gap;
            int contentW = Math.Max(Math.Max(ts.Width, btnsW), Theme.S(240));
            int footerH = bh + 2 * vpad;

            Label lbl = new Label();
            lbl.Text = text;
            lbl.UseMnemonic = false;
            lbl.AutoSize = false;
            lbl.ForeColor = Theme.Fore;
            lbl.BackColor = Color.Transparent;
            lbl.SetBounds(pad, pad, contentW, ts.Height + Theme.S(4));

            ClientSize = new Size(contentW + 2 * pad, pad + lbl.Height + pad + footerH);

            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = footerH;
            footer.BackColor = Theme.Panel;

            Controls.Add(lbl);
            Controls.Add(footer);

            int x = ClientSize.Width - pad - btnsW;
            Button first = null, cancel = null;
            for (int i = 0; i < buttons.Length; i++)
            {
                int idx = i;
                Button b = Theme.Btn(buttons[i], x + i * (bw + gap), vpad, bw, bh);
                b.Click += delegate { Result = idx; Close(); };
                footer.Controls.Add(b);
                if (i == 0) first = b;
                if (i == cancelIndex) cancel = b;
            }
            AcceptButton = first;
            CancelButton = cancel;
        }
    }

    // ---------------------------------------------------------- find / replace

    internal class FindForm : DarkForm
    {
        readonly MainForm main;
        readonly bool replace;
        DarkTextBox tbWhat, tbWith;
        DarkToggle cbCase, cbWrap, rbUp, rbDown;
        Button btnNext, btnRep, btnAll, btnCancel;

        public bool IsReplace { get { return replace; } }

        public FindForm(MainForm main, bool replace)
        {
            this.main = main;
            this.replace = replace;
            MakeDialog();
            StartPosition = FormStartPosition.Manual;
            Text = replace ? L.T("Değiştir") : L.T("Bul");
            ClientSize = new Size(440, replace ? 156 : 128);

            Controls.Add(Theme.Lbl(L.T("&Aranan:"), 14, 19));
            tbWhat = new DarkTextBox();
            tbWhat.SetBounds(100, 14, 200, 26);
            Controls.Add(tbWhat);

            int cbY = 60;
            if (replace)
            {
                Controls.Add(Theme.Lbl(L.T("Ye&rine:"), 14, 53));
                tbWith = new DarkTextBox();
                tbWith.SetBounds(100, 48, 200, 26);
                Controls.Add(tbWith);
                cbY = 90;
            }

            cbCase = new DarkToggle(L.T("&Büyük/küçük harf"), false);
            cbCase.SetBounds(14, cbY, 150, 22);
            cbWrap = new DarkToggle(L.T("Ba&şa dön"), false);
            cbWrap.SetBounds(14, cbY + 26, 150, 22);
            Controls.Add(cbCase);
            Controls.Add(cbWrap);

            if (!replace)
            {
                DarkGroup grp = new DarkGroup(L.T("Yön"));
                grp.SetBounds(166, 52, 134, 58);
                rbUp = new DarkToggle(L.T("&Yukarı"), true);
                rbUp.SetBounds(10, 24, 58, 22);
                rbDown = new DarkToggle(L.T("Aşa&ğı"), true);
                rbDown.SetBounds(70, 24, 60, 22);
                grp.Controls.Add(rbUp);
                grp.Controls.Add(rbDown);
                Controls.Add(grp);
                rbUp.Checked = FindState.Up;
                rbDown.Checked = !FindState.Up;
            }

            btnNext = Theme.Btn(L.T("&Sonrakini Bul"), 308, 13, 124, 28);
            Controls.Add(btnNext);
            int y = 47;
            if (replace)
            {
                btnRep = Theme.Btn(L.T("&Değiştir"), 308, y, 124, 28); y += 34;
                btnAll = Theme.Btn(L.T("Tümünü D&eğiştir"), 308, y, 124, 28); y += 34;
                Controls.Add(btnRep);
                Controls.Add(btnAll);
            }
            btnCancel = Theme.Btn(L.T("İptal"), 308, y, 124, 28);
            Controls.Add(btnCancel);

            tbWhat.Text = FindState.What;
            if (replace) tbWith.Text = FindState.With;
            cbCase.Checked = FindState.MatchCase;
            cbWrap.Checked = FindState.Wrap;

            AcceptButton = btnNext;
            CancelButton = btnCancel;
            ActiveControl = tbWhat.Inner;

            btnCancel.Click += delegate { Close(); };
            btnNext.Click += delegate { Sync(); main.FindNext(!replace && FindState.Up, this); };
            if (replace)
            {
                btnRep.Click += delegate { Sync(); main.ReplaceCurrent(this); };
                btnAll.Click += delegate { Sync(); main.ReplaceAll(this); };
            }
            tbWhat.Inner.TextChanged += delegate { UpdateButtons(); };
            UpdateButtons();
        }

        void UpdateButtons()
        {
            bool has = tbWhat.Text.Length > 0;
            btnNext.Enabled = has;
            if (replace) { btnRep.Enabled = has; btnAll.Enabled = has; }
        }

        void Sync()
        {
            FindState.What = tbWhat.Text;
            FindState.MatchCase = cbCase.Checked;
            FindState.Wrap = cbWrap.Checked;
            if (replace) FindState.With = tbWith.Text;
            else FindState.Up = rbUp.Checked;
        }

        public void Prepare(string prefill)
        {
            if (!string.IsNullOrEmpty(prefill)) tbWhat.Text = prefill;
            tbWhat.Inner.SelectAll();
            tbWhat.Inner.Focus();
        }
    }

    // ------------------------------------------------------------------ go to

    internal class GoToForm : DarkForm
    {
        readonly MainForm main;
        readonly DarkTextBox tb;

        public GoToForm(MainForm main, int currentLine)
        {
            this.main = main;
            MakeDialog();
            Text = L.T("Satıra Git");
            ClientSize = new Size(300, 120);

            Controls.Add(Theme.Lbl(L.T("&Satır numarası:"), 14, 14));
            tb = new DarkTextBox();
            tb.SetBounds(14, 36, 272, 26);
            tb.Text = currentLine.ToString(CultureInfo.InvariantCulture);
            tb.Inner.KeyPress += delegate (object s, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            Controls.Add(tb);

            Button ok = Theme.Btn(L.T("&Git"), 106, 78, 88, 28);
            Button cancel = Theme.Btn(L.T("İptal"), 198, 78, 88, 28);
            ok.FlatAppearance.BorderColor = Theme.Accent;
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;
            ActiveControl = tb.Inner;

            ok.Click += delegate
            {
                int n;
                if (!int.TryParse(tb.Text, out n)) n = 0;
                if (main.TryGoTo(n, this)) { DialogResult = DialogResult.OK; Close(); }
                else { tb.Inner.Focus(); tb.Inner.SelectAll(); }
            };
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Shown += delegate { tb.Inner.SelectAll(); };
        }
    }

    // ------------------------------------------------------------------ about

    internal class AboutForm : DarkForm
    {
        public AboutForm()
        {
            MakeDialog();
            Text = L.T("Not Defteri Hakkında");
            ClientSize = new Size(420, 210);

            Label title = Theme.Lbl("Not Defteri", 22, 22);
            title.Font = new Font("Segoe UI Semibold", 15f);
            Controls.Add(title);
            Controls.Add(Theme.Lbl(L.T("Sürüm ") + Program.Version + L.T("  -  Windows 10 uyumlu"), 24, 62));

            Label info = Theme.Lbl(L.T("Windows 10 Not Defteri'nin koyu temalı, özellik özelliğine yeniden yazılmış hali:\r\naynı menüler, kısayollar, durum çubuğu, kodlamalar, satır sonları,\r\nbul/değiştir, sayfa yapısı ve yazdırma."), 24, 92);
            info.ForeColor = Color.FromArgb(200, 200, 200);
            Controls.Add(info);

            Label legal = Theme.Lbl(L.T("PolyForm Noncommercial 1.0.0 lisansı. Bağımsız açık kaynak proje; Microsoft Corporation ile\r\nbağlantısı yoktur ve onun tarafından desteklenmez."), 24, 148);
            legal.ForeColor = Theme.Dim;
            Controls.Add(legal);

            Button ok = Theme.Btn(L.T("Tamam"), 320, 172, 80, 28);
            ok.DialogResult = DialogResult.OK;
            Controls.Add(ok);
            AcceptButton = ok;
            CancelButton = ok;
        }
    }

    // ------------------------------------------------------------- page setup

    internal class PageSetupForm : DarkForm
    {
        readonly bool metric = RegionInfo.CurrentRegion.IsMetric;
        DarkDropdown ddPaper;
        DarkToggle rbPortrait, rbLandscape;
        DarkTextBox tbL, tbR, tbT, tbB, tbHeader, tbFooter;

        public PageSetupForm()
        {
            MakeDialog();
            Text = L.T("Sayfa Yapısı");
            ClientSize = new Size(470, 336);

            List<string> papers = new List<string>();
            string defPaper = null;
            try
            {
                PrinterSettings ps = new PrinterSettings();
                foreach (PaperSize p in ps.PaperSizes) papers.Add(p.PaperName);
                defPaper = ps.DefaultPageSettings.PaperSize.PaperName;
            }
            catch { }
            if (papers.Count == 0) { papers.Add("Letter"); papers.Add("A4"); papers.Add("Legal"); }

            Controls.Add(Theme.Lbl(L.T("&Boyut:"), 16, 20));
            ddPaper = new DarkDropdown();
            ddPaper.SetBounds(100, 14, 354, 28);
            ddPaper.Items.AddRange(papers);
            int si = papers.IndexOf(Settings.PaperName);
            if (si < 0 && defPaper != null) si = papers.IndexOf(defPaper);
            ddPaper.SelectedIndex = si < 0 ? 0 : si;
            Controls.Add(ddPaper);

            DarkGroup orient = new DarkGroup(L.T("Yön"));
            orient.SetBounds(16, 54, 190, 62);
            rbPortrait = new DarkToggle(L.T("&Dikey"), true);
            rbPortrait.SetBounds(12, 28, 80, 22);
            rbLandscape = new DarkToggle(L.T("&Yatay"), true);
            rbLandscape.SetBounds(96, 28, 88, 22);
            orient.Controls.Add(rbPortrait);
            orient.Controls.Add(rbLandscape);
            Controls.Add(orient);
            rbPortrait.Checked = !Settings.Landscape;
            rbLandscape.Checked = Settings.Landscape;

            DarkGroup margins = new DarkGroup(metric ? L.T("Kenar boşlukları (milimetre)") : L.T("Kenar boşlukları (inç)"));
            margins.SetBounds(220, 54, 234, 108);
            margins.Controls.Add(Theme.Lbl(L.T("&Sol:"), 12, 30));
            tbL = Field(margins, 58, 25);
            margins.Controls.Add(Theme.Lbl(L.T("Sa&ğ:"), 122, 30));
            tbR = Field(margins, 166, 25);
            margins.Controls.Add(Theme.Lbl(L.T("&Üst:"), 12, 66));
            tbT = Field(margins, 58, 61);
            margins.Controls.Add(Theme.Lbl(L.T("&Alt:"), 122, 66));
            tbB = Field(margins, 166, 61);
            Controls.Add(margins);
            tbL.Text = Fmt(Settings.MarginL);
            tbR.Text = Fmt(Settings.MarginR);
            tbT.Text = Fmt(Settings.MarginT);
            tbB.Text = Fmt(Settings.MarginB);

            Controls.Add(Theme.Lbl(L.T("Üstbil&gi:"), 16, 184));
            tbHeader = new DarkTextBox();
            tbHeader.SetBounds(100, 178, 354, 26);
            tbHeader.Text = Settings.Header;
            Controls.Add(tbHeader);

            Controls.Add(Theme.Lbl(L.T("Altbi&lgi:"), 16, 220));
            tbFooter = new DarkTextBox();
            tbFooter.SetBounds(100, 214, 354, 26);
            tbFooter.Text = Settings.Footer;
            Controls.Add(tbFooter);

            Label hint = Theme.Lbl("", 16, 252);
            hint.UseMnemonic = false;
            hint.Text = L.T("Kodlar:  &f dosya adı   &d tarih   &t saat   &p sayfa   &l &c &r hizalama");
            hint.ForeColor = Theme.Dim;
            Controls.Add(hint);

            Button ok = Theme.Btn(L.T("Tamam"), 280, 292, 84, 28);
            ok.FlatAppearance.BorderColor = Theme.Accent;
            Button cancel = Theme.Btn(L.T("İptal"), 370, 292, 84, 28);
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;
            ok.Click += delegate { if (Apply()) { DialogResult = DialogResult.OK; Close(); } };
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
        }

        DarkTextBox Field(Control parent, int x, int y)
        {
            DarkTextBox t = new DarkTextBox();
            t.SetBounds(x, y, 56, 26);
            parent.Controls.Add(t);
            return t;
        }

        string Fmt(int thousandths)
        {
            double v = metric ? thousandths * 25.4 / 1000.0 : thousandths / 1000.0;
            return v.ToString(metric ? "0.#" : "0.###", CultureInfo.CurrentCulture);
        }

        bool Parse(string s, out int thousandths)
        {
            double v;
            thousandths = 0;
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out v) || v < 0) return false;
            thousandths = (int)Math.Round(metric ? v / 25.4 * 1000.0 : v * 1000.0);
            return true;
        }

        bool Apply()
        {
            int l, r, t, b;
            if (!Parse(tbL.Text, out l) || !Parse(tbR.Text, out r) || !Parse(tbT.Text, out t) || !Parse(tbB.Text, out b))
            {
                DarkMsg.Show(this, L.T("Lütfen geçerli kenar boşluğu değerleri girin."), L.T("Sayfa Yapısı"), 0, L.T("Tamam"));
                return false;
            }
            Settings.MarginL = l; Settings.MarginR = r; Settings.MarginT = t; Settings.MarginB = b;
            Settings.Header = tbHeader.Text;
            Settings.Footer = tbFooter.Text;
            Settings.Landscape = rbLandscape.Checked;
            if (ddPaper.SelectedIndex >= 0) Settings.PaperName = ddPaper.Items[ddPaper.SelectedIndex];
            return true;
        }
    }
}
