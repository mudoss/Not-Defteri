using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NotDefteri
{
    internal static class FindState
    {
        public static string What = "";
        public static string With = "";
        public static bool MatchCase;
        public static bool Wrap = true;
        public static bool Up;
    }

    internal class MainForm : DarkForm
    {
        EditorBox tb;
        MenuStrip menu;
        StatusStrip status;
        ToolStripStatusLabel lblPos, lblZoom, lblEol, lblEnc;
        ContextMenuStrip ctx;
        Timer timer;
        FindForm finder;

        ToolStripMenuItem miUndo, miCut, miCopy, miPaste, miDelete, miBing, miGoTo, miSelAll, miWrap, miStatus;
        ToolStripMenuItem cUndo, cCut, cCopy, cPaste, cDelete, cSelAll, cRtl;

        readonly string startPath;
        string filePath;
        Enc encoding = Enc.Utf8;
        Eol eol = Eol.CRLF;
        int zoom = 100;
        Font baseFont, shownFont;
        int lastSelS = -1, lastSelE = -1;
        bool posDirty = true;

        public MainForm(string openPath)
        {
            AutoScaleMode = AutoScaleMode.None;
            startPath = openPath;
            Text = L.T("Adsız - Not Defteri");
            baseFont = Settings.MakeFont();
            BuildUi();
            ApplyFont();
            ApplyPlacement();
            Shown += delegate
            {
                tb.Focus();
                UpdateStatusLabels();
                if (startPath != null) OpenFromCommandLine(startPath);
            };
        }

        // ================================================================ UI

        static ToolStripMenuItem Item(string text, Keys keys, EventHandler click)
        {
            ToolStripMenuItem mi = new ToolStripMenuItem(text);
            if (keys != Keys.None) mi.ShortcutKeys = keys;
            if (click != null) mi.Click += click;
            return mi;
        }

        static ToolStripMenuItem ItemD(string text, string display, EventHandler click)
        {
            ToolStripMenuItem mi = new ToolStripMenuItem(text);
            mi.ShortcutKeyDisplayString = display;
            mi.Click += click;
            return mi;
        }

        static void Set(ToolStripMenuItem a, ToolStripMenuItem b, bool v)
        {
            if (a != null) a.Enabled = v;
            if (b != null) b.Enabled = v;
        }

        ToolStripStatusLabel StatusLabel(int w)
        {
            ToolStripStatusLabel l = new ToolStripStatusLabel();
            l.AutoSize = false;
            l.Width = Theme.S(w);
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.BorderSides = ToolStripStatusLabelBorderSides.Left;
            l.BorderStyle = Border3DStyle.Flat;
            l.ForeColor = Theme.Fore;
            l.Padding = new Padding(Theme.S(6), 0, 0, 0);
            return l;
        }

        void BuildUi()
        {
            // ---- editor
            tb = new EditorBox();
            tb.Dock = DockStyle.Fill;
            tb.Multiline = true;
            tb.BorderStyle = BorderStyle.None;
            tb.AcceptsReturn = true;
            tb.AcceptsTab = true;
            tb.HideSelection = false;
            tb.MaxLength = int.MaxValue;
            tb.BackColor = Theme.Back;
            tb.ForeColor = Theme.Fore;
            tb.WordWrap = Settings.Wrap;
            tb.ScrollBars = Settings.Wrap ? ScrollBars.Vertical : ScrollBars.Both;
            tb.AllowDrop = true;
            tb.TextChanged += delegate { posDirty = true; UpdateTitle(); };
            tb.ZoomRequested += delegate (int n) { SetZoom(zoom + 10 * n); };
            tb.DragEnter += OnDragEnter;
            tb.DragDrop += OnDragDrop;
            AllowDrop = true;
            DragEnter += OnDragEnter;
            DragDrop += OnDragDrop;

            // ---- File
            ToolStripMenuItem file = new ToolStripMenuItem(L.T("&Dosya"));
            file.DropDownItems.AddRange(new ToolStripItem[] {
                Item(L.T("&Yeni"), Keys.Control | Keys.N, delegate { NewDocument(); }),
                Item(L.T("Yeni Pen&cere"), Keys.Control | Keys.Shift | Keys.N, delegate { NewWindow(); }),
                Item(L.T("&Aç..."), Keys.Control | Keys.O, delegate { OpenDialog(); }),
                Item(L.T("&Kaydet"), Keys.Control | Keys.S, delegate { SaveFile(false); }),
                Item(L.T("&Farklı Kaydet..."), Keys.Control | Keys.Shift | Keys.S, delegate { SaveFile(true); }),
                new ToolStripSeparator(),
                Item(L.T("Sayfa Ya&pısı..."), Keys.None, delegate { PageSetup(); }),
                Item(L.T("Ya&zdır..."), Keys.Control | Keys.P, delegate { PrintCmd(); }),
                new ToolStripSeparator(),
                Item(L.T("&Çıkış"), Keys.None, delegate { Close(); })
            });

            // ---- Edit
            miUndo = ItemD(L.T("Geri &Al"), "Ctrl+Z", delegate { tb.Undo(); });
            miCut = ItemD(L.T("&Kes"), "Ctrl+X", delegate { tb.Cut(); });
            miCopy = ItemD(L.T("Ko&pyala"), "Ctrl+C", delegate { tb.Copy(); });
            miPaste = ItemD(L.T("&Yapıştır"), "Ctrl+V", delegate { tb.Paste(); });
            miDelete = ItemD(L.T("S&il"), "Del", delegate { DeleteSel(); });
            miBing = Item(L.T("&Bing ile Ara..."), Keys.Control | Keys.E, delegate { SearchBing(); });
            miGoTo = Item(L.T("&Git..."), Keys.Control | Keys.G, delegate { GoTo(); });
            miSelAll = ItemD(L.T("&Tümünü Seç"), "Ctrl+A", delegate { tb.SelectAll(); });
            miGoTo.Enabled = !Settings.Wrap;

            ToolStripMenuItem edit = new ToolStripMenuItem(L.T("D&üzen"));
            edit.DropDownItems.AddRange(new ToolStripItem[] {
                miUndo,
                new ToolStripSeparator(),
                miCut, miCopy, miPaste, miDelete,
                new ToolStripSeparator(),
                miBing,
                Item(L.T("B&ul..."), Keys.Control | Keys.F, delegate { ShowFind(false); }),
                Item(L.T("&Sonrakini Bul"), Keys.F3, delegate { FindNextCmd(false); }),
                Item(L.T("Ö&ncekini Bul"), Keys.Shift | Keys.F3, delegate { FindNextCmd(true); }),
                Item(L.T("&Değiştir..."), Keys.Control | Keys.H, delegate { ShowFind(true); }),
                miGoTo,
                new ToolStripSeparator(),
                miSelAll,
                Item(L.T("Saat/Ta&rih"), Keys.F5, delegate { InsertTimeDate(); })
            });
            edit.DropDownOpening += delegate { UpdateEditState(); };

            // ---- Format
            miWrap = Item(L.T("&Sözcük Kaydır"), Keys.None, delegate { ToggleWrap(); });
            miWrap.Checked = Settings.Wrap;
            ToolStripMenuItem format = new ToolStripMenuItem(L.T("B&içim"));
            format.DropDownItems.AddRange(new ToolStripItem[] {
                miWrap,
                Item(L.T("&Yazı Tipi..."), Keys.None, delegate { ChooseFont(); })
            });

            // ---- View
            ToolStripMenuItem zIn = Item(L.T("Yakın&laştır"), Keys.Control | Keys.Oemplus, delegate { SetZoom(zoom + 10); });
            zIn.ShortcutKeyDisplayString = L.T("Ctrl+Artı");
            ToolStripMenuItem zOut = Item(L.T("&Uzaklaştır"), Keys.Control | Keys.OemMinus, delegate { SetZoom(zoom - 10); });
            zOut.ShortcutKeyDisplayString = L.T("Ctrl+Eksi");
            ToolStripMenuItem zRst = Item(L.T("&Varsayılan Yakınlaştırmayı Geri Yükle"), Keys.Control | Keys.D0, delegate { SetZoom(100); });
            ToolStripMenuItem zoomMenu = new ToolStripMenuItem(L.T("&Yakınlaştır"));
            zoomMenu.DropDownItems.AddRange(new ToolStripItem[] { zIn, zOut, zRst });
            miStatus = Item(L.T("&Durum Çubuğu"), Keys.None, delegate { ToggleStatus(); });
            miStatus.Checked = Settings.StatusBar;
            ToolStripMenuItem view = new ToolStripMenuItem(L.T("&Görünüm"));
            view.DropDownItems.AddRange(new ToolStripItem[] { zoomMenu, miStatus });

            // ---- Help
            ToolStripMenuItem help = new ToolStripMenuItem(L.T("&Yardım"));
            help.DropDownItems.AddRange(new ToolStripItem[] {
                Item(L.T("&Yardımı Görüntüle"), Keys.None, delegate { ViewHelp(); }),
                new ToolStripSeparator(),
                Item(L.T("&Not Defteri Hakkında"), Keys.None, delegate { using (AboutForm f = new AboutForm()) f.ShowDialog(this); })
            });

            menu = new MenuStrip();
            menu.Font = Theme.UI;
            menu.BackColor = Theme.Panel;
            menu.ForeColor = Theme.Fore;
            menu.GripStyle = ToolStripGripStyle.Hidden;
            menu.Items.AddRange(new ToolStripItem[] { file, edit, format, view, help });

            // ---- context menu of the text area
            cUndo = Item(L.T("Geri &Al"), Keys.None, delegate { tb.Undo(); });
            cCut = Item(L.T("&Kes"), Keys.None, delegate { tb.Cut(); });
            cCopy = Item(L.T("Ko&pyala"), Keys.None, delegate { tb.Copy(); });
            cPaste = Item(L.T("&Yapıştır"), Keys.None, delegate { tb.Paste(); });
            cDelete = Item(L.T("S&il"), Keys.None, delegate { DeleteSel(); });
            cSelAll = Item(L.T("&Tümünü Seç"), Keys.None, delegate { tb.SelectAll(); });
            cRtl = Item(L.T("&Sağdan sola okuma sırası"), Keys.None, delegate
            {
                tb.RightToLeft = tb.RightToLeft == RightToLeft.Yes ? RightToLeft.No : RightToLeft.Yes;
            });
            ToolStripMenuItem uni = new ToolStripMenuItem(L.T("Unicode denetim karakteri &ekle"));
            string[][] ucc = new string[][] {
                new string[] { "LRM Left-to-right mark", "\u200E" },
                new string[] { "RLM Right-to-left mark", "\u200F" },
                new string[] { "ZWJ Zero width joiner", "\u200D" },
                new string[] { "ZWNJ Zero width non-joiner", "\u200C" },
                new string[] { "LRE Start of left-to-right embedding", "\u202A" },
                new string[] { "RLE Start of right-to-left embedding", "\u202B" },
                new string[] { "LRO Start of left-to-right override", "\u202D" },
                new string[] { "RLO Start of right-to-left override", "\u202E" },
                new string[] { "PDF Pop directional formatting", "\u202C" },
                new string[] { "NADS National digit shapes substitution", "\u206E" },
                new string[] { "NODS Nominal digit shapes substitution", "\u206F" },
                new string[] { "ASS Activate symmetric swapping", "\u206B" },
                new string[] { "ISS Inhibit symmetric swapping", "\u206A" },
                new string[] { "AAFS Activate Arabic form shaping", "\u206D" },
                new string[] { "IAFS Inhibit Arabic form shaping", "\u206C" },
                new string[] { "RS Record Separator (Block separator)", "\u001E" },
                new string[] { "US Unit Separator (Segment separator)", "\u001F" }
            };
            foreach (string[] u in ucc)
            {
                string ch = u[1];
                uni.DropDownItems.Add(Item(u[0], Keys.None, delegate { tb.ReplaceSel(ch); }));
            }
            ctx = new ContextMenuStrip();
            ctx.Font = Theme.UI;
            ctx.Items.AddRange(new ToolStripItem[] {
                cUndo, new ToolStripSeparator(),
                cCut, cCopy, cPaste, cDelete, new ToolStripSeparator(),
                cSelAll, new ToolStripSeparator(),
                cRtl, uni
            });
            ctx.Opening += delegate
            {
                UpdateEditState();
                cRtl.Checked = tb.RightToLeft == RightToLeft.Yes;
            };
            tb.ContextMenuStrip = ctx;

            // ---- status bar
            status = new StatusStrip();
            status.Font = Theme.UI;
            status.SizingGrip = false;
            status.BackColor = Theme.Panel;
            status.ForeColor = Theme.Fore;
            status.Visible = Settings.StatusBar;
            ToolStripStatusLabel spring = new ToolStripStatusLabel();
            spring.Spring = true;
            lblPos = StatusLabel(175);
            lblZoom = StatusLabel(62);
            lblEol = StatusLabel(132);
            lblEnc = StatusLabel(128);
            lblEol.Click += delegate { ShowEolMenu(); };
            lblEnc.Click += delegate { ShowEncMenu(); };
            status.Items.AddRange(new ToolStripItem[] { spring, lblPos, lblZoom, lblEol, lblEnc });

            Controls.Add(tb);
            Controls.Add(status);
            Controls.Add(menu);
            MainMenuStrip = menu;

            timer = new Timer();
            timer.Interval = 80;
            timer.Tick += delegate { OnTick(); };
            timer.Start();
        }

        void ApplyPlacement()
        {
            bool ok = Settings.W >= 200 && Settings.H >= 150;
            Rectangle r = new Rectangle(Settings.X, Settings.Y, Settings.W, Settings.H);
            if (ok)
            {
                ok = false;
                foreach (Screen sc in Screen.AllScreens)
                {
                    Rectangle inter = Rectangle.Intersect(sc.WorkingArea, r);
                    if (inter.Width >= 100 && inter.Height >= 50) ok = true;
                }
            }
            if (ok) { StartPosition = FormStartPosition.Manual; Bounds = r; }
            else { StartPosition = FormStartPosition.CenterScreen; Size = new Size(Theme.S(1000), Theme.S(640)); }
            if (Settings.Maximized) WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(Theme.S(320), Theme.S(220));
        }

        // ============================================================ state

        void UpdateTitle()
        {
            string n = filePath == null ? L.T("Adsız") : Path.GetFileName(filePath);
            Text = (tb.Modified ? "*" : "") + n + L.T(" - Not Defteri");
        }

        void UpdateStatusLabels()
        {
            lblZoom.Text = zoom + "%";
            lblEol.Text = DocIO.Name(eol);
            lblEnc.Text = DocIO.Name(encoding);
        }

        int CurrentLine()
        {
            int end = tb.SelectionStart + tb.SelectionLength;
            return (int)Native.SendMessage(tb.Handle, Native.EM_LINEFROMCHAR, (IntPtr)end, IntPtr.Zero) + 1;
        }

        void UpdatePos(int end)
        {
            int line, col;
            if (!tb.WordWrap)
            {
                int l0 = (int)Native.SendMessage(tb.Handle, Native.EM_LINEFROMCHAR, (IntPtr)end, IntPtr.Zero);
                int ls = (int)Native.SendMessage(tb.Handle, Native.EM_LINEINDEX, (IntPtr)l0, IntPtr.Zero);
                line = l0 + 1;
                col = end - ls + 1;
            }
            else
            {
                // logical lines: count line breaks up to the caret
                string t = tb.Text;
                int lim = Math.Min(end, t.Length), n = 1, lastNl = -1;
                for (int i = 0; i < lim; i++) if (t[i] == '\n') { n++; lastNl = i; }
                line = n;
                col = end - lastNl;
            }
            lblPos.Text = L.T("Sat ") + line + L.T(", Süt ") + col;
        }

        void OnTick()
        {
            int s = tb.SelectionStart;
            int e = s + tb.SelectionLength;
            if (!posDirty && s == lastSelS && e == lastSelE) return;
            lastSelS = s; lastSelE = e; posDirty = false;
            miBing.Enabled = e > s;
            if (status.Visible) UpdatePos(e);
        }

        void UpdateEditState()
        {
            bool sel = tb.SelectionLength > 0;
            bool paste = false;
            try { paste = Clipboard.ContainsText(); } catch { }
            Set(miUndo, cUndo, tb.CanUndo);
            Set(miCut, cCut, sel);
            Set(miCopy, cCopy, sel);
            Set(miDelete, cDelete, sel);
            Set(miPaste, cPaste, paste);
            Set(miSelAll, cSelAll, tb.TextLength > 0);
            miBing.Enabled = sel;
            miGoTo.Enabled = !tb.WordWrap;
        }

        void ApplyFont()
        {
            float size = Math.Max(1f, baseFont.SizeInPoints * zoom / 100f);
            Font f = new Font(baseFont.FontFamily, size, baseFont.Style, GraphicsUnit.Point);
            Font old = shownFont;
            shownFont = f;
            tb.Font = f;
            if (old != null) old.Dispose();
            if (lblZoom != null) lblZoom.Text = zoom + "%";
        }

        void SetZoom(int z)
        {
            z = Math.Max(10, Math.Min(500, z));
            if (z == zoom) return;
            zoom = z;
            ApplyFont();
        }

        // ============================================================ file

        bool ConfirmSave()
        {
            if (!tb.Modified) return true;
            string name = filePath != null ? filePath : L.T("Adsız");
            int r = DarkMsg.Show(this, L.T("Değişiklikleri ") + name + L.T(" dosyasına kaydetmek istiyor musunuz?"), L.T("Not Defteri"), 2,
                                 L.T("&Kaydet"), L.T("Kay&detme"), L.T("İptal"));
            if (r == 0) return SaveFile(false);
            return r == 1;
        }

        void SetText(string text)
        {
            tb.Text = text;
            tb.ClearUndo();
            tb.Select(0, 0);
            tb.Modified = false;
            posDirty = true;
        }

        void NewDocument()
        {
            if (!ConfirmSave()) return;
            SetText("");
            filePath = null;
            encoding = Enc.Utf8;
            eol = Eol.CRLF;
            UpdateTitle();
            UpdateStatusLabels();
        }

        void NewWindow()
        {
            try { Process.Start(Application.ExecutablePath); } catch { }
        }

        void OpenDialog()
        {
            if (!ConfirmSave()) return;
            int idx = 0;
            string p;
            if (!FileDlg.ShowOpen(this, ref idx, out p)) return;
            LoadFile(p, idx == 0, idx == 0 ? Enc.Utf8 : (Enc)(idx - 1));
        }

        void OpenFromCommandLine(string arg)
        {
            string p = arg;
            try { p = Path.GetFullPath(arg); } catch { }
            if (Directory.Exists(p)) return;
            if (!File.Exists(p))
            {
                if (!Path.HasExtension(p) && File.Exists(p + ".txt")) { p += ".txt"; }
                else
                {
                    int r = DarkMsg.Show(this, string.Format(L.T("{0} dosyası bulunamadı.\r\n\r\nYeni bir dosya oluşturmak istiyor musunuz?"), p),
                                         L.T("Not Defteri"), 2, L.T("&Evet"), L.T("&Hayır"), L.T("İptal"));
                    if (r == 2) { Close(); return; }
                    if (r == 0)
                    {
                        try
                        {
                            File.WriteAllBytes(p, new byte[0]);
                            filePath = p;
                            UpdateTitle();
                        }
                        catch (Exception ex)
                        {
                            DarkMsg.Show(this, string.Format(L.T("{0} oluşturulamadı."), p) + "\r\n\r\n" + ex.Message, L.T("Not Defteri"), 0, L.T("Tamam"));
                        }
                    }
                    return;
                }
            }
            LoadFile(p, true, Enc.Utf8);
        }

        void LoadFile(string path, bool auto, Enc forced)
        {
            string text;
            Enc enc;
            Eol e;
            try { text = DocIO.Load(path, auto, forced, out enc, out e); }
            catch (Exception ex)
            {
                DarkMsg.Show(this, string.Format(L.T("{0} açılamıyor."), path) + "\r\n\r\n" + ex.Message, L.T("Not Defteri"), 0, L.T("Tamam"));
                return;
            }
            SetText(text);
            filePath = path;
            encoding = enc;
            eol = e;

            // ".LOG" on the first line: append the current time/date at the end
            if (text.StartsWith(".LOG", StringComparison.Ordinal) &&
                (text.Length == 4 || text[4] == '\r' || text[4] == '\n'))
            {
                DateTime n = DateTime.Now;
                tb.Select(tb.TextLength, 0);
                tb.ReplaceSel((text.EndsWith("\n") ? "" : "\r\n") + n.ToString("t") + " " + n.ToString("d") + "\r\n");
                tb.ScrollToCaret();
            }
            UpdateTitle();
            UpdateStatusLabels();
        }

        bool SaveFile(bool saveAs)
        {
            string path = filePath;
            Enc enc = encoding;
            if (path == null || saveAs)
            {
                int idx = (int)enc;
                string chosen;
                if (!FileDlg.ShowSave(this, path, ref idx, out chosen)) return false;
                path = chosen;
                enc = (Enc)Math.Max(0, Math.Min(idx, DocIO.EncNames.Length - 1));
            }

            string text = tb.Text;
            if (enc == Enc.Ansi && !DocIO.CanEncode(DocIO.GetEncoding(enc), text))
            {
                int r = DarkMsg.Show(this,
                    L.T("Bu dosya, ANSI kodlamasıyla kaydederseniz kaybolacak Unicode karakterler içeriyor.\r\n\r\n") +
                    L.T("Unicode bilgilerini korumak için aşağıdaki İptal düğmesine tıklayın ve Kodlama listesinden Unicode seçeneklerinden birini seçin.\r\n\r\nDevam edilsin mi?"),
                    L.T("Not Defteri"), 1, L.T("Tamam"), L.T("İptal"));
                if (r != 0) return false;
            }

            try { DocIO.Save(path, text, enc, eol); }
            catch (Exception ex)
            {
                DarkMsg.Show(this, string.Format(L.T("{0} kaydedilemiyor."), path) + "\r\n\r\n" + ex.Message, L.T("Not Defteri"), 0, L.T("Tamam"));
                return false;
            }
            filePath = path;
            encoding = enc;
            tb.Modified = false;
            UpdateTitle();
            UpdateStatusLabels();
            return true;
        }

        void PageSetup()
        {
            using (PageSetupForm f = new PageSetupForm()) f.ShowDialog(this);
        }

        void PrintCmd()
        {
            string name = filePath != null ? Path.GetFileName(filePath) : L.T("Adsız");
            TextPrinter.Print(this, tb.Text, tb.SelectedText, name, baseFont, true, null);
        }

        // ============================================================ edit

        void DeleteSel()
        {
            if (tb.SelectionLength > 0)
                Native.SendMessage(tb.Handle, Native.WM_CLEAR, IntPtr.Zero, IntPtr.Zero);
        }

        void InsertTimeDate()
        {
            DateTime n = DateTime.Now;
            tb.ReplaceSel(n.ToString("t") + " " + n.ToString("d"));
        }

        void SearchBing()
        {
            string q = tb.SelectedText.Trim();
            if (q.Length == 0) return;
            if (q.Length > 2000) q = q.Substring(0, 2000);
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("https://www.bing.com/search?q=" + Uri.EscapeDataString(q));
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch { }
        }

        void ViewHelp()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("https://www.bing.com/search?q=get+help+with+notepad+in+windows+10");
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch { }
        }

        void ShowFind(bool replace)
        {
            string pre = null;
            if (tb.SelectionLength > 0 && tb.SelectionLength < 256)
            {
                string s = tb.SelectedText;
                if (s.IndexOf('\n') < 0 && s.IndexOf('\r') < 0) pre = s;
            }
            if (finder != null && finder.IsReplace != replace) finder.Close();
            if (finder == null)
            {
                FindForm f = new FindForm(this, replace);
                f.FormClosed += delegate { if (finder == f) finder = null; };
                finder = f;
                f.Location = new Point(Left + Theme.S(90), Top + Theme.S(120));
                f.Show(this);
            }
            else finder.Activate();
            finder.Prepare(pre);
        }

        void FindNextCmd(bool up)
        {
            if (FindState.What.Length == 0) { ShowFind(false); return; }
            FindNext(up, this);
        }

        public bool FindNext(bool up, IWin32Window msgOwner)
        {
            string what = FindState.What;
            if (what.Length == 0) return false;
            string t = tb.Text;
            StringComparison cmp = FindState.MatchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            int idx = -1;
            if (!up)
            {
                int start = Math.Min(tb.SelectionStart + tb.SelectionLength, t.Length);
                idx = t.IndexOf(what, start, cmp);
                if (idx < 0 && FindState.Wrap) idx = t.IndexOf(what, 0, cmp);
            }
            else
            {
                int start = tb.SelectionStart - 1;
                if (start >= 0) idx = t.LastIndexOf(what, start, cmp);
                if (idx < 0 && FindState.Wrap && t.Length > 0) idx = t.LastIndexOf(what, t.Length - 1, cmp);
            }
            if (idx < 0)
            {
                DarkMsg.Show(msgOwner ?? this, string.Format(L.T("\"{0}\" bulunamadı"), what), L.T("Not Defteri"), 0, L.T("Tamam"));
                return false;
            }
            tb.Select(idx, what.Length);
            tb.ScrollToCaret();
            return true;
        }

        public void ReplaceCurrent(IWin32Window owner)
        {
            StringComparison cmp = FindState.MatchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            if (tb.SelectionLength > 0 && string.Equals(tb.SelectedText, FindState.What, cmp))
                tb.ReplaceSel(FindState.With);
            FindNext(false, owner);
        }

        public void ReplaceAll(IWin32Window owner)
        {
            string what = FindState.What;
            if (what.Length == 0) return;
            StringComparison cmp = FindState.MatchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            string t = tb.Text;
            StringBuilder sb = new StringBuilder(t.Length);
            int i = 0, count = 0;
            while (true)
            {
                int j = t.IndexOf(what, i, cmp);
                if (j < 0) break;
                sb.Append(t, i, j - i).Append(FindState.With);
                i = j + what.Length;
                count++;
            }
            if (count == 0)
            {
                DarkMsg.Show(owner ?? this, string.Format(L.T("\"{0}\" bulunamadı"), what), L.T("Not Defteri"), 0, L.T("Tamam"));
                return;
            }
            sb.Append(t, i, t.Length - i);
            tb.SelectAll();
            tb.ReplaceSel(sb.ToString());
            tb.Select(0, 0);
            tb.ScrollToCaret();
        }

        void GoTo()
        {
            if (tb.WordWrap) return;
            using (GoToForm f = new GoToForm(this, CurrentLine())) f.ShowDialog(this);
        }

        public bool TryGoTo(int n, IWin32Window owner)
        {
            int count = (int)Native.SendMessage(tb.Handle, Native.EM_GETLINECOUNT, IntPtr.Zero, IntPtr.Zero);
            if (n < 1 || n > count)
            {
                DarkMsg.Show(owner, L.T("Satır numarası toplam satır sayısından büyük"), L.T("Not Defteri - Satıra Git"), 0, L.T("Tamam"));
                return false;
            }
            int idx = tb.GetFirstCharIndexFromLine(n - 1);
            if (idx < 0) idx = tb.TextLength;
            tb.Select(idx, 0);
            tb.ScrollToCaret();
            return true;
        }

        // ============================================================ format / view

        void ToggleWrap()
        {
            bool w = !tb.WordWrap;
            int s = tb.SelectionStart, l = tb.SelectionLength;
            tb.WordWrap = w;
            tb.ScrollBars = w ? ScrollBars.Vertical : ScrollBars.Both;
            tb.Select(s, l);
            tb.ScrollToCaret();
            Settings.Wrap = w;
            miWrap.Checked = w;
            miGoTo.Enabled = !w;
            posDirty = true;
            tb.Focus();
        }

        void ChooseFont()
        {
            using (FontDialog fd = new FontDialog())
            {
                fd.Font = baseFont;
                fd.ShowEffects = false;
                fd.FontMustExist = true;
                fd.AllowScriptChange = false;
                if (fd.ShowDialog(this) == DialogResult.OK)
                {
                    baseFont = (Font)fd.Font.Clone();
                    Settings.SetFont(baseFont);
                    ApplyFont();
                }
            }
        }

        void ToggleStatus()
        {
            Settings.StatusBar = !Settings.StatusBar;
            status.Visible = Settings.StatusBar;
            miStatus.Checked = Settings.StatusBar;
            posDirty = true;
        }

        void ShowEolMenu()
        {
            ContextMenuStrip m = new ContextMenuStrip();
            m.Font = Theme.UI;
            foreach (Eol x in new Eol[] { Eol.CRLF, Eol.LF, Eol.CR })
            {
                Eol v = x;
                ToolStripMenuItem mi = new ToolStripMenuItem(DocIO.Name(v));
                mi.Checked = (v == eol);
                mi.Click += delegate
                {
                    if (eol == v) return;
                    eol = v;
                    tb.Modified = true;
                    UpdateTitle();
                    UpdateStatusLabels();
                };
                m.Items.Add(mi);
            }
            m.Show(Cursor.Position);
        }

        void ShowEncMenu()
        {
            ContextMenuStrip m = new ContextMenuStrip();
            m.Font = Theme.UI;
            for (int i = 0; i < DocIO.EncNames.Length; i++)
            {
                Enc v = (Enc)i;
                ToolStripMenuItem mi = new ToolStripMenuItem(DocIO.EncNames[i]);
                mi.Checked = (v == encoding);
                mi.Click += delegate
                {
                    if (encoding == v) return;
                    encoding = v;
                    tb.Modified = true;
                    UpdateTitle();
                    UpdateStatusLabels();
                };
                m.Items.Add(mi);
            }
            m.Show(Cursor.Position);
        }

        // ============================================================ events

        void OnDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        void OnDragDrop(object sender, DragEventArgs e)
        {
            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0) return;
            string f = files[0];
            BeginInvoke(new Action(delegate { if (ConfirmSave()) LoadFile(f, true, Enc.Utf8); }));
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Add)) { SetZoom(zoom + 10); return true; }
            if (keyData == (Keys.Control | Keys.Subtract)) { SetZoom(zoom - 10); return true; }
            if (keyData == (Keys.Control | Keys.NumPad0)) { SetZoom(100); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel) return;
            if (!ConfirmSave()) { e.Cancel = true; return; }
            Rectangle b = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            Settings.X = b.X; Settings.Y = b.Y; Settings.W = b.Width; Settings.H = b.Height;
            Settings.Maximized = WindowState == FormWindowState.Maximized;
            Settings.Save();
        }
    }
}
