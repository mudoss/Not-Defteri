using System;
using System.Windows.Forms;

namespace NotDefteri
{
    /// <summary>The native EDIT control, dark-themed, with Notepad's behaviours.</summary>
    internal class EditorBox : TextBox
    {
        public event Action<int> ZoomRequested;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.DarkScroll(Handle);
            Native.SetTabStops(Handle, 32);   // 8 characters, same as Notepad
        }

        /// <summary>Replaces the selection and keeps it undoable (SelectedText = ... would clear undo).</summary>
        public void ReplaceSel(string s)
        {
            Native.SendMessage(Handle, Native.EM_REPLACESEL, (IntPtr)1, s);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_MOUSEWHEEL && (ModifierKeys & Keys.Control) == Keys.Control)
            {
                int delta = unchecked((short)((m.WParam.ToInt64() >> 16) & 0xFFFF));
                if (ZoomRequested != null && delta != 0) ZoomRequested(delta > 0 ? 1 : -1);
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control && !e.Alt && e.KeyCode == Keys.Back)
            {
                DeleteWordBack();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Control && !e.Shift && !e.Alt && e.KeyCode == Keys.A)
            {
                SelectAll();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            base.OnKeyDown(e);
        }

        static bool IsWordChar(char c) { return char.IsLetterOrDigit(c) || c == '_'; }

        void DeleteWordBack()
        {
            if (SelectionLength > 0) { ReplaceSel(""); return; }
            int pos = SelectionStart;
            if (pos == 0) return;
            string t = Text;
            int i = pos;
            if (t[i - 1] == '\n')
            {
                i--;
                if (i > 0 && t[i - 1] == '\r') i--;
            }
            else
            {
                while (i > 0 && (t[i - 1] == ' ' || t[i - 1] == '\t')) i--;
                if (i > 0 && t[i - 1] != '\n')
                {
                    bool word = IsWordChar(t[i - 1]);
                    while (i > 0 && t[i - 1] != '\n' && !char.IsWhiteSpace(t[i - 1]) && IsWordChar(t[i - 1]) == word) i--;
                }
            }
            Select(i, pos - i);
            ReplaceSel("");
        }
    }
}
