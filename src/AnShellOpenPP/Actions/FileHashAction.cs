using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class FileHashAction : IAction
    {
        public void Execute(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath) || !File.Exists(targetPath))
                return;

            string md5, sha1, sha256;
            using (var stream = File.OpenRead(targetPath))
            {
                md5 = ComputeHash(MD5.Create(), stream);
                stream.Position = 0;
                sha1 = ComputeHash(SHA1.Create(), stream);
                stream.Position = 0;
                sha256 = ComputeHash(SHA256.Create(), stream);
            }

            ShowHashDialog(targetPath, md5, sha1, sha256);
        }

        private string ComputeHash(HashAlgorithm algorithm, Stream stream)
        {
            using (algorithm)
            {
                var hash = algorithm.ComputeHash(stream);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        private void ShowHashDialog(string filePath, string md5, string sha1, string sha256)
        {
            var form = new Form
            {
                Text = Lang.Get("msg_hash_title"),
                Width = 550,
                Height = 280,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var y = 15;
            var fileLabel = new Label
            {
                Left = 12, Top = y, AutoSize = true,
                Text = Path.GetFileName(filePath),
                Font = new Font(form.Font, FontStyle.Bold)
            };
            form.Controls.Add(fileLabel);
            y += 30;

            AddHashRow(form, ref y, Lang.Get("label_hash_md5"), md5);
            AddHashRow(form, ref y, Lang.Get("label_hash_sha1"), sha1);
            AddHashRow(form, ref y, Lang.Get("label_hash_sha256"), sha256);

            y += 10;
            var btnClose = new Button
            {
                Text = Lang.Get("btn_ok"),
                Left = 440,
                Top = y,
                Width = 75,
                DialogResult = DialogResult.OK
            };
            form.Controls.Add(btnClose);
            form.AcceptButton = btnClose;
            form.Height = y + 70;
            form.ShowDialog();
        }

        private void AddHashRow(Form form, ref int y, string label, string value)
        {
            var lbl = new Label { Left = 12, Top = y + 3, Text = label + ":", AutoSize = true, Width = 55 };
            var txt = new TextBox { Left = 75, Top = y, Width = 380, Text = value, ReadOnly = true };
            var btn = new Button
            {
                Text = Lang.Get("btn_copy"),
                Left = 462,
                Top = y - 1,
                Width = 55,
                Height = 25
            };
            var val = value;
            btn.Click += (s, e) => { Clipboard.SetText(val); };
            form.Controls.AddRange(new Control[] { lbl, txt, btn });
            y += 32;
        }
    }
}
