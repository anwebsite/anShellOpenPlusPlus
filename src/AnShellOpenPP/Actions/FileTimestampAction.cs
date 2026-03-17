using System;
using System.IO;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class FileTimestampAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return;

            var isDir = Directory.Exists(targetPath);
            DateTime created, modified, accessed;

            if (isDir)
            {
                var di = new DirectoryInfo(targetPath);
                created = di.CreationTime;
                modified = di.LastWriteTime;
                accessed = di.LastAccessTime;
            }
            else
            {
                var fi = new FileInfo(targetPath);
                created = fi.CreationTime;
                modified = fi.LastWriteTime;
                accessed = fi.LastAccessTime;
            }

            var form = new Form
            {
                Text = Lang.Get("msg_timestamps_title"),
                Width = 380,
                Height = 230,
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

            var y = 38;
            var lblCreated = new Label { Left = 12, Top = y + 3, Text = Lang.Get("label_created_time") + ":", AutoSize = true };
            var dtpCreated = new DateTimePicker
            {
                Left = 110, Top = y, Width = 240,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm:ss",
                Value = created
            };
            y += 30;

            var lblModified = new Label { Left = 12, Top = y + 3, Text = Lang.Get("label_modified_time") + ":", AutoSize = true };
            var dtpModified = new DateTimePicker
            {
                Left = 110, Top = y, Width = 240,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm:ss",
                Value = modified
            };
            y += 30;

            var lblAccessed = new Label { Left = 12, Top = y + 3, Text = Lang.Get("label_accessed_time") + ":", AutoSize = true };
            var dtpAccessed = new DateTimePicker
            {
                Left = 110, Top = y, Width = 240,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm:ss",
                Value = accessed
            };
            y += 35;

            var btnOk = new Button
            {
                Text = Lang.Get("btn_ok"), Left = 190, Top = y,
                Width = 75, DialogResult = DialogResult.OK
            };
            var btnCancel = new Button
            {
                Text = Lang.Get("btn_cancel"), Left = 275, Top = y,
                Width = 75, DialogResult = DialogResult.Cancel
            };

            form.Controls.AddRange(new Control[] {
                fileLabel, lblCreated, dtpCreated, lblModified, dtpModified,
                lblAccessed, dtpAccessed, btnOk, btnCancel
            });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            if (form.ShowDialog() == DialogResult.OK)
            {
                if (isDir)
                {
                    Directory.SetCreationTime(targetPath, dtpCreated.Value);
                    Directory.SetLastWriteTime(targetPath, dtpModified.Value);
                    Directory.SetLastAccessTime(targetPath, dtpAccessed.Value);
                }
                else
                {
                    File.SetCreationTime(targetPath, dtpCreated.Value);
                    File.SetLastWriteTime(targetPath, dtpModified.Value);
                    File.SetLastAccessTime(targetPath, dtpAccessed.Value);
                }
            }
        }
    }
}
