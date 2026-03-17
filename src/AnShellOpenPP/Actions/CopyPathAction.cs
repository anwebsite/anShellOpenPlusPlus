using System.Windows.Forms;

namespace AnShellOpenPP.Actions
{
    public class CopyPathAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (!string.IsNullOrEmpty(targetPath))
                Clipboard.SetDataObject(targetPath, true);
        }
    }
}
