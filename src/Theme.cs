using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NotDefteri
{
    internal static class Theme
    {
        public static readonly Color Back    = Color.FromArgb(32, 32, 32);
        public static readonly Color Panel   = Color.FromArgb(43, 43, 43);
        public static readonly Color Field   = Color.FromArgb(28, 28, 28);
        public static readonly Color Hover   = Color.FromArgb(66, 66, 66);
        public static readonly Color Pressed = Color.FromArgb(82, 82, 82);
        public static readonly Color Border  = Color.FromArgb(78, 78, 78);
        public static readonly Color Fore    = Color.FromArgb(255, 255, 255);
        public static readonly Color Dim     = Color.FromArgb(135, 135, 135);
        public static readonly Color Accent  = Color.FromArgb(76, 194, 255);

        public static readonly Font UI = new Font("Segoe UI", 9f);

        static float dpi;
        /// <summary>Scales a 96-dpi pixel value to the current system DPI.</summary>
        public static int S(int v)
        {
            if (dpi == 0)
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) dpi = g.DpiX / 96f;
            }
            return (int)Math.Round(v * dpi);
        }

        static Icon icon;
        public static Icon AppIcon()
        {
            if (icon == null)
            {
                try { icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            }
            return icon;
        }

        public static Button Btn(string text, int x, int y, int w, int h)
        {
            Button b = new Button();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.BackColor = Color.FromArgb(55, 55, 55);
            b.ForeColor = Fore;
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 72, 72);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(92, 92, 92);
            return b;
        }

        public static Label Lbl(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            l.ForeColor = Fore;
            l.BackColor = Color.Transparent;
            return l;
        }
    }

    // ------------------------------------------------------------------ menus

    internal class DarkColors : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return Theme.Panel; } }
        public override Color MenuBorder { get { return Theme.Border; } }
        public override Color MenuItemBorder { get { return Theme.Hover; } }
        public override Color MenuStripGradientBegin { get { return Theme.Panel; } }
        public override Color MenuStripGradientEnd { get { return Theme.Panel; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Panel; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Panel; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Panel; } }
        public override Color SeparatorDark { get { return Theme.Border; } }
        public override Color SeparatorLight { get { return Theme.Border; } }
        public override Color StatusStripGradientBegin { get { return Theme.Panel; } }
        public override Color StatusStripGradientEnd { get { return Theme.Panel; } }
    }

    internal class DarkRenderer : ToolStripProfessionalRenderer
    {
        public DarkRenderer() : base(new DarkColors()) { RoundedEdges = false; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(Theme.Panel))
                e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                using (Pen p = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(p, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            ToolStripItem item = e.Item;
            if (!item.Enabled || !(item.Selected || item.Pressed)) return;
            Rectangle r = item.IsOnDropDown
                ? new Rectangle(2, 0, item.Width - 4, item.Height)
                : new Rectangle(0, 0, item.Width, item.Height);
            Color c = (item.Pressed && !item.IsOnDropDown) ? Theme.Pressed : Theme.Hover;
            using (SolidBrush b = new SolidBrush(c)) e.Graphics.FillRectangle(b, r);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen p = new Pen(Theme.Border))
                e.Graphics.DrawLine(p, 6, y, e.Item.Width - 6, y);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.Fore : Theme.Dim;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item.Enabled ? Theme.Fore : Theme.Dim;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = e.ImageRectangle;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(72, 72, 72))) g.FillRectangle(b, r);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cx = r.Left + r.Width / 2, cy = r.Top + r.Height / 2;
            using (Pen p = new Pen(e.Item.Enabled ? Theme.Fore : Theme.Dim, 1.6f))
                g.DrawLines(p, new Point[] { new Point(cx - 4, cy), new Point(cx - 1, cy + 3), new Point(cx + 4, cy - 3) });
            g.SmoothingMode = SmoothingMode.Default;
        }

        protected override void OnRenderToolStripStatusLabelBackground(ToolStripItemRenderEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
                e.Graphics.DrawLine(p, 0, 3, 0, e.Item.Height - 4);
        }

        protected override void OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs e) { }
    }

    // ------------------------------------------------------------------ forms

    internal class DarkForm : Form
    {
        public DarkForm()
        {
            Font = Theme.UI;
            BackColor = Theme.Back;
            ForeColor = Theme.Fore;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            Icon ic = Theme.AppIcon();
            if (ic != null) Icon = ic;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.DarkTitleBar(Handle);
        }

        protected void MakeDialog()
        {
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
        }
    }

    // --------------------------------------------------------------- controls

    /// <summary>Single-line text box with a dark background and a thin border.</summary>
    internal class DarkTextBox : Control
    {
        public readonly TextBox Inner = new TextBox();

        public DarkTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Inner.BorderStyle = BorderStyle.None;
            Inner.BackColor = Theme.Field;
            Inner.ForeColor = Theme.Fore;
            Inner.Enter += delegate { Invalidate(); };
            Inner.Leave += delegate { Invalidate(); };
            Controls.Add(Inner);
        }

        public override string Text
        {
            get { return Inner.Text; }
            set { Inner.Text = value; }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Inner.Width = Math.Max(10, Width - 14);
            Inner.Left = 7;
            Inner.Top = Math.Max(1, (Height - Inner.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Field);
            using (Pen p = new Pen(Inner.Focused ? Theme.Accent : Theme.Border))
                e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Inner.Focus(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Inner.Focus(); }
    }

    /// <summary>Check box / radio button with dark rendering.</summary>
    internal class DarkToggle : Control
    {
        readonly bool radio;
        bool isChecked;
        public event EventHandler CheckedChanged;

        public DarkToggle(string text, bool radio)
        {
            this.radio = radio;
            Text = text;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = true;
            Height = 22;
        }

        public bool Checked
        {
            get { return isChecked; }
            set
            {
                if (isChecked == value) return;
                isChecked = value;
                if (radio && value && Parent != null)
                {
                    foreach (Control c in Parent.Controls)
                    {
                        DarkToggle t = c as DarkToggle;
                        if (t != null && t != this && t.radio && t.isChecked)
                        {
                            t.isChecked = false;
                            t.Invalidate();
                            if (t.CheckedChanged != null) t.CheckedChanged(t, EventArgs.Empty);
                        }
                    }
                }
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Focus();
            Checked = radio ? true : !isChecked;
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (e.KeyCode == Keys.Space) OnClick(EventArgs.Empty);
        }

        protected override bool ProcessMnemonic(char charCode)
        {
            if (CanSelect && IsMnemonic(charCode, Text))
            {
                Focus();
                OnClick(EventArgs.Empty);
                return true;
            }
            return false;
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int box = Height - 6;
            Rectangle br = new Rectangle(1, (Height - box) / 2, box - 1, box - 1);
            Color edge = Focused ? Theme.Accent : (isChecked ? Theme.Accent : Theme.Border);

            if (radio)
            {
                using (SolidBrush b = new SolidBrush(Theme.Field)) g.FillEllipse(b, br);
                using (Pen p = new Pen(edge, 1.4f)) g.DrawEllipse(p, br);
                if (isChecked)
                {
                    Rectangle dot = br;
                    dot.Inflate(-box / 4, -box / 4);
                    using (SolidBrush b = new SolidBrush(Theme.Accent)) g.FillEllipse(b, dot);
                }
            }
            else
            {
                using (SolidBrush b = new SolidBrush(isChecked ? Theme.Accent : Theme.Field)) g.FillRectangle(b, br);
                using (Pen p = new Pen(edge)) g.DrawRectangle(p, br);
                if (isChecked)
                {
                    using (Pen p = new Pen(Theme.Back, 2f))
                        g.DrawLines(p, new PointF[] {
                            new PointF(br.Left + box * 0.22f, br.Top + box * 0.50f),
                            new PointF(br.Left + box * 0.42f, br.Top + box * 0.70f),
                            new PointF(br.Left + box * 0.76f, br.Top + box * 0.28f) });
                }
            }

            Rectangle tr = new Rectangle(box + 8, 0, Width - box - 8, Height);
            TextFormatFlags f = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            if (!ShowKeyboardCues) f |= TextFormatFlags.HidePrefix;
            TextRenderer.DrawText(g, Text, Font, tr, Enabled ? Theme.Fore : Theme.Dim, f);
        }
    }

    /// <summary>Group box with a dark frame.</summary>
    internal class DarkGroup : Control
    {
        public DarkGroup(string text)
        {
            Text = text;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            TextFormatFlags f = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            Size ts = TextRenderer.MeasureText(g, Text, Font, Size.Empty, f);
            int top = ts.Height / 2;
            using (Pen p = new Pen(Theme.Border))
                g.DrawRectangle(p, 0, top, Width - 1, Height - top - 1);
            using (SolidBrush b = new SolidBrush(BackColor))
                g.FillRectangle(b, 8, 0, ts.Width + 6, ts.Height);
            TextRenderer.DrawText(g, Text, Font, new Point(11, 0), Theme.Fore, f);
        }
    }

    /// <summary>Button that opens a dark drop-down list (replaces the light ComboBox).</summary>
    internal class DarkDropdown : Button
    {
        readonly List<string> items = new List<string>();
        int sel = -1;
        public event EventHandler SelectedIndexChanged;

        public DarkDropdown()
        {
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            BackColor = Theme.Field;
            ForeColor = Theme.Fore;
            FlatAppearance.BorderColor = Theme.Border;
            FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 48, 48);
            FlatAppearance.MouseDownBackColor = Color.FromArgb(58, 58, 58);
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(4, 0, 18, 0);
        }

        public List<string> Items { get { return items; } }

        public int SelectedIndex
        {
            get { return sel; }
            set
            {
                sel = value;
                Text = (sel >= 0 && sel < items.Count) ? items[sel] : "";
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            ContextMenuStrip m = new ContextMenuStrip();
            m.Font = Font;
            for (int i = 0; i < items.Count; i++)
            {
                int idx = i;
                ToolStripMenuItem mi = new ToolStripMenuItem(items[i].Replace("&", "&&"));
                mi.Checked = (i == sel);
                mi.Click += delegate
                {
                    SelectedIndex = idx;
                    if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
                };
                m.Items.Add(mi);
            }
            m.MinimumSize = new Size(Width, 0);
            m.Show(this, new Point(0, Height));
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cx = Width - 12, cy = Height / 2;
            using (Pen p = new Pen(Theme.Fore, 1.4f))
                g.DrawLines(p, new Point[] { new Point(cx - 3, cy - 1), new Point(cx, cy + 2), new Point(cx + 3, cy - 1) });
        }
    }
}
