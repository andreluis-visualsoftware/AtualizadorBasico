using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

namespace AtualizadorBasico;

public static class FolderPickerHelper
{
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SHBrowseForFolder(ref BROWSEINFO bi);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool SHGetPathFromIDList(IntPtr pidl, StringBuilder pszPath);

    [StructLayout(LayoutKind.Sequential)]
    private struct BROWSEINFO
    {
        public IntPtr hwndOwner;
        public IntPtr pidlRoot;
        public IntPtr pszDisplayName;
        public string lpszTitle;
        public uint ulFlags;
        public IntPtr lpfn;
        public IntPtr lParam;
        public int iImage;
    }

    private const uint BIF_RETURNONLYFSDIRS = 0x0001;
    private const uint BIF_NEWDIALOGSTYLE = 0x0040;

    public static string? SelectFolder(string title = "Selecione uma pasta")
    {
        var displayName = Marshal.AllocCoTaskMem(260);

        try
        {
            var bi = new BROWSEINFO
            {
                hwndOwner = Application.Current.MainWindow != null
                    ? new System.Windows.Interop.WindowInteropHelper(Application.Current.MainWindow).Handle
                    : IntPtr.Zero,
                lpszTitle = title,
                pszDisplayName = displayName,
                ulFlags = BIF_RETURNONLYFSDIRS | BIF_NEWDIALOGSTYLE,
                lpfn = IntPtr.Zero,
                lParam = IntPtr.Zero
            };

            var pidl = SHBrowseForFolder(ref bi);
            if (pidl == IntPtr.Zero)
                return null;

            var path = new StringBuilder(260);
            if (!SHGetPathFromIDList(pidl, path))
                return null;

            Marshal.FreeCoTaskMem(pidl);
            return path.ToString();
        }
        finally
        {
            Marshal.FreeCoTaskMem(displayName);
        }
    }
}
