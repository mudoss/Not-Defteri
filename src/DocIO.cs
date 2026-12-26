using System;
using System.IO;
using System.Text;

namespace NotDefteri
{
    internal enum Enc { Ansi = 0, Utf16LE = 1, Utf16BE = 2, Utf8 = 3, Utf8Bom = 4 }
    internal enum Eol { CRLF, LF, CR }

    internal static class DocIO
    {
        public static readonly string[] EncNames = { "ANSI", "UTF-16 LE", "UTF-16 BE", "UTF-8", "UTF-8 with BOM" };

        public static string Name(Enc e) { return EncNames[(int)e]; }

        public static string Name(Eol e)
        {
            switch (e)
            {
                case Eol.LF: return "Unix (LF)";
                case Eol.CR: return "Macintosh (CR)";
                default: return "Windows (CRLF)";
            }
        }

        public static Encoding GetEncoding(Enc e)
        {
            switch (e)
            {
                case Enc.Utf16LE: return new UnicodeEncoding(false, true);
                case Enc.Utf16BE: return new UnicodeEncoding(true, true);
                case Enc.Utf8: return new UTF8Encoding(false);
                case Enc.Utf8Bom: return new UTF8Encoding(true);
                default: return Encoding.Default;   // system ANSI code page
            }
        }

        public static bool CanEncode(Encoding e, string text)
        {
            return e.GetString(e.GetBytes(text)) == text;
        }

        // ------------------------------------------------------------ load

        /// <summary>
        /// Reads a file. Returns the text with CRLF line breaks (what the EDIT control wants)
        /// and reports the detected encoding and line-ending style.
        /// </summary>
        public static string Load(string path, bool auto, Enc forced, out Enc enc, out Eol eol)
        {
            byte[] data;
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                data = new byte[fs.Length];
                int off = 0;
                while (off < data.Length)
                {
                    int n = fs.Read(data, off, data.Length - off);
                    if (n <= 0) break;
                    off += n;
                }
            }

            int skip;
            if (auto) enc = Detect(data, out skip);
            else { enc = forced; skip = BomLength(data, forced); }

            Encoding e;
            switch (enc)
            {
                case Enc.Utf16LE: e = new UnicodeEncoding(false, false); break;
                case Enc.Utf16BE: e = new UnicodeEncoding(true, false); break;
                case Enc.Ansi: e = Encoding.Default; break;
                default: e = new UTF8Encoding(false); break;
            }
            string text = e.GetString(data, skip, data.Length - skip);
            return Normalize(text, out eol);
        }

        static int BomLength(byte[] d, Enc e)
        {
            if ((e == Enc.Utf8 || e == Enc.Utf8Bom) && d.Length >= 3 && d[0] == 0xEF && d[1] == 0xBB && d[2] == 0xBF) return 3;
            if (e == Enc.Utf16LE && d.Length >= 2 && d[0] == 0xFF && d[1] == 0xFE) return 2;
            if (e == Enc.Utf16BE && d.Length >= 2 && d[0] == 0xFE && d[1] == 0xFF) return 2;
            return 0;
        }

        static Enc Detect(byte[] d, out int skip)
        {
            skip = 0;
            if (d.Length >= 3 && d[0] == 0xEF && d[1] == 0xBB && d[2] == 0xBF) { skip = 3; return Enc.Utf8Bom; }
            if (d.Length >= 2 && d[0] == 0xFF && d[1] == 0xFE) { skip = 2; return Enc.Utf16LE; }
            if (d.Length >= 2 && d[0] == 0xFE && d[1] == 0xFF) { skip = 2; return Enc.Utf16BE; }

            // BOM-less UTF-16: lots of NUL bytes on one parity
            int n = Math.Min(d.Length, 4096), even = 0, odd = 0;
            for (int i = 0; i < n; i++)
                if (d[i] == 0) { if ((i & 1) == 0) even++; else odd++; }
            if (n >= 4)
            {
                if (odd * 6 > n && even * 8 < odd) return Enc.Utf16LE;
                if (even * 6 > n && odd * 8 < even) return Enc.Utf16BE;
            }

            try
            {
                new UTF8Encoding(false, true).GetCharCount(d);
                return Enc.Utf8;
            }
            catch (ArgumentException)
            {
                return Enc.Ansi;
            }
        }

        static bool IsCleanCrlf(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\r') { if (i + 1 >= s.Length || s[i + 1] != '\n') return false; i++; }
                else if (c == '\n') return false;
            }
            return true;
        }

        static string Normalize(string s, out Eol eol)
        {
            int i = s.IndexOfAny(new char[] { '\r', '\n' });
            if (i < 0) { eol = Eol.CRLF; return s; }
            if (s[i] == '\n') eol = Eol.LF;
            else if (i + 1 < s.Length && s[i + 1] == '\n') eol = Eol.CRLF;
            else eol = Eol.CR;
            if (IsCleanCrlf(s)) return s;
            return s.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
        }

        // ------------------------------------------------------------ save

        public static void Save(string path, string text, Enc enc, Eol eol)
        {
            string s = text;
            if (eol == Eol.LF) s = s.Replace("\r\n", "\n");
            else if (eol == Eol.CR) s = s.Replace("\r\n", "\r");
            Encoding e = GetEncoding(enc);
            byte[] pre = e.GetPreamble();
            byte[] body = e.GetBytes(s);
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                fs.Write(pre, 0, pre.Length);
                fs.Write(body, 0, body.Length);
            }
        }
    }
}
