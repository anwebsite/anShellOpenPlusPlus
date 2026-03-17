using System;
using System.Threading;
using System.Windows.Forms;
using AnShellOpenPP.Core;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP
{
    static class Program
    {
        private static Mutex _mutex;

        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Load config and language
            AppConfig.Load();
            Lang.Init(AppConfig.Instance.Language);

            Core.Logger.Log("========================================");
            Core.Logger.Log($"Program started, args=[{string.Join(", ", args)}]");
            Core.Logger.Log($"ExePath={System.Reflection.Assembly.GetExecutingAssembly().Location}");
            Core.Logger.Log($"RegisteredPath={AppConfig.Instance.RegisteredPath}");

            // Parse command line arguments
            string execAction = null;
            string targetPath = null;

            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--exec" && i + 1 < args.Length)
                {
                    execAction = args[++i];
                }
                else if (args[i] == "--path" && i + 1 < args.Length)
                {
                    targetPath = args[++i];
                }
            }

            // --exec mode: execute action and exit
            if (!string.IsNullOrEmpty(execAction))
            {
                if (string.IsNullOrEmpty(targetPath))
                {
                    MessageBox.Show(
                        Lang.Get("msg_missing_path"),
                        Lang.Get("msg_error"),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 1;
                }

                var pluginManager = new PluginManager();
                pluginManager.LoadPlugins();
                var executor = new CommandExecutor(pluginManager);
                return executor.Execute(execAction, targetPath);
            }

            // GUI mode: single instance check
            const string mutexName = "AnShellOpenPP_SingleInstance";
            bool createdNew;
            _mutex = new Mutex(true, mutexName, out createdNew);

            if (!createdNew)
            {
                // Another instance is already running — activate it
                NativeMethods.BroadcastActivateMessage();
                return 0;
            }

            try
            {
                Application.Run(new MainForm());
            }
            finally
            {
                _mutex.ReleaseMutex();
                _mutex.Dispose();
            }

            return 0;
        }
    }

    internal static class NativeMethods
    {
        private static readonly int WM_SHOWAPP = RegisterWindowMessage("AnShellOpenPP_ShowApp");

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int RegisterWindowMessage(string message);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);

        public static int ActivateMessage => WM_SHOWAPP;

        public static void BroadcastActivateMessage()
        {
            PostMessage(HWND_BROADCAST, WM_SHOWAPP, IntPtr.Zero, IntPtr.Zero);
        }
    }
}
