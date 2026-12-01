using client.Classes;
using client.User_controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.Data.Json;

namespace client.Forms
{
    public partial class frmClient : Form
    {
        private static readonly HttpClient client = new HttpClient();
        private readonly List<Category> loadedCategories = new List<Category>();
        private bool suppressLangChange = false;
        private bool suppressSortChange = false;
        private string latestVersionStatusKey = "checking";
        private ReleaseCheckResult latestRelease;

        public frmClient()
        {
            System.Runtime.ProfileOptimization.StartProfile("frmClient.Profile");
            InitializeComponent();
            this.MaximumSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
            AppSettings.Load();
            InitLanguageSelector();
            ApplyLocalization();
            ApplyTheme();
            cmbSort.SelectedIndex = 0;

            currentVersion.Text = "v" + System.Reflection.Assembly.GetEntryAssembly().GetName().Version.ToString();
            Reload();
        }

        private void InitLanguageSelector()
        {
            suppressLangChange = true;
            cmbLanguage.Items.Clear();
            int selectedIndex = 0;
            for (int i = 0; i < Localization.SupportedLanguages.Length; i++)
            {
                LanguageInfo lang = Localization.SupportedLanguages[i];
                cmbLanguage.Items.Add(lang);
                if (string.Equals(lang.Code, Localization.CurrentLanguage, StringComparison.OrdinalIgnoreCase))
                    selectedIndex = i;
            }
            cmbLanguage.SelectedIndex = selectedIndex;
            suppressLangChange = false;
        }

        public void ApplyLocalization()
        {
            this.Text = Localization.T("app_title");
            lblAppTitle.Text = Localization.T("app_title");
            lblAppSubtitle.Text = Localization.T("app_subtitle");
            lblHelpWhenOpens.Text = Localization.T("help_when_opens");
            lblHelp1.Text = Localization.T("help_step1");
            lblHelp2.Text = Localization.T("help_step2");
            lblHelp3.Text = Localization.T("help_step3");
            lblIssuesTitle.Text = Localization.T("issues_title");
            lblIssuesPrompt.Text = Localization.T("issues_prompt");
            githubLink.Text = Localization.T("issues_link");
            lblCurrentVersion.Text = Localization.T("current_version");
            githubLabel.Text = Localization.T("latest_version");
            if (latestVersionStatusKey != null)
                githubVersion.Text = Localization.T(latestVersionStatusKey);
            else if (latestRelease != null && !string.IsNullOrEmpty(latestRelease.Tag))
                githubVersion.Text = latestRelease.Tag;

            lblSearchHint.Text = Localization.T("search_hint");
            cmdClearSearch.Text = Localization.T("btn_clear");
            cmdAddGroupBtn.Text = Localization.T("btn_add_group");
            cmdImportGroup.Text = Localization.T("btn_import_group");
            cmdBackupAll.Text = Localization.T("btn_backup");
            cmdRestoreAll.Text = Localization.T("btn_restore");
            cmdSettings.Text = Localization.T("btn_settings");
            if (latestRelease != null && latestRelease.IsUpdateAvailable)
                cmdUpdateApp.Text = Localization.F("btn_update_now", latestRelease.Tag);

            int currentSort = cmbSort.SelectedIndex >= 0 ? cmbSort.SelectedIndex : 0;
            suppressSortChange = true;
            cmbSort.Items.Clear();
            cmbSort.Items.AddRange(new object[]
            {
                Localization.T("sort_default"),
                Localization.T("sort_az"),
                Localization.T("sort_za")
            });
            cmbSort.SelectedIndex = currentSort;
            suppressSortChange = false;

            UpdateHelpTitle();
        }

        private void UpdateHelpTitle()
        {
            if (loadedCategories.Count > 0)
            {
                lblHelpTitle.Text = Localization.T("help_title_has_groups");
                pnlHelp.Visible = true;
            }
            else
            {
                lblHelpTitle.Text = Localization.T("help_title_empty");
                pnlHelp.Visible = false;
            }
        }

