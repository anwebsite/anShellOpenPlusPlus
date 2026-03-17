using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AnShellOpenPP.Actions
{
    public class CopyShortcutTargetAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            var target = ResolveShortcut(targetPath);
            if (!string.IsNullOrEmpty(target))
                Clipboard.SetText(target);
        }

        internal static string ResolveShortcut(string shortcutPath)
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
                return target;
            }
            catch
            {
                return null;
            }
        }
    }
}
