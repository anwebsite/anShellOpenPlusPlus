using System;
using System.IO;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class FileAttributeAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            var attrs = File.GetAttributes(targetPath);

            var form = new Form
            {
                Text = Lang.Get("msg_attributes_title"),
                Width = 300,
                Height = 220,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var fileLabel = new Label
            {
                Left = 12, Top = 10, AutoSize = true,
                Text = Path.GetFileName(targetPath),
                Font = new System.Drawing.Font(form.Font, System.Drawing.FontStyle.Bold)
            };

            var chkReadOnly = new CheckBox
            {
                Left = 12, Top = 40, Text = Lang.Get("label_readonly"),
                Checked = (attrs & FileAttributes.ReadOnly) != 0, AutoSize = true
            };
            var chkHidden = new CheckBox
            {
                Left = 12, Top = 65, Text = Lang.Get("label_hidden"),
                Checked = (attrs & FileAttributes.Hidden) != 0, AutoSize = true
            };
            var chkSystem = new CheckBox
            {
                Left = 12, Top = 90, Text = Lang.Get("label_system"),
                Checked = (attrs & FileAttributes.System) != 0, AutoSize = true
            };
            var chkArchive = new CheckBox
            {
                Left = 12, Top = 115, Text = Lang.Get("label_archive"),
                Checked = (attrs & FileAttributes.Archive) != 0, AutoSize = true
            };

            var btnOk = new Button
            {
                Text = Lang.Get("btn_ok"), Left = 110, Top = 148,
                Width = 75, DialogResult = DialogResult.OK
            };
            var btnCancel = new Button
            {
                Text = Lang.Get("btn_cancel"), Left = 195, Top = 148,
                Width = 75, DialogResult = DialogResult.Cancel
            };

            form.Controls.AddRange(new Control[] { fileLabel, chkReadOnly, chkHidden, chkSystem, chkArchive, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            if (form.ShowDialog() == DialogResult.OK)
            {
                var newAttrs = attrs;
                newAttrs = SetFlag(newAttrs, FileAttributes.ReadOnly, chkReadOnly.Checked);
                newAttrs = SetFlag(newAttrs, FileAttributes.Hidden, chkHidden.Checked);
                newAttrs = SetFlag(newAttrs, FileAttributes.System, chkSystem.Checked);
                newAttrs = SetFlag(newAttrs, FileAttributes.Archive, chkArchive.Checked);
                File.SetAttributes(targetPath, newAttrs);
            }
        }

        private FileAttributes SetFlag(FileAttributes attrs, FileAttributes flag, bool set)
        {
            return set ? (attrs | flag) : (attrs & ~flag);
        }
    }
}
