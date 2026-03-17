using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AnShellOpenPP.Actions
{
    public class CopyShortPathAction : IAction
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern int GetShortPathName(string lpszLongPath, StringBuilder lpszShortPath, int cchBuffer);

        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            var sb = new StringBuilder(260);
            var result = GetShortPathName(targetPath, sb, sb.Capacity);
            var shortPath = result > 0 ? sb.ToString() : targetPath;
            Clipboard.SetDataObject(shortPath, true);
        }
    }
}
