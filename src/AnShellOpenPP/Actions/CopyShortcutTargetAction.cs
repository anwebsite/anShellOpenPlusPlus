using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;
using AnShellOpenPP.Core;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class CopyShortcutTargetAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            Logger.Log($"CopyShortcutTarget: targetPath={targetPath}");

            var target = ResolveShortcut(targetPath);
            Logger.Log($"CopyShortcutTarget: resolved={target}");

            if (!string.IsNullOrEmpty(target))
            {
                Clipboard.SetDataObject(target, true);
                MessageBox.Show(Lang.Get("msg_copied_to_clipboard") + "\n" + target, Lang.Get("app_name"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(Lang.Get("msg_shortcut_no_target") + "\n\n" + targetPath, Lang.Get("app_name"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        internal static string ResolveShortcut(string shortcutPath)
        {
            // Method 1: IShellLink COM (more reliable)
            var result = ResolveViaShellLink(shortcutPath);
            if (!string.IsNullOrEmpty(result)) return result;

            // Method 2: WScript.Shell fallback
            return ResolveViaWScript(shortcutPath);
        }

        private static string ResolveViaShellLink(string shortcutPath)
        {
            try
            {
                var shellLink = (IShellLink)new ShellLinkClass();
                var persistFile = (IPersistFile)shellLink;
                persistFile.Load(shortcutPath, 0);

                var sb = new StringBuilder(260);
                var data = new WIN32_FIND_DATA();
                shellLink.GetPath(sb, sb.Capacity, out data, 0);

                var target = sb.ToString();
                Marshal.ReleaseComObject(shellLink);
                return string.IsNullOrEmpty(target) ? null : target;
            }
            catch (Exception ex)
            {
                Logger.Log($"ResolveViaShellLink failed: {ex.Message}");
                return null;
            }
        }

        private static string ResolveViaWScript(string shortcutPath)
        {
            try
            {
                var shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return null;
                dynamic shell = Activator.CreateInstance(shellType);
                var shortcut = shell.CreateShortcut(shortcutPath);
                string target = shortcut.TargetPath;
                Marshal.ReleaseComObject(shortcut);
                Marshal.ReleaseComObject(shell);
                return string.IsNullOrEmpty(target) ? null : target;
            }
            catch (Exception ex)
            {
                Logger.Log($"ResolveViaWScript failed: {ex.Message}");
                return null;
            }
        }

        // COM interop for IShellLink
        [ComImport]
        [Guid("00021401-0000-0000-C000-000000000046")]
        private class ShellLinkClass { }

        [ComImport]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        [Guid("000214F9-0000-0000-C000-000000000046")]
        private interface IShellLink
        {
            void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cch,
                out WIN32_FIND_DATA pfd, int fFlags);
            void GetIDList(out IntPtr ppidl);
            void SetIDList(IntPtr pidl);
            void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName, int cch);
            void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);
            void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir, int cch);
            void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
            void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs, int cch);
            void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);
            void GetHotkey(out ushort pwHotkey);
            void SetHotkey(ushort wHotkey);
            void GetShowCmd(out int piShowCmd);
            void SetShowCmd(int iShowCmd);
            void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath, int cch, out int piIcon);
            void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);
            void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);
            void Resolve(IntPtr hwnd, int fFlags);
            void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        internal struct WIN32_FIND_DATA
        {
            public uint dwFileAttributes;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftCreationTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastAccessTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastWriteTime;
            public uint nFileSizeHigh;
            public uint nFileSizeLow;
            public uint dwReserved0;
            public uint dwReserved1;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string cFileName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
            public string cAlternateFileName;
        }
    }
}
