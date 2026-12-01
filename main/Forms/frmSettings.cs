using client.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace client.Forms
{
    public partial class frmSettings : Form
    {
        private readonly frmClient clientForm;

        public frmSettings(frmClient client)
        {
            clientForm = client;
            InitializeComponent();
            if (clientForm?.Icon != null)
                this.Icon = clientForm.Icon;

            ApplyLocalization();
            LoadFromSettings();
            ApplyTheme();
        }

        private void ApplyLocalization()
        {
            this.Text = Localization.T("settings_title");
            lblSectionGeneral.Text = Localization.T("settings_section_general");
            lblTheme.Text = Localization.T("settings_theme");
            lblCardClick.Text = Localization.T("settings_card_click");
            chkCheckUpdates.Text = Localization.T("settings_check_updates");
            cmdCheckUpdatesNow.Text = Localization.T("btn_check_updates_now");

            lblSectionDefaults.Text = Localization.T("settings_section_defaults");
            chkDefaultAllowOpenAll.Text = Localization.T("chk_allow_open_all");
            chkDefaultActivateRunning.Text = Localization.T("chk_activate_running");
            chkDefaultShowLabels.Text = Localization.T("chk_show_labels");
            lblDefaultIconSize.Text = Localization.T("lbl_icon_size");

            lblSectionMaintenance.Text = Localization.T("settings_section_maintenance");
            cmdRebuildIconCache.Text = Localization.T("btn_rebuild_icon_cache");
            cmdClearJit.Text = Localization.T("btn_clear_jit");
            cmdExportBackup.Text = Localization.T("backup_export_title");
            cmdRestoreBackup.Text = Localization.T("backup_restore_title");
            cmdSaveSettings.Text = Localization.T("btn_save");
            cmdCancelSettings.Text = Localization.T("btn_cancel");

            int themeIdx = cmbTheme.SelectedIndex;
            cmbTheme.Items.Clear();
            cmbTheme.Items.AddRange(new object[]
            {
                Localization.T("theme_dark"),
                Localization.T("theme_light")
            });
            if (themeIdx >= 0 && themeIdx < cmbTheme.Items.Count)
                cmbTheme.SelectedIndex = themeIdx;

            int clickIdx = cmbCardClick.SelectedIndex;
            cmbCardClick.Items.Clear();
            cmbCardClick.Items.AddRange(new object[]
            {
                Localization.T("card_click_folder"),
                Localization.T("card_click_preview"),
                Localization.T("card_click_edit")
            });
            if (clickIdx >= 0 && clickIdx < cmbCardClick.Items.Count)
                cmbCardClick.SelectedIndex = clickIdx;

            int sizeIdx = cmbDefaultIconSize.SelectedIndex;
            cmbDefaultIconSize.Items.Clear();
            cmbDefaultIconSize.Items.AddRange(new object[]
            {
                Localization.T("size_compact"),
                Localization.T("size_medium"),
                Localization.T("size_large")
            });
            if (sizeIdx >= 0 && sizeIdx < cmbDefaultIconSize.Items.Count)
                cmbDefaultIconSize.SelectedIndex = sizeIdx;
        }

        private void LoadFromSettings()
        {
            AppSettings s = AppSettings.Current;
            cmbTheme.SelectedIndex = s.IsLightTheme ? 1 : 0;
            cmbCardClick.SelectedIndex = Math.Max(0, Math.Min(2, s.CardClickAction));
            chkCheckUpdates.Checked = s.CheckUpdatesOnStartup;

            chkDefaultAllowOpenAll.Checked = s.DefaultAllowOpenAll;
            chkDefaultActivateRunning.Checked = s.DefaultActivateRunningWindow;
            chkDefaultShowLabels.Checked = s.DefaultShowLabels;
            cmbDefaultIconSize.SelectedIndex = Math.Max(0, Math.Min(2, s.DefaultIconSizeMode));
        }

        public void ApplyTheme()
        {
            bool isLight = AppSettings.Current.IsLightTheme;
            Color formBg = isLight ? Color.FromArgb(245, 245, 247) : Color.FromArgb(24, 24, 24);
            Color fg = isLight ? Color.FromArgb(30, 30, 30) : Color.White;
            Color dividerColor = isLight ? Color.FromArgb(210, 210, 215) : Color.FromArgb(64, 64, 64);
            Color inputBg = isLight ? Color.White : Color.FromArgb(34, 34, 34);
            Color secBtnBg = isLight ? Color.FromArgb(230, 232, 236) : Color.FromArgb(45, 45, 45);
            Color secBtnBorder = isLight ? Color.FromArgb(190, 194, 200) : Color.FromArgb(78, 78, 78);

            this.BackColor = formBg;
            foreach (Label lbl in new[]
            {
                lblSectionGeneral, lblTheme, lblCardClick,
                lblSectionDefaults, lblDefaultIconSize, lblSectionMaintenance
            })
            {
                lbl.ForeColor = fg;
            }

            foreach (CheckBox chk in new[]
            {
                chkCheckUpdates, chkDefaultAllowOpenAll, chkDefaultActivateRunning, chkDefaultShowLabels
            })
            {
                chk.ForeColor = fg;
            }

            foreach (Label div in new[] { lblDividerGeneral, lblDividerDefaults, lblDividerMaintenance })
            {
                div.BackColor = dividerColor;
            }

            foreach (ComboBox cmb in new[] { cmbTheme, cmbCardClick, cmbDefaultIconSize })
            {
                cmb.BackColor = inputBg;
                cmb.ForeColor = fg;
            }

            foreach (ModernButton btn in new[]
            {
                cmdCheckUpdatesNow, cmdRebuildIconCache, cmdClearJit,
                cmdExportBackup, cmdRestoreBackup, cmdCancelSettings
            })
            {
                btn.BackColor = secBtnBg;
                btn.BorderColor = secBtnBorder;
                btn.ForeColor = fg;
            }
        }

        private async void cmdCheckUpdatesNow_Click(object sender, EventArgs e)
        {
            if (clientForm == null)
                return;

            cmdCheckUpdatesNow.Enabled = false;
            try
            {
                await clientForm.CheckForUpdatesManualAsync(this);
            }
            finally
            {
                if (!this.IsDisposed)
                    cmdCheckUpdatesNow.Enabled = true;
            }
        }

        private void cmdRebuildIconCache_Click(object sender, EventArgs e)
        {
            int count = BackupManager.RebuildAllIconCaches();
            clientForm?.Reload();
            MessageBox.Show(this, Localization.F("msg_icon_cache_rebuilt", count), Localization.T("settings_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmdClearJit_Click(object sender, EventArgs e)
        {
            int count = BackupManager.ClearJitProfiles();
            MessageBox.Show(this, Localization.F("msg_jit_cleared", count), Localization.T("settings_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmdExportBackup_Click(object sender, EventArgs e)
        {
            clientForm?.ExportFullBackup(this);
        }

        private void cmdRestoreBackup_Click(object sender, EventArgs e)
        {
            if (clientForm != null && clientForm.RestoreFullBackup(this))
            {
                ApplyLocalization();
                LoadFromSettings();
                ApplyTheme();
            }
        }

        private void cmdSaveSettings_Click(object sender, EventArgs e)
        {
            AppSettings s = AppSettings.Current;
            s.ConfiguratorTheme = cmbTheme.SelectedIndex == 1 ? "Light" : "Dark";
            s.CardClickAction = Math.Max(0, cmbCardClick.SelectedIndex);
            s.CheckUpdatesOnStartup = chkCheckUpdates.Checked;
            s.DefaultAllowOpenAll = chkDefaultAllowOpenAll.Checked;
            s.DefaultActivateRunningWindow = chkDefaultActivateRunning.Checked;
            s.DefaultShowLabels = chkDefaultShowLabels.Checked;
            s.DefaultIconSizeMode = Math.Max(0, cmbDefaultIconSize.SelectedIndex);
            s.Save();

            if (clientForm != null)
            {
                clientForm.ApplyTheme();
                clientForm.ApplyFilterAndSort();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cmdCancelSettings_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
