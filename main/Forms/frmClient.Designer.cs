namespace client.Forms
{
    partial class frmClient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmClient));
            this.pnlLeftColumn = new System.Windows.Forms.Panel();
            this.pnlVersionInfo = new System.Windows.Forms.Panel();
            this.cmdUpdateApp = new global::client.Classes.ModernButton();
            this.lblCurrentVersion = new System.Windows.Forms.Label();
            this.currentVersion = new System.Windows.Forms.Label();
            this.githubVersion = new System.Windows.Forms.LinkLabel();
            this.githubLink = new System.Windows.Forms.LinkLabel();
            this.githubLabel = new System.Windows.Forms.Label();
            this.lblIssuesTitle = new System.Windows.Forms.Label();
            this.lblIssuesPrompt = new System.Windows.Forms.Label();
            this.pnlHelp = new System.Windows.Forms.Panel();
            this.lblHelpWhenOpens = new System.Windows.Forms.Label();
            this.lblHelp1 = new System.Windows.Forms.Label();
            this.lblHelp3 = new System.Windows.Forms.Label();
            this.lblHelp2 = new System.Windows.Forms.Label();
            this.lblHelpTitle = new System.Windows.Forms.Label();
            this.pnlRightArea = new System.Windows.Forms.Panel();
            this.pnlGroupsScroll = new System.Windows.Forms.Panel();
            this.pnlExistingGroups = new System.Windows.Forms.Panel();
            this.pnlBottomMain = new System.Windows.Forms.Panel();
            this.cmdRestoreAll = new global::client.Classes.ModernButton();
            this.cmdBackupAll = new global::client.Classes.ModernButton();
            this.cmdAddGroupBtn = new global::client.Classes.ModernButton();
            this.cmdImportGroup = new global::client.Classes.ModernButton();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.cmdSettings = new global::client.Classes.ModernButton();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmdClearSearch = new global::client.Classes.ModernButton();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.pnlLeftColumn.SuspendLayout();
            this.pnlVersionInfo.SuspendLayout();
            this.pnlHelp.SuspendLayout();
            this.pnlRightArea.SuspendLayout();
            this.pnlGroupsScroll.SuspendLayout();
            this.pnlBottomMain.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeftColumn
            // 
            this.pnlLeftColumn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlLeftColumn.Controls.Add(this.pnlVersionInfo);
            this.pnlLeftColumn.Controls.Add(this.pnlHelp);
            this.pnlLeftColumn.Controls.Add(this.lblHelpTitle);
            this.pnlLeftColumn.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftColumn.ImeMode = System.Windows.Forms.ImeMode.On;
            this.pnlLeftColumn.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftColumn.Name = "pnlLeftColumn";
            this.pnlLeftColumn.Size = new System.Drawing.Size(305, 720);
            this.pnlLeftColumn.TabIndex = 0;
            // 
            // pnlVersionInfo
            // 
            this.pnlVersionInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlVersionInfo.Controls.Add(this.cmdUpdateApp);
            this.pnlVersionInfo.Controls.Add(this.lblCurrentVersion);
            this.pnlVersionInfo.Controls.Add(this.currentVersion);
            this.pnlVersionInfo.Controls.Add(this.githubVersion);
            this.pnlVersionInfo.Controls.Add(this.githubLink);
            this.pnlVersionInfo.Controls.Add(this.githubLabel);
            this.pnlVersionInfo.Controls.Add(this.lblIssuesTitle);
            this.pnlVersionInfo.Controls.Add(this.lblIssuesPrompt);
            this.pnlVersionInfo.Location = new System.Drawing.Point(8, 496);
            this.pnlVersionInfo.Name = "pnlVersionInfo";
            this.pnlVersionInfo.Size = new System.Drawing.Size(288, 206);
            this.pnlVersionInfo.TabIndex = 18;
            // 
            // cmdUpdateApp
            // 
            this.cmdUpdateApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(85)))), ((int)(((byte)(138)))));
            this.cmdUpdateApp.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(120)))), ((int)(((byte)(185)))));
            this.cmdUpdateApp.CornerRadius = 6;
            this.cmdUpdateApp.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.cmdUpdateApp.ForeColor = System.Drawing.Color.White;
            this.cmdUpdateApp.Location = new System.Drawing.Point(34, 162);
            this.cmdUpdateApp.Name = "cmdUpdateApp";
            this.cmdUpdateApp.Size = new System.Drawing.Size(220, 32);
            this.cmdUpdateApp.TabIndex = 20;
            this.cmdUpdateApp.Text = "Update";
            this.cmdUpdateApp.Visible = false;
            this.cmdUpdateApp.Click += new System.EventHandler(this.cmdUpdateApp_Click);
            // 
            // lblCurrentVersion
            // 
            this.lblCurrentVersion.AutoSize = true;
            this.lblCurrentVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentVersion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCurrentVersion.ForeColor = System.Drawing.Color.Silver;
            this.lblCurrentVersion.Location = new System.Drawing.Point(60, 101);
            this.lblCurrentVersion.Name = "lblCurrentVersion";
            this.lblCurrentVersion.Size = new System.Drawing.Size(108, 19);
            this.lblCurrentVersion.TabIndex = 19;
            this.lblCurrentVersion.Text = "Current Version:";
            // 
            // currentVersion
            // 
            this.currentVersion.AutoSize = true;
            this.currentVersion.BackColor = System.Drawing.Color.Transparent;
            this.currentVersion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.currentVersion.ForeColor = System.Drawing.Color.White;
            this.currentVersion.Location = new System.Drawing.Point(170, 101);
            this.currentVersion.Name = "currentVersion";
            this.currentVersion.Size = new System.Drawing.Size(17, 19);
            this.currentVersion.TabIndex = 15;
            this.currentVersion.Text = "0";
            // 
            // githubVersion
            // 
            this.githubVersion.AutoSize = true;
            this.githubVersion.BackColor = System.Drawing.Color.Transparent;
            this.githubVersion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.githubVersion.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(255)))));
            this.githubVersion.Location = new System.Drawing.Point(170, 130);
            this.githubVersion.Name = "githubVersion";
            this.githubVersion.Size = new System.Drawing.Size(65, 19);
            this.githubVersion.TabIndex = 14;
            this.githubVersion.TabStop = true;
            this.githubVersion.Text = "Checking...";
            this.githubVersion.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.githubVersion_LinkClicked);
            // 
            // githubLink
            // 
            this.githubLink.AutoSize = true;
            this.githubLink.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.githubLink.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(255)))));
            this.githubLink.Location = new System.Drawing.Point(214, 34);
            this.githubLink.Name = "githubLink";
            this.githubLink.Size = new System.Drawing.Size(34, 17);
            this.githubLink.TabIndex = 18;
            this.githubLink.TabStop = true;
            this.githubLink.Text = "here";
            this.githubLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.githubLink_LinkClicked);
            // 
            // githubLabel
            // 
            this.githubLabel.AutoSize = true;
            this.githubLabel.BackColor = System.Drawing.Color.Transparent;
            this.githubLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.githubLabel.ForeColor = System.Drawing.Color.Silver;
            this.githubLabel.Location = new System.Drawing.Point(69, 130);
            this.githubLabel.Name = "githubLabel";
            this.githubLabel.Size = new System.Drawing.Size(98, 19);
            this.githubLabel.TabIndex = 13;
            this.githubLabel.Text = "Latest Version:";
            // 
            // lblIssuesTitle
            // 
            this.lblIssuesTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuesTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblIssuesTitle.ForeColor = System.Drawing.Color.White;
            this.lblIssuesTitle.Location = new System.Drawing.Point(18, 1);
            this.lblIssuesTitle.Name = "lblIssuesTitle";
            this.lblIssuesTitle.Size = new System.Drawing.Size(243, 27);
            this.lblIssuesTitle.TabIndex = 17;
            this.lblIssuesTitle.Text = "Have issues/bugs?";
            this.lblIssuesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIssuesPrompt
            // 
            this.lblIssuesPrompt.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuesPrompt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblIssuesPrompt.ForeColor = System.Drawing.Color.Silver;
            this.lblIssuesPrompt.Location = new System.Drawing.Point(18, 34);
            this.lblIssuesPrompt.Name = "lblIssuesPrompt";
            this.lblIssuesPrompt.Size = new System.Drawing.Size(243, 24);
            this.lblIssuesPrompt.TabIndex = 14;
            this.lblIssuesPrompt.Text = "Please report them to the Github";
            // 
            // pnlHelp
            // 
            this.pnlHelp.Controls.Add(this.lblHelpWhenOpens);
            this.pnlHelp.Controls.Add(this.lblHelp1);
            this.pnlHelp.Controls.Add(this.lblHelp3);
            this.pnlHelp.Controls.Add(this.lblHelp2);
            this.pnlHelp.Location = new System.Drawing.Point(8, 126);
            this.pnlHelp.Name = "pnlHelp";
            this.pnlHelp.Size = new System.Drawing.Size(288, 202);
            this.pnlHelp.TabIndex = 17;
            this.pnlHelp.Visible = false;
            // 
            // lblHelpWhenOpens
            // 
            this.lblHelpWhenOpens.BackColor = System.Drawing.Color.Transparent;
            this.lblHelpWhenOpens.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHelpWhenOpens.ForeColor = System.Drawing.Color.White;
            this.lblHelpWhenOpens.Location = new System.Drawing.Point(22, 19);
            this.lblHelpWhenOpens.Name = "lblHelpWhenOpens";
            this.lblHelpWhenOpens.Size = new System.Drawing.Size(243, 26);
            this.lblHelpWhenOpens.TabIndex = 17;
            this.lblHelpWhenOpens.Text = "When the folder opens:";
            this.lblHelpWhenOpens.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHelp1
            // 
            this.lblHelp1.BackColor = System.Drawing.Color.Transparent;
            this.lblHelp1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblHelp1.ForeColor = System.Drawing.Color.Silver;
            this.lblHelp1.Location = new System.Drawing.Point(22, 59);
            this.lblHelp1.Name = "lblHelp1";
            this.lblHelp1.Size = new System.Drawing.Size(243, 40);
            this.lblHelp1.TabIndex = 14;
            this.lblHelp1.Text = "1. Right click on the shortcut named as your new group";
            // 
            // lblHelp3
            // 
            this.lblHelp3.BackColor = System.Drawing.Color.Transparent;
            this.lblHelp3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblHelp3.ForeColor = System.Drawing.Color.Silver;
            this.lblHelp3.Location = new System.Drawing.Point(22, 155);
            this.lblHelp3.Name = "lblHelp3";
            this.lblHelp3.Size = new System.Drawing.Size(243, 22);
            this.lblHelp3.TabIndex = 16;
            this.lblHelp3.Text = "3. Enjoy your new Taskbar group";
            // 
            // lblHelp2
            // 
            this.lblHelp2.BackColor = System.Drawing.Color.Transparent;
            this.lblHelp2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblHelp2.ForeColor = System.Drawing.Color.Silver;
            this.lblHelp2.Location = new System.Drawing.Point(22, 115);
            this.lblHelp2.Name = "lblHelp2";
            this.lblHelp2.Size = new System.Drawing.Size(243, 22);
            this.lblHelp2.TabIndex = 15;
            this.lblHelp2.Text = "2. Click on \"Pin to taskbar\"";
            // 
            // lblHelpTitle
            // 
            this.lblHelpTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHelpTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F);
            this.lblHelpTitle.ForeColor = System.Drawing.Color.White;
            this.lblHelpTitle.Location = new System.Drawing.Point(32, 44);
            this.lblHelpTitle.Name = "lblHelpTitle";
            this.lblHelpTitle.Size = new System.Drawing.Size(240, 56);
            this.lblHelpTitle.TabIndex = 13;
            this.lblHelpTitle.Text = "Press on \"Add taskbar group\" to get started";
            this.lblHelpTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlRightArea
            // 
            this.pnlRightArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.pnlRightArea.Controls.Add(this.pnlGroupsScroll);
            this.pnlRightArea.Controls.Add(this.pnlBottomMain);
            this.pnlRightArea.Controls.Add(this.pnlHeader);
            this.pnlRightArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightArea.Location = new System.Drawing.Point(305, 0);
            this.pnlRightArea.Name = "pnlRightArea";
            this.pnlRightArea.Size = new System.Drawing.Size(695, 720);
            this.pnlRightArea.TabIndex = 5;
            // 
            // pnlGroupsScroll
            // 
            this.pnlGroupsScroll.AutoScroll = true;
            this.pnlGroupsScroll.Controls.Add(this.pnlExistingGroups);
            this.pnlGroupsScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGroupsScroll.Location = new System.Drawing.Point(0, 148);
            this.pnlGroupsScroll.Name = "pnlGroupsScroll";
            this.pnlGroupsScroll.Size = new System.Drawing.Size(695, 504);
            this.pnlGroupsScroll.TabIndex = 3;
            // 
            // pnlExistingGroups
            // 
            this.pnlExistingGroups.Location = new System.Drawing.Point(16, 4);
            this.pnlExistingGroups.Margin = new System.Windows.Forms.Padding(0);
            this.pnlExistingGroups.Name = "pnlExistingGroups";
            this.pnlExistingGroups.Size = new System.Drawing.Size(660, 0);
            this.pnlExistingGroups.TabIndex = 3;
            // 
            // pnlBottomMain
            // 
            this.pnlBottomMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(16)))));
            this.pnlBottomMain.Controls.Add(this.cmdRestoreAll);
            this.pnlBottomMain.Controls.Add(this.cmdBackupAll);
            this.pnlBottomMain.Controls.Add(this.cmdAddGroupBtn);
            this.pnlBottomMain.Controls.Add(this.cmdImportGroup);
            this.pnlBottomMain.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomMain.Location = new System.Drawing.Point(0, 652);
            this.pnlBottomMain.Name = "pnlBottomMain";
            this.pnlBottomMain.Size = new System.Drawing.Size(695, 68);
            this.pnlBottomMain.TabIndex = 4;
            // 
            // cmdAddGroupBtn
            // 
            this.cmdAddGroupBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(85)))), ((int)(((byte)(138)))));
            this.cmdAddGroupBtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(120)))), ((int)(((byte)(185)))));
            this.cmdAddGroupBtn.CornerRadius = 7;
            this.cmdAddGroupBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.cmdAddGroupBtn.ForeColor = System.Drawing.Color.White;
            this.cmdAddGroupBtn.Location = new System.Drawing.Point(20, 15);
            this.cmdAddGroupBtn.Name = "cmdAddGroupBtn";
            this.cmdAddGroupBtn.Size = new System.Drawing.Size(185, 38);
            this.cmdAddGroupBtn.TabIndex = 1;
            this.cmdAddGroupBtn.Text = "+ Add taskbar group";
            this.cmdAddGroupBtn.Click += new System.EventHandler(this.cmdAddGroup_Click);
            // 
            // cmdImportGroup
            // 
            this.cmdImportGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.cmdImportGroup.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.cmdImportGroup.CornerRadius = 7;
            this.cmdImportGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmdImportGroup.ForeColor = System.Drawing.Color.White;
            this.cmdImportGroup.Location = new System.Drawing.Point(215, 15);
            this.cmdImportGroup.Name = "cmdImportGroup";
            this.cmdImportGroup.Size = new System.Drawing.Size(138, 38);
            this.cmdImportGroup.TabIndex = 2;
            this.cmdImportGroup.Text = "Import group";
            this.cmdImportGroup.Click += new System.EventHandler(this.cmdImportGroup_Click);
            // 
            // cmdBackupAll
            // 
            this.cmdBackupAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.cmdBackupAll.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.cmdBackupAll.CornerRadius = 7;
            this.cmdBackupAll.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmdBackupAll.ForeColor = System.Drawing.Color.White;
            this.cmdBackupAll.Location = new System.Drawing.Point(363, 15);
            this.cmdBackupAll.Name = "cmdBackupAll";
            this.cmdBackupAll.Size = new System.Drawing.Size(138, 38);
            this.cmdBackupAll.TabIndex = 3;
            this.cmdBackupAll.Text = "Backup";
            this.cmdBackupAll.Click += new System.EventHandler(this.cmdBackupAll_Click);
            // 
            // cmdRestoreAll
            // 
            this.cmdRestoreAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.cmdRestoreAll.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.cmdRestoreAll.CornerRadius = 7;
            this.cmdRestoreAll.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmdRestoreAll.ForeColor = System.Drawing.Color.White;
            this.cmdRestoreAll.Location = new System.Drawing.Point(511, 15);
            this.cmdRestoreAll.Name = "cmdRestoreAll";
            this.cmdRestoreAll.Size = new System.Drawing.Size(138, 38);
            this.cmdRestoreAll.TabIndex = 4;
            this.cmdRestoreAll.Text = "Restore";
            this.cmdRestoreAll.Click += new System.EventHandler(this.cmdRestoreAll_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.cmdSettings);
            this.pnlHeader.Controls.Add(this.lblSearchHint);
            this.pnlHeader.Controls.Add(this.txtSearch);
            this.pnlHeader.Controls.Add(this.cmdClearSearch);
            this.pnlHeader.Controls.Add(this.cmbSort);
            this.pnlHeader.Controls.Add(this.cmbLanguage);
            this.pnlHeader.Controls.Add(this.lblAppSubtitle);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(695, 148);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblSearchHint
            // 
            this.lblSearchHint.AutoSize = true;
            this.lblSearchHint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblSearchHint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSearchHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(125)))), ((int)(((byte)(125)))));
            this.lblSearchHint.Location = new System.Drawing.Point(34, 111);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(172, 17);
            this.lblSearchHint.TabIndex = 16;
            this.lblSearchHint.Text = "Search groups or programs...";
            this.lblSearchHint.Click += (s, e) => this.txtSearch.Focus();
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Location = new System.Drawing.Point(28, 107);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(420, 25);
            this.txtSearch.TabIndex = 13;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmdClearSearch
            // 
            this.cmdClearSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.cmdClearSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(72)))), ((int)(((byte)(72)))));
            this.cmdClearSearch.CornerRadius = 5;
            this.cmdClearSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmdClearSearch.ForeColor = System.Drawing.Color.White;
            this.cmdClearSearch.Location = new System.Drawing.Point(454, 107);
            this.cmdClearSearch.Name = "cmdClearSearch";
            this.cmdClearSearch.Size = new System.Drawing.Size(55, 25);
            this.cmdClearSearch.TabIndex = 14;
            this.cmdClearSearch.Text = "Clear";
            this.cmdClearSearch.Visible = false;
            this.cmdClearSearch.Click += new System.EventHandler(this.cmdClearSearch_Click);
            // 
            // cmbSort
            // 
            this.cmbSort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.cmbSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSort.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSort.ForeColor = System.Drawing.Color.White;
            this.cmbSort.FormattingEnabled = true;
            this.cmbSort.Items.AddRange(new object[] {
            "Sort: Default",
            "Sort: A - Z",
            "Sort: Z - A"});
            this.cmbSort.Location = new System.Drawing.Point(534, 107);
            this.cmbSort.Name = "cmbSort";
            this.cmbSort.Size = new System.Drawing.Size(130, 24);
            this.cmbSort.TabIndex = 15;
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.cmbSort_SelectedIndexChanged);
            // 
            // cmbLanguage
            // 
            this.cmbLanguage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLanguage.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbLanguage.ForeColor = System.Drawing.Color.White;
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Location = new System.Drawing.Point(444, 28);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(220, 24);
            this.cmbLanguage.TabIndex = 16;
            this.cmbLanguage.SelectedIndexChanged += new System.EventHandler(this.cmbLanguage_SelectedIndexChanged);
            // 
            // cmdSettings
            // 
            this.cmdSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.cmdSettings.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.cmdSettings.CornerRadius = 6;
            this.cmdSettings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmdSettings.ForeColor = System.Drawing.Color.White;
            this.cmdSettings.Location = new System.Drawing.Point(314, 26);
            this.cmdSettings.Name = "cmdSettings";
            this.cmdSettings.Size = new System.Drawing.Size(120, 28);
            this.cmdSettings.TabIndex = 17;
            this.cmdSettings.Text = "Settings";
            this.cmdSettings.Click += new System.EventHandler(this.cmdSettings_Click);
            // 
            // lblAppSubtitle
            // 
            this.lblAppSubtitle.AutoSize = true;
            this.lblAppSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.lblAppSubtitle.Location = new System.Drawing.Point(28, 72);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.Size = new System.Drawing.Size(480, 19);
            this.lblAppSubtitle.TabIndex = 12;
            this.lblAppSubtitle.Text = "Group your favourite programs and pin them to the taskbar for easy access";
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 21.75F);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(24, 24);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(212, 40);
            this.lblAppTitle.TabIndex = 11;
            this.lblAppTitle.Text = "Taskbar Groups";
            // 
            // frmClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.pnlRightArea);
            this.Controls.Add(this.pnlLeftColumn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(980, 520);
            this.Name = "frmClient";
            this.Text = "Taskbar Groups";
            this.Load += new System.EventHandler(this.frmClient_Load);
            this.Resize += new System.EventHandler(this.frmClient_Resize);
            this.pnlLeftColumn.ResumeLayout(false);
            this.pnlVersionInfo.ResumeLayout(false);
            this.pnlVersionInfo.PerformLayout();
            this.pnlHelp.ResumeLayout(false);
            this.pnlRightArea.ResumeLayout(false);
            this.pnlGroupsScroll.ResumeLayout(false);
            this.pnlBottomMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeftColumn;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.Panel pnlRightArea;
        private System.Windows.Forms.Panel pnlGroupsScroll;
        private System.Windows.Forms.Panel pnlExistingGroups;
        private System.Windows.Forms.Panel pnlBottomMain;
        private global::client.Classes.ModernButton cmdAddGroupBtn;
        private global::client.Classes.ModernButton cmdImportGroup;
        private global::client.Classes.ModernButton cmdBackupAll;
        private global::client.Classes.ModernButton cmdRestoreAll;
        private global::client.Classes.ModernButton cmdSettings;
        private global::client.Classes.ModernButton cmdUpdateApp;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearchHint;
        private global::client.Classes.ModernButton cmdClearSearch;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label lblHelpTitle;
        private System.Windows.Forms.Panel pnlHelp;
        private System.Windows.Forms.Label lblHelp3;
        private System.Windows.Forms.Label lblHelp2;
        private System.Windows.Forms.Label lblHelp1;
        private System.Windows.Forms.Label lblHelpWhenOpens;
        private System.Windows.Forms.Panel pnlVersionInfo;
        private System.Windows.Forms.Label lblIssuesPrompt;
        private System.Windows.Forms.Label lblIssuesTitle;
        private System.Windows.Forms.Label githubLabel;
        private System.Windows.Forms.LinkLabel githubLink;
        private System.Windows.Forms.LinkLabel githubVersion;
        private System.Windows.Forms.Label currentVersion;
        private System.Windows.Forms.Label lblCurrentVersion;
    }
}
