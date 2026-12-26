using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NotDefteri
{
    /// <summary>
    /// Open / Save As dialogs with the "Encoding" drop-down Notepad has. Uses the Vista file dialog
    /// (IFileDialog + IFileDialogCustomize); falls back to the plain WinForms dialogs if COM fails.
    /// </summary>
    internal static class FileDlg
    {
        static readonly string FilterText = L.T("Metin Belgeleri (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*");
        static string lastDir;

        // encIdx on open: 0 = auto-detect, 1..5 = ANSI, UTF-16 LE, UTF-16 BE, UTF-8, UTF-8 with BOM
        public static bool ShowOpen(IWin32Window owner, ref int encIdx, out string path)
        {
            string[] encs = new string[DocIO.EncNames.Length + 1];
            encs[0] = L.T("Otomatik Algıla");
            Array.Copy(DocIO.EncNames, 0, encs, 1, DocIO.EncNames.Length);
            try { return ShowCom(false, owner, null, encs, ref encIdx, out path); }
            catch (COMException) { }
            catch (InvalidCastException) { }
            catch (EntryPointNotFoundException) { }

            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Filter = FilterText;
                d.CheckFileExists = true;
                if (lastDir != null && Directory.Exists(lastDir)) d.InitialDirectory = lastDir;
                encIdx = 0;
                if (d.ShowDialog(owner) != DialogResult.OK) { path = null; return false; }
                path = d.FileName;
                lastDir = Path.GetDirectoryName(path);
                return true;
            }
        }

        // encIdx on save: index into DocIO.EncNames
        public static bool ShowSave(IWin32Window owner, string currentPath, ref int encIdx, out string path)
        {
            try { return ShowCom(true, owner, currentPath, DocIO.EncNames, ref encIdx, out path); }
            catch (COMException) { }
            catch (InvalidCastException) { }
            catch (EntryPointNotFoundException) { }

            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = FilterText;
                d.DefaultExt = "txt";
                d.OverwritePrompt = true;
                d.FileName = currentPath != null ? Path.GetFileName(currentPath) : "*.txt";
                string dir = currentPath != null ? Path.GetDirectoryName(currentPath) : lastDir;
                if (dir != null && Directory.Exists(dir)) d.InitialDirectory = dir;
                if (d.ShowDialog(owner) != DialogResult.OK) { path = null; return false; }
                path = d.FileName;
                lastDir = Path.GetDirectoryName(path);
                return true;
            }
        }

        // ------------------------------------------------------------ COM path

        const uint FOS_OVERWRITEPROMPT = 0x2, FOS_FORCEFILESYSTEM = 0x40, FOS_PATHMUSTEXIST = 0x800, FOS_FILEMUSTEXIST = 0x1000;
        const uint SIGDN_FILESYSPATH = 0x80058000;
        const int CTL_GROUP = 2000, CTL_COMBO = 2001;

        static bool ShowCom(bool save, IWin32Window owner, string curPath, string[] encs, ref int encIdx, out string path)
        {
            path = null;
            IFileDialog dlg = save ? (IFileDialog)new FileSaveDialogRCW() : (IFileDialog)new FileOpenDialogRCW();
            try
            {
                uint opts;
                dlg.GetOptions(out opts);
                opts |= FOS_FORCEFILESYSTEM | FOS_PATHMUSTEXIST;
                opts |= save ? FOS_OVERWRITEPROMPT : FOS_FILEMUSTEXIST;
                dlg.SetOptions(opts);

                FilterSpec[] types = new FilterSpec[]
                {
                    new FilterSpec(L.T("Metin Belgeleri (*.txt)"), "*.txt"),
                    new FilterSpec(L.T("Tüm Dosyalar (*.*)"), "*.*")
                };
                dlg.SetFileTypes((uint)types.Length, types);
                dlg.SetFileTypeIndex(1);
                dlg.SetDefaultExtension("txt");
                dlg.SetTitle(save ? L.T("Farklı Kaydet") : L.T("Aç"));
                if (save) dlg.SetFileName(curPath != null ? Path.GetFileName(curPath) : "*.txt");

                string dir = (curPath != null) ? Path.GetDirectoryName(curPath) : lastDir;
                if (dir != null && Directory.Exists(dir))
                {
                    IShellItem folder;
                    SHCreateItemFromParsingName(dir, IntPtr.Zero, typeof(IShellItem).GUID, out folder);
                    dlg.SetFolder(folder);
                }

                IFileDialogCustomize cust = (IFileDialogCustomize)dlg;
                cust.StartVisualGroup(CTL_GROUP, L.T("Kodlama:"));
                cust.AddComboBox(CTL_COMBO);
                for (int i = 0; i < encs.Length; i++) cust.AddControlItem(CTL_COMBO, i, encs[i]);
                cust.SetSelectedControlItem(CTL_COMBO, encIdx);
                cust.EndVisualGroup();

                int hr = dlg.Show(owner != null ? owner.Handle : IntPtr.Zero);
                if (hr == unchecked((int)0x800704C7)) return false;   // cancelled
                if (hr != 0) Marshal.ThrowExceptionForHR(hr);

                IShellItem result;
                dlg.GetResult(out result);
                string p;
                result.GetDisplayName(SIGDN_FILESYSPATH, out p);
                int sel;
                cust.GetSelectedControlItem(CTL_COMBO, out sel);
                encIdx = sel;
                path = p;
                lastDir = Path.GetDirectoryName(p);
                return true;
            }
            finally
            {
                Marshal.ReleaseComObject(dlg);
            }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        static extern void SHCreateItemFromParsingName(string path, IntPtr pbc,
            [MarshalAs(UnmanagedType.LPStruct)] Guid riid,
            [MarshalAs(UnmanagedType.Interface)] out IShellItem ppv);

        [ComImport, Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7")]
        class FileOpenDialogRCW { }

        [ComImport, Guid("C0B4E2F3-BA21-4773-8DBA-335EC946EB8B")]
        class FileSaveDialogRCW { }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct FilterSpec
        {
            [MarshalAs(UnmanagedType.LPWStr)] public string Name;
            [MarshalAs(UnmanagedType.LPWStr)] public string Spec;
            public FilterSpec(string n, string s) { Name = n; Spec = s; }
        }

        [ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellItem
        {
            void BindToHandler(IntPtr pbc, ref Guid bhid, ref Guid riid, out IntPtr ppv);
            void GetParent(out IShellItem ppsi);
            void GetDisplayName(uint sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);
            void GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);
            void Compare(IShellItem psi, uint hint, out int piOrder);
        }

        [ComImport, Guid("42f85136-db7e-439c-85f1-e4075d135fc8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IFileDialog
        {
            [PreserveSig] int Show(IntPtr hwndOwner);
            void SetFileTypes(uint cFileTypes, [MarshalAs(UnmanagedType.LPArray)] FilterSpec[] rgFilterSpec);
            void SetFileTypeIndex(uint iFileType);
            void GetFileTypeIndex(out uint piFileType);
            void Advise(IntPtr pfde, out uint pdwCookie);
            void Unadvise(uint dwCookie);
            void SetOptions(uint fos);
            void GetOptions(out uint pfos);
            void SetDefaultFolder(IShellItem psi);
            void SetFolder(IShellItem psi);
            void GetFolder(out IShellItem ppsi);
            void GetCurrentSelection(out IShellItem ppsi);
            void SetFileName([MarshalAs(UnmanagedType.LPWStr)] string pszName);
            void GetFileName([MarshalAs(UnmanagedType.LPWStr)] out string pszName);
            void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string pszTitle);
            void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string pszText);
            void SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
            void GetResult(out IShellItem ppsi);
            void AddPlace(IShellItem psi, uint fdap);
            void SetDefaultExtension([MarshalAs(UnmanagedType.LPWStr)] string pszDefaultExtension);
            void Close(int hr);
            void SetClientGuid(ref Guid guid);
            void ClearClientData();
            void SetFilter(IntPtr pFilter);
        }

        [ComImport, Guid("e6fdd21a-163f-4975-9c8c-a69f1ba37034"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IFileDialogCustomize
        {
            void EnableOpenDropDown(int dwIDCtl);
            void AddMenu(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
            void AddPushButton(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
            void AddComboBox(int dwIDCtl);
            void AddRadioButtonList(int dwIDCtl);
            void AddCheckButton(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszLabel, [MarshalAs(UnmanagedType.Bool)] bool bChecked);
            void AddEditBox(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszText);
            void AddSeparator(int dwIDCtl);
            void AddText(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszText);
            void SetControlLabel(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
            void GetControlState(int dwIDCtl, out int pdwState);
            void SetControlState(int dwIDCtl, int dwState);
            void GetEditBoxText(int dwIDCtl, out IntPtr ppszText);
            void SetEditBoxText(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszText);
            void GetCheckButtonState(int dwIDCtl, [MarshalAs(UnmanagedType.Bool)] out bool pbChecked);
            void SetCheckButtonState(int dwIDCtl, [MarshalAs(UnmanagedType.Bool)] bool bChecked);
            void AddControlItem(int dwIDCtl, int dwIDItem, [MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
            void RemoveControlItem(int dwIDCtl, int dwIDItem);
            void RemoveAllControlItems(int dwIDCtl);
            void GetControlItemState(int dwIDCtl, int dwIDItem, out int pdwState);
            void SetControlItemState(int dwIDCtl, int dwIDItem, int dwState);
            void GetSelectedControlItem(int dwIDCtl, out int pdwIDItem);
            void SetSelectedControlItem(int dwIDCtl, int dwIDItem);
            void StartVisualGroup(int dwIDCtl, [MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
            void EndVisualGroup();
            void MakeProminent(int dwIDCtl);
            void SetControlItemText(int dwIDCtl, int dwIDItem, [MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
        }
    }
}
