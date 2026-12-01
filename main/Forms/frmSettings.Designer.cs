namespace client.Forms
{
    partial class frmSettings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSectionGeneral = new System.Windows.Forms.Label();
            this.lblDividerGeneral = new System.Windows.Forms.Label();
            this.lblTheme = new System.Windows.Forms.Label();
            this.cmbTheme = new System.Windows.Forms.ComboBox();
            this.lblCardClick = new System.Windows.Forms.Label();
            this.cmbCardClick = new System.Windows.Forms.ComboBox();
            this.chkCheckUpdates = new System.Windows.Forms.CheckBox();
            this.cmdCheckUpdatesNow = new global::client.Classes.ModernButton();
            this.lblSectionDefaults = new System.Windows.Forms.Label();
            this.lblDividerDefaults = new System.Windows.Forms.Label();
            this.chkDefaultAllowOpenAll = new System.Windows.Forms.CheckBox();
            this.chkDefaultActivateRunning = new System.Windows.Forms.CheckBox();
            this.chkDefaultShowLabels = new System.Windows.Forms.CheckBox();
            this.lblDefaultIconSize = new System.Windows.Forms.Label();
            this.cmbDefaultIconSize = new System.Windows.Forms.ComboBox();
            this.lblSectionMaintenance = new System.Windows.Forms.Label();
            this.lblDividerMaintenance = new System.Windows.Forms.Label();
            this.cmdRebuildIconCache = new global::client.Classes.ModernButton();
            this.cmdClearJit = new global::client.Classes.ModernButton();
            this.cmdExportBackup = new global::client.Classes.ModernButton();
            this.cmdRestoreBackup = new global::client.Classes.ModernButton();
            this.cmdSaveSettings = new global::client.Classes.ModernButton();
            this.cmdCancelSettings = new global::client.Classes.ModernButton();
            this.SuspendLayout();
            // 
            // lblSectionGeneral
            // 
            this.lblSectionGeneral.AutoSize = true;
            this.lblSectionGeneral.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSectionGeneral.ForeColor = System.Drawing.Color.White;
            this.lblSectionGeneral.Location = new System.Drawing.Point(24, 18);
            this.lblSectionGeneral.Name = "lblSectionGeneral";
            this.lblSectionGeneral.Size = new System.Drawing.Size(160, 20);
            this.lblSectionGeneral.TabIndex = 0;
            this.lblSectionGeneral.Text = "General & Appearance";
            // 
            // lblDividerGeneral
            // 
            this.lblDividerGeneral.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblDividerGeneral.Location = new System.Drawing.Point(24, 42);
            this.lblDividerGeneral.Name = "lblDividerGeneral";
            this.lblDividerGeneral.Size = new System.Drawing.Size(472, 1);
            this.lblDividerGeneral.TabIndex = 1;
            // 
            // lblTheme
            // 
            this.lblTheme.AutoSize = true;
            this.lblTheme.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTheme.ForeColor = System.Drawing.Color.White;
            this.lblTheme.Location = new System.Drawing.Point(24, 56);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.Size = new System.Drawing.Size(130, 17);
            this.lblTheme.TabIndex = 2;
            this.lblTheme.Text = "Configurator theme:";
            // 
            // cmbTheme
            // 
            this.cmbTheme.BackColor = System.Drawing.Color.FromArgb(34, 34, 34);
            this.cmbTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTheme.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbTheme.ForeColor = System.Drawing.Color.White;
            this.cmbTheme.FormattingEnabled = true;
            this.cmbTheme.Location = new System.Drawing.Point(240, 53);
            this.cmbTheme.Name = "cmbTheme";
            this.cmbTheme.Size = new System.Drawing.Size(256, 24);
            this.cmbTheme.TabIndex = 3;
            // 
            // lblCardClick
            // 
            this.lblCardClick.AutoSize = true;
            this.lblCardClick.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCardClick.ForeColor = System.Drawing.Color.White;
            this.lblCardClick.Location = new System.Drawing.Point(24, 90);
            this.lblCardClick.Name = "lblCardClick";
            this.lblCardClick.Size = new System.Drawing.Size(130, 17);
            this.lblCardClick.TabIndex = 4;
            this.lblCardClick.Text = "Click on group card:";
            // 
            // cmbCardClick
            // 
            this.cmbCardClick.BackColor = System.Drawing.Color.FromArgb(34, 34, 34);
            this.cmbCardClick.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCardClick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCardClick.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCardClick.ForeColor = System.Drawing.Color.White;
            this.cmbCardClick.FormattingEnabled = true;
            this.cmbCardClick.Location = new System.Drawing.Point(240, 87);
            this.cmbCardClick.Name = "cmbCardClick";
            this.cmbCardClick.Size = new System.Drawing.Size(256, 24);
            this.cmbCardClick.TabIndex = 5;
            // 
            // chkCheckUpdates
            // 
            this.chkCheckUpdates.AutoSize = true;
            this.chkCheckUpdates.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkCheckUpdates.ForeColor = System.Drawing.Color.White;
            this.chkCheckUpdates.Location = new System.Drawing.Point(24, 124);
            this.chkCheckUpdates.Name = "chkCheckUpdates";
            this.chkCheckUpdates.Size = new System.Drawing.Size(210, 21);
            this.chkCheckUpdates.TabIndex = 6;
            this.chkCheckUpdates.Text = "Check for updates on startup";
            this.chkCheckUpdates.UseVisualStyleBackColor = true;
            // 
            // cmdCheckUpdatesNow
            // 
            this.cmdCheckUpdatesNow.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.cmdCheckUpdatesNow.BorderColor = System.Drawing.Color.FromArgb(78, 78, 78);
            this.cmdCheckUpdatesNow.CornerRadius = 6;
            this.cmdCheckUpdatesNow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmdCheckUpdatesNow.ForeColor = System.Drawing.Color.White;
            this.cmdCheckUpdatesNow.Location = new System.Drawing.Point(346, 120);
            this.cmdCheckUpdatesNow.Name = "cmdCheckUpdatesNow";
            this.cmdCheckUpdatesNow.Size = new System.Drawing.Size(150, 28);
            this.cmdCheckUpdatesNow.TabIndex = 7;
            this.cmdCheckUpdatesNow.Text = "Check Now";
            this.cmdCheckUpdatesNow.Click += new System.EventHandler(this.cmdCheckUpdatesNow_Click);
            // 
            // lblSectionDefaults
            // 
            this.lblSectionDefaults.AutoSize = true;
            this.lblSectionDefaults.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSectionDefaults.ForeColor = System.Drawing.Color.White;
            this.lblSectionDefaults.Location = new System.Drawing.Point(24, 166);
            this.lblSectionDefaults.Name = "lblSectionDefaults";
            this.lblSectionDefaults.Size = new System.Drawing.Size(180, 20);
            this.lblSectionDefaults.TabIndex = 8;
            this.lblSectionDefaults.Text = "Defaults for New Groups";
            // 
            // lblDividerDefaults
            // 
            this.lblDividerDefaults.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblDividerDefaults.Location = new System.Drawing.Point(24, 190);
            this.lblDividerDefaults.Name = "lblDividerDefaults";
            this.lblDividerDefaults.Size = new System.Drawing.Size(472, 1);
            this.lblDividerDefaults.TabIndex = 9;
            // 
            // chkDefaultAllowOpenAll
            // 
            this.chkDefaultAllowOpenAll.AutoSize = true;
            this.chkDefaultAllowOpenAll.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkDefaultAllowOpenAll.ForeColor = System.Drawing.Color.White;
            this.chkDefaultAllowOpenAll.Location = new System.Drawing.Point(24, 202);
            this.chkDefaultAllowOpenAll.Name = "chkDefaultAllowOpenAll";
            this.chkDefaultAllowOpenAll.Size = new System.Drawing.Size(260, 21);
            this.chkDefaultAllowOpenAll.TabIndex = 10;
            this.chkDefaultAllowOpenAll.Text = "Allow open-all shortcuts (Ctrl + Enter)";
            this.chkDefaultAllowOpenAll.UseVisualStyleBackColor = true;
            // 
            // chkDefaultActivateRunning
            // 
            this.chkDefaultActivateRunning.AutoSize = true;
            this.chkDefaultActivateRunning.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkDefaultActivateRunning.ForeColor = System.Drawing.Color.White;
            this.chkDefaultActivateRunning.Location = new System.Drawing.Point(24, 230);
            this.chkDefaultActivateRunning.Name = "chkDefaultActivateRunning";
            this.chkDefaultActivateRunning.Size = new System.Drawing.Size(240, 21);
            this.chkDefaultActivateRunning.TabIndex = 11;
            this.chkDefaultActivateRunning.Text = "Activate running window on click";
            this.chkDefaultActivateRunning.UseVisualStyleBackColor = true;
            // 
            // chkDefaultShowLabels
            // 
            this.chkDefaultShowLabels.AutoSize = true;
            this.chkDefaultShowLabels.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkDefaultShowLabels.ForeColor = System.Drawing.Color.White;
            this.chkDefaultShowLabels.Location = new System.Drawing.Point(24, 258);
            this.chkDefaultShowLabels.Name = "chkDefaultShowLabels";
            this.chkDefaultShowLabels.Size = new System.Drawing.Size(140, 21);
            this.chkDefaultShowLabels.TabIndex = 12;
            this.chkDefaultShowLabels.Text = "Show names";
            this.chkDefaultShowLabels.UseVisualStyleBackColor = true;
            // 
            // lblDefaultIconSize
            // 
            this.lblDefaultIconSize.AutoSize = true;
            this.lblDefaultIconSize.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDefaultIconSize.ForeColor = System.Drawing.Color.White;
            this.lblDefaultIconSize.Location = new System.Drawing.Point(24, 290);
            this.lblDefaultIconSize.Name = "lblDefaultIconSize";
            this.lblDefaultIconSize.Size = new System.Drawing.Size(80, 17);
            this.lblDefaultIconSize.TabIndex = 13;
            this.lblDefaultIconSize.Text = "Icon size:";
            // 
            // cmbDefaultIconSize
            // 
            this.cmbDefaultIconSize.BackColor = System.Drawing.Color.FromArgb(34, 34, 34);
            this.cmbDefaultIconSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDefaultIconSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDefaultIconSize.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDefaultIconSize.ForeColor = System.Drawing.Color.White;
            this.cmbDefaultIconSize.FormattingEnabled = true;
            this.cmbDefaultIconSize.Location = new System.Drawing.Point(240, 287);
            this.cmbDefaultIconSize.Name = "cmbDefaultIconSize";
            this.cmbDefaultIconSize.Size = new System.Drawing.Size(256, 24);
            this.cmbDefaultIconSize.TabIndex = 14;
            // 
            // lblSectionMaintenance
            // 
            this.lblSectionMaintenance.AutoSize = true;
            this.lblSectionMaintenance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSectionMaintenance.ForeColor = System.Drawing.Color.White;
            this.lblSectionMaintenance.Location = new System.Drawing.Point(24, 328);
            this.lblSectionMaintenance.Name = "lblSectionMaintenance";
            this.lblSectionMaintenance.Size = new System.Drawing.Size(180, 20);
            this.lblSectionMaintenance.TabIndex = 15;
            this.lblSectionMaintenance.Text = "Backup & Maintenance";
            // 
            // lblDividerMaintenance
            // 
            this.lblDividerMaintenance.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblDividerMaintenance.Location = new System.Drawing.Point(24, 352);
            this.lblDividerMaintenance.Name = "lblDividerMaintenance";
            this.lblDividerMaintenance.Size = new System.Drawing.Size(472, 1);
            this.lblDividerMaintenance.TabIndex = 16;
            // 
            // cmdRebuildIconCache
            // 
            this.cmdRebuildIconCache.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.cmdRebuildIconCache.BorderColor = System.Drawing.Color.FromArgb(78, 78, 78);
            this.cmdRebuildIconCache.CornerRadius = 6;
            this.cmdRebuildIconCache.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmdRebuildIconCache.ForeColor = System.Drawing.Color.White;
            this.cmdRebuildIconCache.Location = new System.Drawing.Point(24, 364);
            this.cmdRebuildIconCache.Name = "cmdRebuildIconCache";
            this.cmdRebuildIconCache.Size = new System.Drawing.Size(228, 30);
            this.cmdRebuildIconCache.TabIndex = 17;
            this.cmdRebuildIconCache.Text = "Rebuild Icon Cache";
            this.cmdRebuildIconCache.Click += new System.EventHandler(this.cmdRebuildIconCache_Click);
            // 
            // cmdClearJit
            // 
            this.cmdClearJit.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.cmdClearJit.BorderColor = System.Drawing.Color.FromArgb(78, 78, 78);
            this.cmdClearJit.CornerRadius = 6;
            this.cmdClearJit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmdClearJit.ForeColor = System.Drawing.Color.White;
            this.cmdClearJit.Location = new System.Drawing.Point(268, 364);
            this.cmdClearJit.Name = "cmdClearJit";
            this.cmdClearJit.Size = new System.Drawing.Size(228, 30);
            this.cmdClearJit.TabIndex = 18;
            this.cmdClearJit.Text = "Clear JIT Profiles";
            this.cmdClearJit.Click += new System.EventHandler(this.cmdClearJit_Click);
            // 
            // cmdExportBackup
            // 
            this.cmdExportBackup.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.cmdExportBackup.BorderColor = System.Drawing.Color.FromArgb(78, 78, 78);
            this.cmdExportBackup.CornerRadius = 6;
            this.cmdExportBackup.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmdExportBackup.ForeColor = System.Drawing.Color.White;
            this.cmdExportBackup.Location = new System.Drawing.Point(24, 402);
            this.cmdExportBackup.Name = "cmdExportBackup";
            this.cmdExportBackup.Size = new System.Drawing.Size(228, 30);
            this.cmdExportBackup.TabIndex = 19;
            this.cmdExportBackup.Text = "Backup";
            this.cmdExportBackup.Click += new System.EventHandler(this.cmdExportBackup_Click);
            // 
            // cmdRestoreBackup
            // 
            this.cmdRestoreBackup.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.cmdRestoreBackup.BorderColor = System.Drawing.Color.FromArgb(78, 78, 78);
            this.cmdRestoreBackup.CornerRadius = 6;
            this.cmdRestoreBackup.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmdRestoreBackup.ForeColor = System.Drawing.Color.White;
            this.cmdRestoreBackup.Location = new System.Drawing.Point(268, 402);
            this.cmdRestoreBackup.Name = "cmdRestoreBackup";
            this.cmdRestoreBackup.Size = new System.Drawing.Size(228, 30);
            this.cmdRestoreBackup.TabIndex = 20;
            this.cmdRestoreBackup.Text = "Restore";
            this.cmdRestoreBackup.Click += new System.EventHandler(this.cmdRestoreBackup_Click);
            // 
            // cmdSaveSettings
            // 
            this.cmdSaveSettings.BackColor = System.Drawing.Color.FromArgb(45, 85, 138);
            this.cmdSaveSettings.BorderColor = System.Drawing.Color.FromArgb(70, 120, 185);
            this.cmdSaveSettings.CornerRadius = 7;
            this.cmdSaveSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmdSaveSettings.ForeColor = System.Drawing.Color.White;
            this.cmdSaveSettings.Location = new System.Drawing.Point(252, 446);
            this.cmdSaveSettings.Name = "cmdSaveSettings";
            this.cmdSaveSettings.Size = new System.Drawing.Size(116, 32);
            this.cmdSaveSettings.TabIndex = 21;
            this.cmdSaveSettings.Text = "Save";
            this.cmdSaveSettings.Click += new System.EventHandler(this.cmdSaveSettings_Click);
            // 
            // cmdCancelSettings
            // 
            this.cmdCancelSettings.BackColor = System.Drawing.Color.FromArgb(46, 46, 46);
            this.cmdCancelSettings.BorderColor = System.Drawing.Color.FromArgb(78, 78, 78);
            this.cmdCancelSettings.CornerRadius = 7;
            this.cmdCancelSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmdCancelSettings.ForeColor = System.Drawing.Color.White;
            this.cmdCancelSettings.Location = new System.Drawing.Point(380, 446);
            this.cmdCancelSettings.Name = "cmdCancelSettings";
            this.cmdCancelSettings.Size = new System.Drawing.Size(116, 32);
            this.cmdCancelSettings.TabIndex = 22;
            this.cmdCancelSettings.Text = "Cancel";
            this.cmdCancelSettings.Click += new System.EventHandler(this.cmdCancelSettings_Click);
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(24, 24, 24);
            this.ClientSize = new System.Drawing.Size(520, 494);
            this.Controls.Add(this.cmdCancelSettings);
            this.Controls.Add(this.cmdSaveSettings);
            this.Controls.Add(this.cmdRestoreBackup);
            this.Controls.Add(this.cmdExportBackup);
            this.Controls.Add(this.cmdClearJit);
            this.Controls.Add(this.cmdRebuildIconCache);
            this.Controls.Add(this.lblDividerMaintenance);
            this.Controls.Add(this.lblSectionMaintenance);
            this.Controls.Add(this.cmbDefaultIconSize);
            this.Controls.Add(this.lblDefaultIconSize);
            this.Controls.Add(this.chkDefaultShowLabels);
            this.Controls.Add(this.chkDefaultActivateRunning);
            this.Controls.Add(this.chkDefaultAllowOpenAll);
            this.Controls.Add(this.lblDividerDefaults);
            this.Controls.Add(this.lblSectionDefaults);
            this.Controls.Add(this.cmdCheckUpdatesNow);
            this.Controls.Add(this.chkCheckUpdates);
            this.Controls.Add(this.cmbCardClick);
            this.Controls.Add(this.lblCardClick);
            this.Controls.Add(this.cmbTheme);
            this.Controls.Add(this.lblTheme);
            this.Controls.Add(this.lblDividerGeneral);
            this.Controls.Add(this.lblSectionGeneral);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSettings";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Global Settings";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSectionGeneral;
        private System.Windows.Forms.Label lblDividerGeneral;
        private System.Windows.Forms.Label lblTheme;
        private System.Windows.Forms.ComboBox cmbTheme;
        private System.Windows.Forms.Label lblCardClick;
        private System.Windows.Forms.ComboBox cmbCardClick;
        private System.Windows.Forms.CheckBox chkCheckUpdates;
        private global::client.Classes.ModernButton cmdCheckUpdatesNow;
        private System.Windows.Forms.Label lblSectionDefaults;
        private System.Windows.Forms.Label lblDividerDefaults;
        private System.Windows.Forms.CheckBox chkDefaultAllowOpenAll;
        private System.Windows.Forms.CheckBox chkDefaultActivateRunning;
        private System.Windows.Forms.CheckBox chkDefaultShowLabels;
        private System.Windows.Forms.Label lblDefaultIconSize;
        private System.Windows.Forms.ComboBox cmbDefaultIconSize;
        private System.Windows.Forms.Label lblSectionMaintenance;
        private System.Windows.Forms.Label lblDividerMaintenance;
        private global::client.Classes.ModernButton cmdRebuildIconCache;
        private global::client.Classes.ModernButton cmdClearJit;
        private global::client.Classes.ModernButton cmdExportBackup;
        private global::client.Classes.ModernButton cmdRestoreBackup;
        private global::client.Classes.ModernButton cmdSaveSettings;
        private global::client.Classes.ModernButton cmdCancelSettings;
    }
}
