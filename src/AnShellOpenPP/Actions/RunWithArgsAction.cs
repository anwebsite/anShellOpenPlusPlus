using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class RunWithArgsAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            var args = ShowInputDialog(
                Lang.Get("label_run_args_prompt"),
                Lang.Get("msg_run_with_args_title"));

            if (args == null) return; // Cancelled

            Process.Start(new ProcessStartInfo
            {
                FileName = targetPath,
                Arguments = args,
                UseShellExecute = true
            });
        }

        private string ShowInputDialog(string prompt, string title)
        {
            var form = new Form
            {
                Text = title,
                Width = 450,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var label = new Label { Left = 12, Top = 15, Text = prompt, AutoSize = true };
            var textBox = new TextBox { Left = 12, Top = 38, Width = 410 };
            var btnOk = new Button
            {
                Text = Lang.Get("btn_ok"),
                Left = 260,
                Top = 75,
                Width = 75,
                DialogResult = DialogResult.OK
            };
            var btnCancel = new Button
            {
                Text = Lang.Get("btn_cancel"),
                Left = 345,
                Top = 75,
                Width = 75,
                DialogResult = DialogResult.Cancel
            };

            form.Controls.AddRange(new Control[] { label, textBox, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            return form.ShowDialog() == DialogResult.OK ? textBox.Text : null;
        }
    }
}