        private async void frmClient_Load(object sender, EventArgs e)
        {
            if (AppSettings.Current.CheckUpdatesOnStartup)
            {
                await RefreshReleaseInfoAsync();
            }
            else
            {
                latestVersionStatusKey = null;
                githubVersion.Text = "—";
                cmdUpdateApp.Visible = false;
            }
        }

        private async Task RefreshReleaseInfoAsync()
        {
            latestVersionStatusKey = "checking";
            githubVersion.Text = Localization.T("checking");
            latestRelease = await AppUpdater.CheckLatestReleaseAsync(client);
            latestVersionStatusKey = latestRelease.StatusKey;
            githubVersion.Text = latestRelease.StatusKey != null
                ? Localization.T(latestRelease.StatusKey)
                : latestRelease.Tag;

            if (latestRelease.IsUpdateAvailable)
            {
                cmdUpdateApp.Text = Localization.F("btn_update_now", latestRelease.Tag);
                cmdUpdateApp.Visible = true;
            }
            else
            {
                cmdUpdateApp.Visible = false;
            }
        }

        public async Task CheckForUpdatesManualAsync(IWin32Window owner)
        {
            await RefreshReleaseInfoAsync();
            if (latestRelease != null && latestRelease.IsUpdateAvailable)
            {
                await PromptAndInstallUpdateAsync(owner);
            }
            else if (latestRelease != null && !string.IsNullOrEmpty(latestRelease.Tag))
            {
                MessageBox.Show(owner, Localization.F("update_up_to_date", latestRelease.Tag), Localization.T("update_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string msgKey = latestRelease?.StatusKey ?? "not_found";
                MessageBox.Show(owner, Localization.T(msgKey), Localization.T("update_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void cmdUpdateApp_Click(object sender, EventArgs e)
        {
            await PromptAndInstallUpdateAsync(this);
        }

        private async Task PromptAndInstallUpdateAsync(IWin32Window owner)
        {
            if (latestRelease == null || !latestRelease.IsUpdateAvailable)
                return;

            DialogResult confirm = MessageBox.Show(
                owner,
                Localization.F("confirm_update", latestRelease.Tag),
                Localization.T("update_title"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            cmdUpdateApp.Enabled = false;
            cmdUpdateApp.Text = Localization.T("msg_updating");
            try
            {
                await AppUpdater.DownloadAndInstallAsync(client, latestRelease.DownloadUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, Localization.F("update_failed", ex.Message), Localization.T("update_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmdUpdateApp.Enabled = true;
                cmdUpdateApp.Text = Localization.F("btn_update_now", latestRelease.Tag);
            }
        }

        public void Reload()
        {
            loadedCategories.Clear();
            string configPath = @MainPath.path + @"\config";
            if (!Directory.Exists(configPath))
                Directory.CreateDirectory(configPath);

            string[] subDirectories = Directory.GetDirectories(configPath);
            foreach (string dir in subDirectories)
            {
                try
                {
                    loadedCategories.Add(new Category(dir));
                }
                catch (IOException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            UpdateHelpTitle();

            ApplyFilterAndSort();
        }

        public void LoadCategory(string dir)
        {
            Category category = new Category(dir);
            loadedCategories.Add(category);
            ApplyFilterAndSort();
        }

        public void ApplyFilterAndSort()
        {
            pnlExistingGroups.SuspendLayout();
            pnlExistingGroups.Controls.Clear();
            pnlExistingGroups.Height = 0;

            string query = txtSearch.Text.Trim();
            IEnumerable<Category> filtered = loadedCategories;

            if (!string.IsNullOrEmpty(query))
            {
                filtered = filtered.Where(cat => MatchesQuery(cat, query));
            }

            if (cmbSort.SelectedIndex == 1)
            {
                filtered = filtered.OrderBy(cat => Regex.Replace(cat.Name, @"(_)+", " "), StringComparer.CurrentCultureIgnoreCase);
            }
            else if (cmbSort.SelectedIndex == 2)
            {
                filtered = filtered.OrderByDescending(cat => Regex.Replace(cat.Name, @"(_)+", " "), StringComparer.CurrentCultureIgnoreCase);
            }

            int cardWidth = Math.Max(660, pnlGroupsScroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 24);
            foreach (Category category in filtered)
            {
                ucCategoryPanel newCategory = new ucCategoryPanel(this, category);
                newCategory.Width = cardWidth;
                newCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                pnlExistingGroups.Controls.Add(newCategory);
                newCategory.Show();
                newCategory.MouseEnter += (sender, e) => EnterControl(sender, e, newCategory);
                newCategory.MouseLeave += (sender, e) => LeaveControl(sender, e, newCategory);
            }

            pnlExistingGroups.Width = cardWidth;
            pnlExistingGroups.ResumeLayout(true);
            Reset();
        }

        private static bool MatchesQuery(Category cat, string query)
        {
            string displayName = Regex.Replace(cat.Name ?? "", @"(_)+", " ");
            if (displayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            if (cat.ShortcutList != null)
            {
                foreach (ProgramShortcut psc in cat.ShortcutList)
                {
                    if (!string.IsNullOrEmpty(psc.name) && psc.name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;
                    string fileName = Path.GetFileNameWithoutExtension(psc.FilePath ?? "");
                    if (!string.IsNullOrEmpty(fileName) && fileName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;
                }
            }

            return false;
        }

        public void Reset()
        {
            int cardWidth = Math.Max(660, pnlGroupsScroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 24);
            pnlExistingGroups.Width = cardWidth;
            int top = 0;
            foreach (Control ctrl in pnlExistingGroups.Controls)
            {
                ctrl.Width = cardWidth;
                if (ctrl is ucCategoryPanel card)
                    card.UpdateLayout();
                ctrl.Top = top;
                top += ctrl.Height;
            }
            pnlExistingGroups.Height = top;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            bool hasText = !string.IsNullOrEmpty(txtSearch.Text);
            lblSearchHint.Visible = !hasText;
            cmdClearSearch.Visible = hasText;
            ApplyFilterAndSort();
        }

        private void cmdClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressSortChange)
                return;
            ApplyFilterAndSort();
        }

        private void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressLangChange)
                return;
            if (cmbLanguage.SelectedItem is LanguageInfo lang)
            {
                Localization.SetLanguage(lang.Code);
                ApplyLocalization();
                ApplyFilterAndSort();
            }
        }

        private void cmdAddGroup_Click(object sender, EventArgs e)
        {
            frmGroup newGroup = new frmGroup(this);
            newGroup.Show();
            newGroup.BringToFront();
        }

        private void cmdImportGroup_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Title = Localization.T("import_group_title"),
                CheckFileExists = true,
                Filter = "Taskbar Group Archive (*.tgroup;*.zip)|*.tgroup;*.zip"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            string tempDir = Path.Combine(Path.GetTempPath(), "TaskbarGroupImport_" + Guid.NewGuid().ToString("N"));
            try
            {
                ZipFile.ExtractToDirectory(openDialog.FileName, tempDir);
                string xmlPath = Path.Combine(tempDir, "ObjectData.xml");
                if (!File.Exists(xmlPath))
                {
                    MessageBox.Show(Localization.T("import_invalid_archive"), Localization.T("import_group_title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Category imported = new Category(tempDir);
                string baseName = string.IsNullOrWhiteSpace(imported.Name) ? "Imported_Group" : imported.Name;
                string finalName = baseName;
                int suffix = 2;
                while (Directory.Exists(Path.Combine(MainPath.path, "config", finalName)))
                {
                    finalName = $"{baseName}_{suffix}";
                    suffix++;
                }

                imported.Name = finalName;
                string targetDir = Path.Combine(MainPath.path, "config", finalName);
                Directory.CreateDirectory(targetDir);

                foreach (string file in Directory.GetFiles(tempDir, "*", SearchOption.AllDirectories))
                {
                    string relPath = file.Substring(tempDir.Length).TrimStart(Path.DirectorySeparatorChar);
                    string destFile = Path.Combine(targetDir, relPath);
                    Directory.CreateDirectory(Path.GetDirectoryName(destFile));
                    File.Copy(file, destFile, true);
                }

                System.Xml.Serialization.XmlSerializer writer =
                    new System.Xml.Serialization.XmlSerializer(typeof(Category));
                using (FileStream fs = File.Create(Path.Combine(targetDir, "ObjectData.xml")))
                {
                    writer.Serialize(fs, imported);
                }

                string shortcutDisplayName = Regex.Replace(finalName, @"(_)+", " ");
                string tempLnk = Path.Combine(targetDir, finalName + ".lnk");
                string finalLnk = Path.GetFullPath(Path.Combine(MainPath.path, "Shortcuts", shortcutDisplayName + ".lnk"));
                ShellLink.InstallShortcut(
                    Path.GetFullPath(AppDomain.CurrentDomain.FriendlyName),
                    "bigman2000.taskbarGroupUpdated.menu." + finalName,
                    targetDir + " shortcut",
                    Path.GetFullPath(targetDir),
                    Path.GetFullPath(Path.Combine(targetDir, "GroupIcon.ico")),
                    tempLnk,
                    finalName
                );
                if (File.Exists(finalLnk))
                    File.Delete(finalLnk);
                File.Move(tempLnk, finalLnk);

                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Localization.F("import_failed", ex.Message), Localization.T("import_group_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            }
        }

        public void EnterControl(object sender, EventArgs e, Control control)
        {
            control.BackColor = AppSettings.Current.IsLightTheme
                ? Color.FromArgb(228, 231, 236)
                : Color.FromArgb(30, 30, 30);
        }

        public void LeaveControl(object sender, EventArgs e, Control control)
        {
            control.BackColor = AppSettings.Current.IsLightTheme
                ? Color.FromArgb(245, 245, 247)
                : Color.FromArgb(18, 18, 18);
        }

        private void cmdSettings_Click(object sender, EventArgs e)
        {
            using (frmSettings settingsForm = new frmSettings(this))
            {
                settingsForm.ShowDialog(this);
            }
        }

        private void cmdBackupAll_Click(object sender, EventArgs e)
        {
            ExportFullBackup(this);
        }

        private void cmdRestoreAll_Click(object sender, EventArgs e)
        {
            RestoreFullBackup(this);
        }

        public void ExportFullBackup(IWin32Window owner)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog
            {
                Title = Localization.T("backup_export_title"),
                Filter = "Taskbar Groups Backup (*.tgbackup)|*.tgbackup|Zip Archive (*.zip)|*.zip",
                FileName = $"TaskbarGroups-Backup-{DateTime.Now:yyyy-MM-dd}.tgbackup"
            })
            {
                if (saveDialog.ShowDialog(owner) != DialogResult.OK)
                    return;

                try
                {
                    BackupManager.ExportFullBackup(saveDialog.FileName);
                    MessageBox.Show(owner, Localization.T("backup_export_success"), Localization.T("backup_export_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, Localization.F("backup_export_failed", ex.Message), Localization.T("backup_export_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public bool RestoreFullBackup(IWin32Window owner)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog
            {
                Title = Localization.T("backup_restore_title"),
                CheckFileExists = true,
                Filter = "Taskbar Groups Backup (*.tgbackup;*.zip)|*.tgbackup;*.zip"
            })
            {
                if (openDialog.ShowDialog(owner) != DialogResult.OK)
                    return false;

                DialogResult confirm = MessageBox.Show(
                    owner,
                    Localization.T("backup_confirm_restore"),
                    Localization.T("backup_restore_title"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return false;

                try
                {
                    int restoredCount = BackupManager.RestoreFullBackup(openDialog.FileName);
                    InitLanguageSelector();
                    ApplyLocalization();
                    ApplyTheme();
                    Reload();
                    MessageBox.Show(owner, Localization.F("backup_restore_success", restoredCount), Localization.T("backup_restore_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, Localization.F("backup_restore_failed", ex.Message), Localization.T("backup_restore_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public void ApplyTheme()
        {
            bool isLight = AppSettings.Current.IsLightTheme;

            Color leftBg = isLight ? Color.FromArgb(236, 238, 242) : Color.FromArgb(24, 24, 24);
            Color rightBg = isLight ? Color.FromArgb(248, 248, 250) : Color.FromArgb(12, 12, 12);
            Color bottomBg = isLight ? Color.FromArgb(240, 242, 246) : Color.FromArgb(16, 16, 16);
            Color inputBg = isLight ? Color.White : Color.FromArgb(26, 26, 26);
            Color comboBg = isLight ? Color.White : Color.FromArgb(34, 34, 34);
            Color primaryFg = isLight ? Color.FromArgb(28, 28, 28) : Color.White;
            Color secondaryFg = isLight ? Color.FromArgb(95, 95, 100) : Color.FromArgb(155, 155, 155);
            Color silverFg = isLight ? Color.FromArgb(80, 80, 85) : Color.Silver;
            Color linkFg = isLight ? Color.FromArgb(0, 102, 204) : Color.FromArgb(130, 185, 255);
            Color secBtnBg = isLight ? Color.FromArgb(226, 229, 235) : Color.FromArgb(46, 46, 46);
            Color secBtnBorder = isLight ? Color.FromArgb(185, 190, 198) : Color.FromArgb(78, 78, 78);

            this.BackColor = rightBg;
            pnlLeftColumn.BackColor = leftBg;
            pnlRightArea.BackColor = rightBg;
            pnlGroupsScroll.BackColor = rightBg;
            pnlExistingGroups.BackColor = rightBg;
            pnlHeader.BackColor = rightBg;
            pnlBottomMain.BackColor = bottomBg;

            lblAppTitle.ForeColor = primaryFg;
            lblAppSubtitle.ForeColor = secondaryFg;
            lblHelpTitle.ForeColor = primaryFg;
            lblHelpWhenOpens.ForeColor = primaryFg;
            lblHelp1.ForeColor = silverFg;
            lblHelp2.ForeColor = silverFg;
            lblHelp3.ForeColor = silverFg;
            lblIssuesTitle.ForeColor = primaryFg;
            lblIssuesPrompt.ForeColor = silverFg;
            lblCurrentVersion.ForeColor = silverFg;
            currentVersion.ForeColor = primaryFg;
            githubLabel.ForeColor = silverFg;
            githubLink.LinkColor = linkFg;
            githubVersion.LinkColor = linkFg;

            txtSearch.BackColor = inputBg;
            txtSearch.ForeColor = primaryFg;
            lblSearchHint.BackColor = inputBg;
            lblSearchHint.ForeColor = secondaryFg;
            cmbSort.BackColor = comboBg;
            cmbSort.ForeColor = primaryFg;
            cmbLanguage.BackColor = comboBg;
            cmbLanguage.ForeColor = primaryFg;

            foreach (ModernButton btn in new[] { cmdImportGroup, cmdBackupAll, cmdRestoreAll, cmdSettings, cmdClearSearch })
            {
                btn.BackColor = secBtnBg;
                btn.BorderColor = secBtnBorder;
                btn.ForeColor = primaryFg;
            }

            foreach (Control ctrl in pnlExistingGroups.Controls)
            {
                if (ctrl is ucCategoryPanel card)
                    card.ApplyTheme(isLight);
            }
        }

        private void githubLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/bigman2000/taskbar-groups-updated/issues");
        }

        private void githubVersion_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/bigman2000/taskbar-groups-updated/releases");
        }

        private void frmClient_Resize(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
