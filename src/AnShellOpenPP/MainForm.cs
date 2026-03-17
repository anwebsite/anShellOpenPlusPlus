using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AnShellOpenPP.Core;
using AnShellOpenPP.I18n;
using AnShellOpenPP.Shell;

namespace AnShellOpenPP
{
    public class MainForm : Form
    {
        private PluginManager _pluginManager;
        private ShellRegistrar _registrar;
        private ListView _listView;
        private Button _btnInstall;
        private Button _btnUninstall;
        private Button _btnAdd;
        private Button _btnEdit;
        private Button _btnDelete;
        private Button _btnMoveUp;
        private Button _btnMoveDown;
        private Label _lblStatus;
        private ComboBox _cboLanguage;
        private Label _lblLanguage;
        private CheckBox _chkConfirmReregister;
        private CheckBox _chkEnableLog;

        public MainForm()
        {
            Logger.Log("=== MainForm constructor START ===");
            _pluginManager = new PluginManager();
            _registrar = new ShellRegistrar();
            Logger.Log("InitializeComponents...");
            InitializeComponents();
            Logger.Log("LoadPlugins...");
            LoadPlugins();
            Logger.Log("UpdateStatusLabel...");
            UpdateStatusLabel();
            Logger.Log("CheckPathChange...");
            CheckPathChange();
            Logger.Log("=== MainForm constructor END ===");
        }

