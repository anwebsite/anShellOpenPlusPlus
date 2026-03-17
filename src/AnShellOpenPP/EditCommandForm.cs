using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AnShellOpenPP.Core;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP
{
    public class EditCommandForm : Form
    {
        private TextBox _txtTitle;
        private TextBox _txtTitleEn;
        private TextBox _txtProgram;
        private TextBox _txtArguments;
        private TextBox _txtWorkingDir;
        private TextBox _txtIcon;
        private CheckBox _chkFile;
        private CheckBox _chkFolder;
        private Button _btnBrowseProgram;
        private Button _btnBrowseIcon;
        private Button _btnOk;
        private Button _btnCancel;

        private readonly bool _isBuiltIn;
        private readonly PluginInfo _existingPlugin;

        public EditCommandForm(PluginInfo plugin)
        {
            _existingPlugin = plugin;
            _isBuiltIn = plugin?.Action?.Type == "built-in";
            InitializeComponents();

            if (plugin != null)
            {
                Text = Lang.Get("title_edit_command");
                _txtTitle.Text = plugin.Title;
                _txtTitleEn.Text = plugin.TitleEn;

                if (plugin.Action.Type == "command")
                {
                    _txtProgram.Text = plugin.Action.Program ?? "";
                    _txtArguments.Text = plugin.Action.Arguments ?? "";
                    _txtWorkingDir.Text = plugin.Action.WorkingDirectory ?? "";
                }

                _txtIcon.Text = plugin.Icon ?? "";

                if (plugin.Context != null)
                {
                    _chkFile.Checked = plugin.Context.Targets.Contains("file");
                    _chkFolder.Checked = plugin.Context.Targets.Contains("folder");
                }

                if (_isBuiltIn)
                {
                    _txtProgram.Enabled = false;
                    _txtArguments.Enabled = false;
                    _txtWorkingDir.Enabled = false;
                    _btnBrowseProgram.Enabled = false;
                }
            }
            else
            {
                Text = Lang.Get("title_add_command");
                _chkFile.Checked = true;
                _chkFolder.Checked = true;
            }
        }

        private void InitializeComponents()
        {
            Width = 480;
            Height = 380;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            var y = 15;
            var inputLeft = 105;
            var inputWidth = 340;

            // Title
            AddLabel(Lang.Get("label_title") + ":", 12, y);
            _txtTitle = AddTextBox(inputLeft, y, inputWidth);
            y += 30;

            // Title EN
            AddLabel(Lang.Get("label_title_en") + ":", 12, y);
            _txtTitleEn = AddTextBox(inputLeft, y, inputWidth);
            y += 30;

            // Program
            AddLabel(Lang.Get("label_program") + ":", 12, y);
            _txtProgram = AddTextBox(inputLeft, y, inputWidth - 35);
            _btnBrowseProgram = new Button
            {
                Text = "...",
                Left = inputLeft + inputWidth - 30,
                Top = y - 1,
                Width = 30,
                Height = 25
            };
            _btnBrowseProgram.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "Executable|*.exe|All files|*.*" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                        _txtProgram.Text = ofd.FileName;
                }
            };
            Controls.Add(_btnBrowseProgram);
            y += 30;

            // Arguments
            AddLabel(Lang.Get("label_arguments") + ":", 12, y);
            _txtArguments = AddTextBox(inputLeft, y, inputWidth);
            y += 30;

            // Working Directory
            AddLabel(Lang.Get("label_working_dir") + ":", 12, y);
            _txtWorkingDir = AddTextBox(inputLeft, y, inputWidth);
            y += 30;

            // Icon
            AddLabel(Lang.Get("label_icon") + ":", 12, y);
            _txtIcon = AddTextBox(inputLeft, y, inputWidth - 35);
            _btnBrowseIcon = new Button
            {
                Text = "...",
                Left = inputLeft + inputWidth - 30,
                Top = y - 1,
                Width = 30,
                Height = 25
            };
            _btnBrowseIcon.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "Icon files|*.ico|All files|*.*" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                        _txtIcon.Text = ofd.FileName;
                }
            };
            Controls.Add(_btnBrowseIcon);
            y += 30;

            // Targets
            AddLabel(Lang.Get("label_targets") + ":", 12, y);
            _chkFile = new CheckBox
            {
                Text = Lang.Get("label_target_file"),
                Left = inputLeft,
                Top = y,
                AutoSize = true
            };
            _chkFolder = new CheckBox
            {
                Text = Lang.Get("label_target_folder"),
                Left = inputLeft + 80,
                Top = y,
                AutoSize = true
            };
            Controls.Add(_chkFile);
            Controls.Add(_chkFolder);
            y += 30;

            // Variables help
            var helpLabel = new Label
            {
                Left = 12,
                Top = y,
                AutoSize = true,
                ForeColor = Color.Gray,
                Text = "Variables: %path% %dir% %file% %filename% %ext%"
            };
            Controls.Add(helpLabel);
            y += 25;

            // Buttons
            _btnOk = new Button
            {
                Text = Lang.Get("btn_ok"),
                Left = 300,
                Top = y,
                Width = 75,
                DialogResult = DialogResult.OK
            };
            _btnCancel = new Button
            {
                Text = Lang.Get("btn_cancel"),
                Left = 385,
                Top = y,
                Width = 75,
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(_btnOk);
            Controls.Add(_btnCancel);
            AcceptButton = _btnOk;
            CancelButton = _btnCancel;

            Height = y + 75;
        }

        private Label AddLabel(string text, int x, int y)
        {
            var label = new Label { Left = x, Top = y + 3, Text = text, AutoSize = true };
            Controls.Add(label);
            return label;
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var textBox = new TextBox { Left = x, Top = y, Width = width };
            Controls.Add(textBox);
            return textBox;
        }

        public PluginInfo GetPlugin()
        {
            var name = GenerateName(_txtTitleEn.Text, _txtTitle.Text);
            var targets = new System.Collections.Generic.List<string>();
            if (_chkFile.Checked) targets.Add("file");
            if (_chkFolder.Checked) targets.Add("folder");

            return new PluginInfo
            {
                Name = name,
                Title = _txtTitle.Text,
                TitleEn = _txtTitleEn.Text,
                Version = "1.0.0",
                Author = "user",
                Icon = string.IsNullOrWhiteSpace(_txtIcon.Text) ? null : _txtIcon.Text,
                Context = new PluginContext
                {
                    Targets = targets,
                    Extensions = new System.Collections.Generic.List<string> { "*" }
                },
                Action = new PluginAction
                {
                    Type = "command",
                    Program = _txtProgram.Text,
                    Arguments = _txtArguments.Text,
                    WorkingDirectory = _txtWorkingDir.Text
                }
            };
        }

        public void ApplyTo(PluginInfo plugin)
        {
            plugin.Title = _txtTitle.Text;
            plugin.TitleEn = _txtTitleEn.Text;
            plugin.Icon = string.IsNullOrWhiteSpace(_txtIcon.Text) ? null : _txtIcon.Text;

            var targets = new System.Collections.Generic.List<string>();
            if (_chkFile.Checked) targets.Add("file");
            if (_chkFolder.Checked) targets.Add("folder");
            plugin.Context.Targets = targets;

            if (!_isBuiltIn)
            {
                plugin.Action.Program = _txtProgram.Text;
                plugin.Action.Arguments = _txtArguments.Text;
                plugin.Action.WorkingDirectory = _txtWorkingDir.Text;
            }
        }

        private string GenerateName(string titleEn, string titleZh)
        {
            var source = !string.IsNullOrWhiteSpace(titleEn) ? titleEn : titleZh;
            if (string.IsNullOrWhiteSpace(source))
                source = "custom-" + DateTime.Now.Ticks;
            // Convert to kebab-case
            var name = Regex.Replace(source.ToLower().Trim(), @"[^a-z0-9]+", "-").Trim('-');
            if (string.IsNullOrEmpty(name))
                name = "custom-" + DateTime.Now.Ticks;
            return name;
        }
    }
}
