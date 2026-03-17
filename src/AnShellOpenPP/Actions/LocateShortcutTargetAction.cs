using System.Diagnostics;

namespace AnShellOpenPP.Actions
{
    public class LocateShortcutTargetAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            var target = CopyShortcutTargetAction.ResolveShortcut(targetPath);
            if (!string.IsNullOrEmpty(target))
            {
                Process.Start("explorer.exe", $"/select,\"{target}\"");
            }
        }
    }
}
