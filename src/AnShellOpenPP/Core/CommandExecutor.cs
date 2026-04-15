using System;
using System.Diagnostics;
using System.Windows.Forms;
using AnShellOpenPP.Actions;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Core
{
    public class CommandExecutor
    {
        private readonly PluginManager _pluginManager;

        public CommandExecutor(PluginManager pluginManager)
        {
            _pluginManager = pluginManager;
        }

        public int Execute(string pluginName, string targetPath)
        {
            Logger.Log($"CommandExecutor.Execute: plugin={pluginName}, targetPath={targetPath}");
            var plugin = _pluginManager.GetPlugin(pluginName);
            if (plugin == null)
            {
                MessageBox.Show(
                    Lang.Get("msg_unknown_plugin", pluginName),
                    Lang.Get("msg_error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }

            try
            {
                if (plugin.Action.Type == "built-in")
                {
                    return ExecuteBuiltIn(plugin.Action.Handler, targetPath);
                }
                else if (plugin.Action.Type == "command")
                {
                    return ExecuteCommand(plugin, targetPath);
                }
                else
                {
                    MessageBox.Show(
                        $"Unknown action type: {plugin.Action.Type}",
                        Lang.Get("msg_error"),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    Lang.Get("msg_error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }

        private int ExecuteBuiltIn(string handler, string targetPath)
        {
            IAction action = null;
            switch (handler)
            {
                case "CopyPath": action = new CopyPathAction(); break;
                case "CopyShortPath": action = new CopyShortPathAction(); break;
                case "OpenTerminal": action = new OpenTerminalAction(); break;
                case "RunWithArgs": action = new RunWithArgsAction(); break;
                case "FileHash": action = new FileHashAction(); break;
                case "RegisterDll": action = new RegisterDllAction(); break;
                case "UnregisterDll": action = new UnregisterDllAction(); break;
                case "FileAttribute": action = new FileAttributeAction(); break;
                case "FileTimestamp": action = new FileTimestampAction(); break;
                case "CopyShortcutTarget": action = new CopyShortcutTargetAction(); break;
                case "LocateShortcutTarget": action = new LocateShortcutTargetAction(); break;
                case "OpenCmd": action = new OpenCmdAction(); break;
                case "OpenPowerShell": action = new OpenPowerShellAction(); break;
                case "OpenWsl": action = new OpenWslAction(); break;
                default:
                    MessageBox.Show(
                        $"Unknown handler: {handler}",
                        Lang.Get("msg_error"),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 1;
            }
            action.Execute(targetPath);
            return 0;
        }

        private int ExecuteCommand(PluginInfo plugin, string targetPath)
        {
            var program = VariableExpander.Expand(plugin.Action.Program, targetPath);
            var arguments = VariableExpander.Expand(plugin.Action.Arguments, targetPath);
            var workingDir = VariableExpander.Expand(plugin.Action.WorkingDirectory, targetPath);

            var psi = new ProcessStartInfo
            {
                FileName = program,
                Arguments = arguments,
                UseShellExecute = true
            };
            if (!string.IsNullOrEmpty(workingDir))
                psi.WorkingDirectory = workingDir;

            Process.Start(psi);
            return 0;
        }
    }
}
