using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace NotDefteri
{
    /// <summary>Prints plain text with Notepad's header/footer codes (&amp;f &amp;d &amp;t &amp;p &amp;l &amp;c &amp;r).</summary>
    internal class TextPrinter
    {
        readonly string text;
        readonly Font font;
        readonly string docName;
        int pos, page;

        TextPrinter(string text, Font font, string docName)
        {
            this.text = text ?? "";
            this.font = font;
            this.docName = docName;
        }

        /// <param name="printer">printer name, or null for the default printer</param>
        public static void Print(IWin32Window owner, string full, string selection, string docName,
                                 Font font, bool showDialog, string printer)
        {
            PrintDocument doc = new PrintDocument();
            doc.DocumentName = docName;
            if (!string.IsNullOrEmpty(printer))
            {
                try { doc.PrinterSettings.PrinterName = printer; } catch { }
            }
            if (!doc.PrinterSettings.IsValid)
            {
                DarkMsg.Show(owner, L.T("Yüklü yazıcı yok."), L.T("Not Defteri"), 0, L.T("Tamam"));
                return;
            }

            doc.DefaultPageSettings.Landscape = Settings.Landscape;
            doc.DefaultPageSettings.Margins = new Margins(Settings.MarginL / 10, Settings.MarginR / 10,
                                                          Settings.MarginT / 10, Settings.MarginB / 10);
            if (!string.IsNullOrEmpty(Settings.PaperName))
            {
                foreach (PaperSize ps in doc.PrinterSettings.PaperSizes)
                {
                    if (ps.PaperName == Settings.PaperName) { doc.DefaultPageSettings.PaperSize = ps; break; }
                }
            }

            string text = full;
            if (showDialog)
            {
                using (PrintDialog dlg = new PrintDialog())
                {
                    dlg.Document = doc;
                    dlg.UseEXDialog = true;
                    dlg.AllowSomePages = true;
                    dlg.AllowSelection = !string.IsNullOrEmpty(selection);
                    if (dlg.ShowDialog(owner) != DialogResult.OK) return;
                    if (doc.PrinterSettings.PrintRange == PrintRange.Selection) text = selection;
                }
            }

            TextPrinter tp = new TextPrinter(text, font, docName);
            doc.PrintPage += tp.OnPrintPage;
            try { doc.Print(); }
            catch (Exception ex)
            {
                DarkMsg.Show(owner, string.Format(L.T("{0} yazdırılamıyor."), docName) + "\r\n\r\n" + ex.Message, L.T("Not Defteri"), 0, L.T("Tamam"));
            }
        }

        void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            PrinterSettings ps = ((PrintDocument)sender).PrinterSettings;
            RectangleF area = e.MarginBounds;
            int from = 1, to = int.MaxValue;
            if (ps.PrintRange == PrintRange.SomePages) { from = ps.FromPage; to = ps.ToPage; }

            using (StringFormat fmt = new StringFormat(StringFormat.GenericTypographic))
            {
                fmt.FormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.MeasureTrailingSpaces;
                fmt.Trimming = StringTrimming.Word;
                float tab = g.MeasureString("00000000", font, 100000, StringFormat.GenericTypographic).Width;
                fmt.SetTabStops(0f, new float[] { tab });

                while (true)
                {
                    page++;
                    string chunk = text.Substring(pos, Math.Min(40000, text.Length - pos));
                    int chars, lines;
                    g.MeasureString(chunk, font, new SizeF(area.Width, area.Height), fmt, out chars, out lines);
                    if (chars <= 0) chars = Math.Min(1, chunk.Length);

                    bool draw = page >= from && page <= to;
                    if (draw)
                    {
                        g.DrawString(chunk.Substring(0, chars), font, Brushes.Black, area, fmt);
                        float fh = font.GetHeight(g);
                        DrawHF(g, Settings.Header, Math.Max(0f, area.Top - fh * 1.6f), area);
                        DrawHF(g, Settings.Footer, area.Bottom + fh * 0.6f, area);
                    }
                    pos += chars;
                    bool more = pos < text.Length;
                    if (draw || !more)
                    {
                        e.HasMorePages = more && page < to;
                        return;
                    }
                }
            }
        }

        void DrawHF(Graphics g, string tpl, float y, RectangleF area)
        {
            if (string.IsNullOrEmpty(tpl)) return;
            string[] p = Expand(tpl);
            using (StringFormat f = new StringFormat(StringFormat.GenericTypographic))
            {
                f.FormatFlags = StringFormatFlags.NoWrap;
                RectangleF r = new RectangleF(area.Left, y, area.Width, font.GetHeight(g) * 1.2f);
                f.Alignment = StringAlignment.Near;
                if (p[0].Length > 0) g.DrawString(p[0], font, Brushes.Black, r, f);
                f.Alignment = StringAlignment.Center;
                if (p[1].Length > 0) g.DrawString(p[1], font, Brushes.Black, r, f);
                f.Alignment = StringAlignment.Far;
                if (p[2].Length > 0) g.DrawString(p[2], font, Brushes.Black, r, f);
            }
        }

        string[] Expand(string tpl)
        {
            StringBuilder[] sb = { new StringBuilder(), new StringBuilder(), new StringBuilder() };
            int align = 1;   // like Notepad: centered unless &l / &r
            for (int i = 0; i < tpl.Length; i++)
            {
                char c = tpl[i];
                if (c != '&' || i + 1 >= tpl.Length) { sb[align].Append(c); continue; }
                char n = char.ToLowerInvariant(tpl[++i]);
                switch (n)
                {
                    case 'l': align = 0; break;
                    case 'c': align = 1; break;
                    case 'r': align = 2; break;
                    case 'f': sb[align].Append(docName); break;
                    case 'p': sb[align].Append(page); break;
                    case 'd': sb[align].Append(DateTime.Now.ToShortDateString()); break;
                    case 't': sb[align].Append(DateTime.Now.ToShortTimeString()); break;
                    case '&': sb[align].Append('&'); break;
                    default: sb[align].Append('&').Append(tpl[i]); break;
                }
            }
            return new string[] { sb[0].ToString(), sb[1].ToString(), sb[2].ToString() };
        }
    }
}
