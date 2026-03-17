using System;
using System.Diagnostics;
using System.Windows.Forms;
using AnShellOpenPP.Core;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class LocateShortcutTargetAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            Logger.Log($"LocateShortcutTarget: targetPath={targetPath}");

            var target = CopyShortcutTargetAction.ResolveShortcut(targetPath);
            Logger.Log($"LocateShortcutTarget: resolved={target}");

            if (!string.IsNullOrEmpty(target))
            {
                Process.Start("explorer.exe", $"/select,\"{target}\"");
            }
            else
            {
                MessageBox.Show(Lang.Get("msg_shortcut_no_target") + "\n\n" + targetPath, Lang.Get("app_name"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