        private void InitializeComponents()
        {
            Text = Lang.Get("title_main_window");
            Width = 680;
            Height = 520;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(600, 440);

            // ListView
            _listView = new ListView
            {
                Left = 12,
                Top = 12,
                Width = 520,
                Height = 340,
                View = View.Details,
                FullRowSelect = true,
                CheckBoxes = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            _listView.Columns.Add(Lang.Get("label_name"), 220);
            _listView.Columns.Add(Lang.Get("label_type"), 80);
            _listView.Columns.Add("", 200);
            _listView.ItemCheck += ListView_ItemCheck;
            Logger.Log("ListView ItemCheck handler attached");

            // Right-side buttons
            var btnLeft = 545;
            var btnWidth = 100;

            _btnAdd = new Button
            {
                Text = Lang.Get("btn_add"),
                Left = btnLeft, Top = 12, Width = btnWidth,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _btnAdd.Click += BtnAdd_Click;

            _btnEdit = new Button
            {
                Text = Lang.Get("btn_edit"),
                Left = btnLeft, Top = 44, Width = btnWidth,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _btnEdit.Click += BtnEdit_Click;

            _btnDelete = new Button
            {
                Text = Lang.Get("btn_delete"),
                Left = btnLeft, Top = 76, Width = btnWidth,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _btnDelete.Click += BtnDelete_Click;

            _btnMoveUp = new Button
            {
                Text = Lang.Get("btn_move_up"),
                Left = btnLeft, Top = 120, Width = btnWidth,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _btnMoveUp.Click += BtnMoveUp_Click;

            _btnMoveDown = new Button
            {
                Text = Lang.Get("btn_move_down"),
                Left = btnLeft, Top = 152, Width = btnWidth,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _btnMoveDown.Click += BtnMoveDown_Click;

            // Bottom area
            _btnInstall = new Button
            {
                Text = Lang.Get("btn_install"),
                Left = 12, Top = 365, Width = 130, Height = 32,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            _btnInstall.Click += BtnInstall_Click;

            _btnUninstall = new Button
            {
                Text = Lang.Get("btn_uninstall"),
                Left = 150, Top = 365, Width = 130, Height = 32,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            _btnUninstall.Click += BtnUninstall_Click;

            _lblStatus = new Label
            {
                Left = 290, Top = 372, AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };

            _lblLanguage = new Label
            {
                Text = Lang.Get("label_language") + ":",
                Left = 445, Top = 372, AutoSize = true,
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom
            };

            _cboLanguage = new ComboBox
            {
                Left = 505, Top = 368, Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom
            };
            foreach (var lang in Lang.SupportedLanguages)
                _cboLanguage.Items.Add(Lang.GetLanguageDisplayName(lang));
            var currentIdx = Array.IndexOf(Lang.SupportedLanguages, Lang.CurrentLanguage);
            if (currentIdx >= 0)
                _cboLanguage.SelectedIndex = currentIdx;
            _cboLanguage.SelectedIndexChanged += CboLanguage_SelectedIndexChanged;

            // Options checkboxes
            _chkConfirmReregister = new CheckBox
            {
                Text = Lang.Get("label_confirm_reregister"),
                Left = 12, Top = 405, AutoSize = true,
                Checked = AppConfig.Instance.ConfirmReregister,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            _chkConfirmReregister.CheckedChanged += (s, ev) =>
            {
                AppConfig.Instance.ConfirmReregister = _chkConfirmReregister.Checked;
                AppConfig.Instance.Save();
            };

            _chkEnableLog = new CheckBox
            {
                Text = Lang.Get("label_enable_log"),
                Left = 220, Top = 405, AutoSize = true,
                Checked = AppConfig.Instance.EnableLog,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            _chkEnableLog.CheckedChanged += (s, ev) =>
            {
                AppConfig.Instance.EnableLog = _chkEnableLog.Checked;
                AppConfig.Instance.Save();
            };

            Controls.AddRange(new Control[]
            {
                _listView, _btnAdd, _btnEdit, _btnDelete,
                _btnMoveUp, _btnMoveDown,
                _btnInstall, _btnUninstall, _lblStatus,
                _lblLanguage, _cboLanguage,
                _chkConfirmReregister, _chkEnableLog
            });
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.ActivateMessage)
            {
                if (WindowState == FormWindowState.Minimized)
                    WindowState = FormWindowState.Normal;
                Activate();
            }
            base.WndProc(ref m);
        }

        private void LoadPlugins()
        {
            _pluginManager.LoadPlugins();
            Logger.Log($"Loaded {_pluginManager.Plugins.Count} plugins");
            RefreshListView();
        }

        private void RefreshListView()
        {
            Logger.Log("RefreshListView START - detaching ItemCheck");
            _listView.ItemCheck -= ListView_ItemCheck;
            _listView.Items.Clear();
            foreach (var plugin in _pluginManager.Plugins)
            {
                var typeText = plugin.Action.Type == "built-in"
                    ? Lang.Get("label_type_builtin")
                    : Lang.Get("label_type_command");
                var item = new ListViewItem(new[] { plugin.GetLocalizedTitle(), typeText, plugin.Name });
                item.Checked = plugin.Enabled;
                item.Tag = plugin;
                _listView.Items.Add(item);
            }
            _listView.ItemCheck += ListView_ItemCheck;
            Logger.Log("RefreshListView END - reattached ItemCheck");
        }

        private void UpdateStatusLabel()
        {
            var installed = _registrar.IsInstalled();
            Logger.Log($"UpdateStatusLabel: installed={installed}");
            _lblStatus.Text = installed
                ? "● " + Lang.Get("label_status_installed")
                : "○ " + Lang.Get("label_status_not_installed");
            _lblStatus.ForeColor = installed ? Color.Green : Color.Gray;
        }

        private void CheckPathChange()
        {
            var registeredPath = AppConfig.Instance.RegisteredPath;
            Logger.Log($"CheckPathChange: registeredPath={registeredPath}");
            if (string.IsNullOrEmpty(registeredPath))
            {
                Logger.Log("CheckPathChange: no registered path, skipping");
                return;
            }

            var currentPath = Assembly.GetExecutingAssembly().Location;
            Logger.Log($"CheckPathChange: currentPath={currentPath}");
            if (!string.Equals(registeredPath, currentPath, StringComparison.OrdinalIgnoreCase))
            {
                Logger.Log("CheckPathChange: PATH MISMATCH - showing dialog");
                var result = MessageBox.Show(
                    Lang.Get("msg_path_changed"),
                    Lang.Get("msg_path_changed_title"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                Logger.Log($"CheckPathChange: user chose {result}");
                if (result == DialogResult.Yes)
                {
                    DoInstall();
                }
            }
            else
            {
                Logger.Log("CheckPathChange: paths match, no action needed");
            }
        }

        private void BtnInstall_Click(object sender, EventArgs e)
        {
            Logger.Log("BtnInstall_Click");
            DoInstall();
        }

        private void DoInstall(bool silent = false)
        {
            try
            {
                var exePath = Assembly.GetExecutingAssembly().Location;
                Logger.Log($"DoInstall: exePath={exePath}, silent={silent}");
                _registrar.Install(_pluginManager.GetEnabledPlugins(), exePath);

                var scriptGen = new UninstallScriptGenerator();
                scriptGen.Generate(Path.GetDirectoryName(exePath));

                Logger.Log("DoInstall: success");
                if (!silent)
                {
                    MessageBox.Show(Lang.Get("msg_install_success"), Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                UpdateStatusLabel();
            }
            catch (Exception ex)
            {
                Logger.Log($"DoInstall: FAILED - {ex.Message}");
                MessageBox.Show(Lang.Get("msg_install_failed", ex.Message), Lang.Get("msg_error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUninstall_Click(object sender, EventArgs e)
        {
            Logger.Log("BtnUninstall_Click");
            try
            {
                _registrar.Uninstall();
                new UninstallScriptGenerator().CleanupAppData();
                Logger.Log("Uninstall: success");
                MessageBox.Show(Lang.Get("msg_uninstall_success"), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateStatusLabel();
            }
            catch (Exception ex)
            {
                Logger.Log($"Uninstall: FAILED - {ex.Message}");
                MessageBox.Show(Lang.Get("msg_uninstall_failed", ex.Message), Lang.Get("msg_error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Logger.Log("BtnAdd_Click");
            var editForm = new EditCommandForm(null);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var plugin = editForm.GetPlugin();
                _pluginManager.AddCustomPlugin(plugin);
                _pluginManager.SaveOrder();
                RefreshListView();
                OfferReregister();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            Logger.Log("BtnEdit_Click");
            if (_listView.SelectedItems.Count == 0) return;
            var plugin = (PluginInfo)_listView.SelectedItems[0].Tag;
            var editForm = new EditCommandForm(plugin);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                editForm.ApplyTo(plugin);
                _pluginManager.UpdatePlugin(plugin);
                RefreshListView();
                OfferReregister();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            Logger.Log("BtnDelete_Click");
            if (_listView.SelectedItems.Count == 0) return;
            var plugin = (PluginInfo)_listView.SelectedItems[0].Tag;

            if (plugin.Action.Type == "built-in")
            {
                MessageBox.Show(Lang.Get("msg_cannot_delete_builtin"), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                Lang.Get("msg_confirm_delete", plugin.GetLocalizedTitle()),
                Lang.Get("msg_confirm_delete_title"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _pluginManager.DeletePlugin(plugin);
                _pluginManager.SaveOrder();
                RefreshListView();
                OfferReregister();
            }
        }

        private void BtnMoveUp_Click(object sender, EventArgs e)
        {
            Logger.Log("BtnMoveUp_Click");
            if (_listView.SelectedIndices.Count == 0) return;
            var idx = _listView.SelectedIndices[0];
            if (idx <= 0) return;
            _pluginManager.MoveUp(idx);
            _pluginManager.SaveOrder();
            RefreshListView();
            _listView.Items[idx - 1].Selected = true;
        }

        private void BtnMoveDown_Click(object sender, EventArgs e)
        {
            Logger.Log("BtnMoveDown_Click");
            if (_listView.SelectedIndices.Count == 0) return;
            var idx = _listView.SelectedIndices[0];
            if (idx >= _listView.Items.Count - 1) return;
            _pluginManager.MoveDown(idx);
            _pluginManager.SaveOrder();
            RefreshListView();
            _listView.Items[idx + 1].Selected = true;
        }

        private void ListView_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            Logger.Log($"ListView_ItemCheck: index={e.Index}, oldValue={e.CurrentValue}, newValue={e.NewValue}");
            // Use BeginInvoke to get the new value after the check state is applied
            BeginInvoke(new Action(() =>
            {
                if (e.Index < 0 || e.Index >= _listView.Items.Count) return;
                var plugin = (PluginInfo)_listView.Items[e.Index].Tag;
                var enabled = e.NewValue == CheckState.Checked;
                // Skip if no actual change (e.g. deferred events from initial load)
                if (plugin.Enabled == enabled)
                {
                    Logger.Log($"ListView_ItemCheck BeginInvoke: plugin={plugin.Name} already enabled={enabled}, skipping");
                    return;
                }
                Logger.Log($"ListView_ItemCheck BeginInvoke: plugin={plugin.Name}, enabled {plugin.Enabled} -> {enabled}");
                _pluginManager.SetEnabled(plugin.Name, enabled);
                OfferReregister();
            }));
        }

        private void CboLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            var idx = _cboLanguage.SelectedIndex;
            if (idx < 0 || idx >= Lang.SupportedLanguages.Length) return;
            var newLang = Lang.SupportedLanguages[idx];
            if (newLang == Lang.CurrentLanguage) return;

            Logger.Log($"CboLanguage_SelectedIndexChanged: switching to {newLang}");
            Lang.SwitchLanguage(newLang);
            AppConfig.Instance.Language = newLang;
            AppConfig.Instance.Save();

            // Rebuild UI with new language
            Controls.Clear();
            InitializeComponents();
            RefreshListView();
            UpdateStatusLabel();

            if (_registrar.IsInstalled())
            {
                MessageBox.Show(Lang.Get("msg_reregister_lang_hint"), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OfferReregister()
        {
            Logger.Log("OfferReregister called");
            if (!_registrar.IsInstalled())
            {
                Logger.Log("OfferReregister: not installed, skipping");
                return;
            }
            if (AppConfig.Instance.ConfirmReregister)
            {
                Logger.Log("OfferReregister: showing confirm dialog");
                var result = MessageBox.Show(
                    Lang.Get("msg_reregister_hint"),
                    Lang.Get("msg_reregister_title"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                Logger.Log($"OfferReregister: user chose {result}");
                if (result == DialogResult.Yes)
                    DoInstall();
            }
            else
            {
                Logger.Log("OfferReregister: auto re-registering");
                DoInstall(silent: true);
            }
        }
    }
}
