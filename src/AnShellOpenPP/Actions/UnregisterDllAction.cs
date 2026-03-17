using System.Diagnostics;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class UnregisterDllAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            var psi = new ProcessStartInfo
            {
                FileName = "regsvr32",
                Arguments = $"/u \"{targetPath}\"",
                UseShellExecute = true,
                Verb = "runas"
            };

            try
            {
                Process.Start(psi);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // User cancelled UAC
            }
        }
    }
}
