using ChinhDo.Transactions;
using client.Classes;
using client.User_controls;
using IWshRuntimeLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Windows.Forms;
using Microsoft.WindowsAPICodePack.Shell;
using Microsoft.WindowsAPICodePack.Dialogs; 

namespace client.Forms
{
    public partial class frmGroup : Form
    {
        public Category Category;
        public frmClient Client;
        public bool IsNew;
        private String[] imageExt = new String[] { ".png", ".jpg", ".jpe", ".jfif", ".jpeg", };
        private String[] extensionExt = new String[] { ".exe", ".lnk", ".url" };
        private String[] specialImageExt = new String[] { ".ico", ".exe", ".lnk" };
        private String[] newExt;

        public ucProgramShortcut selectedShortcut;
        private ucProgramShortcut draggingShortcut;
        private Timer dragScrollTimer;

        public bool IsDraggingShortcut => draggingShortcut != null;

        public static Shell32.Shell shell = new Shell32.Shell();

        private List<ProgramShortcut> shortcutChanged = new List<ProgramShortcut>();
        private Dictionary<ProgramShortcut, Image> pendingCustomIcons = new Dictionary<ProgramShortcut, Image>();
        private HashSet<ProgramShortcut> clearedCustomIcons = new HashSet<ProgramShortcut>();
        private bool suppressShortcutPathChange = false;


        //--------------------------------------
        // CTOR AND LOAD
        //--------------------------------------

        // CTOR for creating a new group
        public frmGroup(frmClient client)
        {
            // Setting from profile
            System.Runtime.ProfileOptimization.StartProfile("frmGroup.Profile");

            InitializeComponent();
            InitializeDragAndDrop();

            // Setting default category properties
            newExt = imageExt.Concat(specialImageExt).ToArray();
            Category = new Category { ShortcutList = new List<ProgramShortcut>() };
            Client = client;
            IsNew = true;

            // Setting default control values
            cmdDelete.Visible = false;
            cmdSave.Left += 70;
            cmdExit.Left += 70;
            radioDark.Checked = true;
            AppSettings defaults = AppSettings.Current;
            Category.allowOpenAll = pnlAllowOpenAll.Checked = defaults.DefaultAllowOpenAll;
            Category.activateRunningWindow = chkActivateRunning.Checked = defaults.DefaultActivateRunningWindow;
            Category.showLabels = chkShowLabels.Checked = defaults.DefaultShowLabels;
            int defaultSize = Math.Max(0, Math.Min(2, defaults.DefaultIconSizeMode));
            Category.IconSizeMode = defaultSize;
            ApplyLocalization();
            txtGroupName.Text = Localization.T("group_name_placeholder");
            cmbIconSize.SelectedIndex = defaultSize;
        }

        private void ApplyLocalization()
        {
            this.Text = IsNew ? Localization.T("frm_new_group") : Localization.T("frm_edit_group");
            lblWidth.Text = Localization.T("lbl_width") + ":";
            lblAddGroupIcon.Text = Localization.T("lbl_change_group_icon");
            lblAddGroupIconDesc.Text = Localization.T("lbl_change_group_icon_desc");
            lblAddShortcut.Text = Localization.T("lbl_add_shortcut");
            radioDark.Text = Localization.T("radio_dark");
            radioLight.Text = Localization.T("radio_light");
            radioCustom.Text = Localization.T("radio_custom");
            lblOpacityTooltip.Text = Localization.T("lbl_opacity") + ":";
            pnlAllowOpenAll.Text = Localization.T("chk_allow_open_all");
            chkActivateRunning.Text = Localization.T("chk_activate_running");
            chkShowLabels.Text = Localization.T("chk_show_labels");
            lblIconSize.Text = Localization.T("lbl_icon_size") + ":";
            lblArguments.Text = Localization.T("lbl_arguments") + ":";
            lblShortcutIcon.Text = Localization.T("lbl_icon");
            cmdSelectShortcutIcon.Text = Localization.T("btn_select_icon");
            cmdResetShortcutIcon.Text = Localization.T("btn_reset");
            lblWorkingDirectory.Text = Localization.T("lbl_working_dir") + ":";
            cmdSelectDirectory.Text = Localization.T("btn_select_dir");
            lblShortcutPath.Text = Localization.T("lbl_executable_path") + ":";
            cmdSelectShortcutPath.Text = Localization.T("btn_select_file");
            cmdSave.Text = Localization.T("btn_save");
            cmdExit.Text = Localization.T("btn_exit");
            cmdDelete.Text = Localization.T("btn_delete");

            int currentSizeIdx = cmbIconSize.SelectedIndex;
            cmbIconSize.Items.Clear();
            cmbIconSize.Items.AddRange(new object[]
            {
                Localization.T("size_compact"),
                Localization.T("size_medium"),
                Localization.T("size_large")
            });
            if (currentSizeIdx >= 0 && currentSizeIdx < cmbIconSize.Items.Count)
                cmbIconSize.SelectedIndex = currentSizeIdx;
        }

        // CTOR for editing an existing group
        public frmGroup(frmClient client, Category category)
        {
            // Setting form profile
            System.Runtime.ProfileOptimization.StartProfile("frmGroup.Profile");

            InitializeComponent();
            InitializeDragAndDrop();

            // Setting properties
            Category = category;
            Client = client;
            IsNew = false;

            ApplyLocalization();

            // Setting control values from loaded group
            this.Text = Localization.T("frm_edit_group");
            txtGroupName.Text = Regex.Replace(Category.Name, @"(_)+", " ");
            pnlAllowOpenAll.Checked = category.allowOpenAll;
            chkActivateRunning.Checked = category.activateRunningWindow;
            chkShowLabels.Checked = category.showLabels;
            cmbIconSize.SelectedIndex = Math.Max(0, Math.Min(2, category.IconSizeMode));
            cmdAddGroupIcon.BackgroundImage = Category.LoadIconImage();
            lblNum.Text = Category.Width.ToString();
            lblOpacity.Text = Category.Opacity.ToString();
           
            if (Category.ColorString == null)  // Handles if groups is created from earlier releas w/o ColorString property
                Category.ColorString = System.Drawing.ColorTranslator.ToHtml(Color.FromArgb(31, 31, 31));

            Color categoryColor = ImageFunctions.FromString(Category.ColorString);
            
            if (categoryColor == Color.FromArgb(31, 31, 31))
                radioDark.Checked = true;
            else if (categoryColor == Color.FromArgb(230, 230, 230))
                radioLight.Checked = true;
            else
            {
                radioCustom.Checked = true;
                pnlCustomColor.Visible = true;
                pnlCustomColor.BackColor = categoryColor;
            }

            // Loading existing shortcutpanels
            int position = 0;
            foreach (ProgramShortcut psc in category.ShortcutList)
            {
                LoadShortcut(psc, position);
                position++;
            }
        }

        // Handle scaling etc(?) (WORK IN PROGRESS)
        private void frmGroup_Load(object sender, EventArgs e)
        {
            // Scaling form (WORK IN PROGRESS)
            this.MaximumSize = new Size(605, Screen.PrimaryScreen.WorkingArea.Height);
        }

        //--------------------------------------
        // SHORTCUT PANEL HANLDERS
        //--------------------------------------

        // Load up shortcut panel
        public void LoadShortcut(ProgramShortcut psc, int position)
        {
            pnlShortcuts.AutoScroll = false;
            ucProgramShortcut ucPsc = new ucProgramShortcut()
            {
                MotherForm = this,
                Shortcut = psc,
                Position = position,
            };
            pnlShortcuts.Controls.Add(ucPsc);
            ucPsc.Show();
            ucPsc.BringToFront();

            if (pnlShortcuts.Controls.Count < 6)
            {
                pnlShortcuts.Height += 50;
                pnlAddShortcut.Top += 50;
            }
            ucPsc.Location = new Point(25, (pnlShortcuts.Controls.Count * 50)-50);
            pnlShortcuts.AutoScroll = true;

        }

        // Adding shortcut by button
        private void pnlAddShortcut_Click(object sender, EventArgs e)
        {
            resetSelection();

            lblErrorShortcut.Visible = false; // resetting error msg

            if (Category.ShortcutList.Count >= 20)
            {
                lblErrorShortcut.Text = Localization.T("err_max_shortcuts");
                lblErrorShortcut.BringToFront();
                lblErrorShortcut.Visible = true;
            }


            OpenFileDialog openFileDialog = new OpenFileDialog // ask user to select exe file
            {
                InitialDirectory = @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs",
                Title = "Create New Shortcut",
                CheckFileExists = true,
                CheckPathExists = true,
                Multiselect = true,
                DefaultExt = "exe",
                Filter = "Exe or Shortcut (.exe, .lnk)|*.exe;*.lnk;*.url",
                RestoreDirectory = true,
                ReadOnlyChecked = true,
                DereferenceLinks = false
             };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (String file in openFileDialog.FileNames)
                {
                    addShortcut(file);
                }
                resetSelection();
            }

            if (pnlShortcuts.Controls.Count != 0)
            {
                pnlShortcuts.ScrollControlIntoView(pnlShortcuts.Controls[0]);
            }
        }

        // Handle dropped programs into the add program/shortcut field
        private void pnlDragDropExt(object sender, DragEventArgs e)
        {
            var files = (String[])e.Data.GetData(DataFormats.FileDrop);

            if (files == null)
            {
                ShellObjectCollection ShellObj = ShellObjectCollection.FromDataObject((System.Runtime.InteropServices.ComTypes.IDataObject)e.Data);

                foreach (ShellNonFileSystemItem item in ShellObj)
                {
                    addShortcut(item.ParsingName, true);
                }
            } else
            {
                // Loops through each file to make sure they exist and to add them directly to the shortcut list
                foreach (var file in files)
                {
                    if (extensionExt.Contains(Path.GetExtension(file)) && System.IO.File.Exists(file) || Directory.Exists(file))
                    {
                        addShortcut(file);
                    }
                }
            }

            if (pnlShortcuts.Controls.Count != 0)
            {
                pnlShortcuts.ScrollControlIntoView(pnlShortcuts.Controls[0]);
            }
            
            resetSelection();
        }

        // Handle adding the shortcut to list
        private void addShortcut(String file, bool isExtension = false)
        {
            String workingDirec = getProperDirectory(file);

            ProgramShortcut psc = new ProgramShortcut() { FilePath = Environment.ExpandEnvironmentVariables(file), isWindowsApp = isExtension, WorkingDirectory = workingDirec }; //Create new shortcut obj
            Category.ShortcutList.Add(psc); // Add to panel shortcut list
            LoadShortcut(psc, Category.ShortcutList.Count - 1);
        }

        // Delete shortcut
        public void DeleteShortcut(ProgramShortcut psc)
        {
            resetSelection();

            if (pendingCustomIcons.TryGetValue(psc, out Image pendingImg))
            {
                pendingImg?.Dispose();
                pendingCustomIcons.Remove(psc);
            }
            clearedCustomIcons.Remove(psc);

            Category.ShortcutList.Remove(psc);
            resetSelection();
            bool before = true;
            //int i = 0;

            foreach (ucProgramShortcut ucPsc in pnlShortcuts.Controls)
            {
                if (before)
                {
                    ucPsc.Top -= 50;
                    ucPsc.Position -= 1;
                }
                if (ucPsc.Shortcut == psc)
                {
                    //i = pnlShortcuts.Controls.IndexOf(ucPsc);

                    int controlIndex = pnlShortcuts.Controls.IndexOf(ucPsc);

                    pnlShortcuts.Controls.Remove(ucPsc);

                    if (controlIndex + 1 != pnlShortcuts.Controls.Count)
                    {
                        try
                        {
                            pnlShortcuts.ScrollControlIntoView(pnlShortcuts.Controls[controlIndex]);
                        } catch
                        {
                            if (pnlShortcuts.Controls.Count != 0)
                            {
                                pnlShortcuts.ScrollControlIntoView(pnlShortcuts.Controls[controlIndex - 1]);
                            }
                        }
                    }

                    before = false;
                }
            }

            if (pnlShortcuts.Controls.Count < 5)
            {
                pnlShortcuts.Height -= 50;
                pnlAddShortcut.Top -= 50;
            }
        }

        // Change positions of shortcut panels
        public void Swap<T>(IList<T> list, int indexA, int indexB)
        {
            resetSelection();
            if (indexA < 0 || indexB < 0 || indexA >= Category.ShortcutList.Count || indexB >= Category.ShortcutList.Count || indexA == indexB)
                return;

            MoveShortcut(indexA, indexB);
        }

        private void InitializeDragAndDrop()
        {
            if (components == null)
            {
                components = new System.ComponentModel.Container();
            }

            dragScrollTimer = new Timer(components)
            {
                Interval = 25
            };
            dragScrollTimer.Tick += DragScrollTimer_Tick;
        }

        public void BeginShortcutDrag(ucProgramShortcut shortcut)
        {
            if (shortcut == null || Category.ShortcutList.Count <= 1)
                return;

            resetSelection();
            draggingShortcut = shortcut;
            draggingShortcut.ucDragging(true);
            Cursor = Cursors.SizeAll;
            dragScrollTimer.Start();
        }

        public void UpdateShortcutDrag()
        {
            if (draggingShortcut == null || Category.ShortcutList.Count <= 1)
                return;

            Point clientPt = pnlShortcuts.PointToClient(Cursor.Position);
            int virtualY = clientPt.Y - pnlShortcuts.AutoScrollPosition.Y;
            int targetIndex = virtualY / 50;

            if (targetIndex < 0)
                targetIndex = 0;
            else if (targetIndex >= Category.ShortcutList.Count)
                targetIndex = Category.ShortcutList.Count - 1;

            int currentIndex = draggingShortcut.Position;
            if (targetIndex != currentIndex)
            {
                MoveShortcut(currentIndex, targetIndex);
            }
        }

        public void EndShortcutDrag()
        {
            dragScrollTimer.Stop();
            Cursor = Cursors.Default;

            if (draggingShortcut != null)
            {
                draggingShortcut.ucDragging(false);
                draggingShortcut = null;
            }
        }

        private void DragScrollTimer_Tick(object sender, EventArgs e)
        {
            if (draggingShortcut == null)
            {
                dragScrollTimer.Stop();
                return;
            }

            if ((Control.MouseButtons & MouseButtons.Left) == 0)
            {
                EndShortcutDrag();
                return;
            }

            Point clientPt = pnlShortcuts.PointToClient(Cursor.Position);
            int maxScrollY = Math.Max(0, pnlShortcuts.DisplayRectangle.Height - pnlShortcuts.ClientSize.Height);

            if (maxScrollY > 0)
            {
                const int edgeZone = 25;
                int scrollDelta = 0;

                if (clientPt.Y < edgeZone)
                {
                    int dist = edgeZone - clientPt.Y;
                    scrollDelta = -Math.Max(4, Math.Min(18, dist / 3 + 4));
                }
                else if (clientPt.Y > pnlShortcuts.ClientSize.Height - edgeZone)
                {
                    int dist = clientPt.Y - (pnlShortcuts.ClientSize.Height - edgeZone);
                    scrollDelta = Math.Max(4, Math.Min(18, dist / 3 + 4));
                }

                if (scrollDelta != 0)
                {
                    int currentScrollY = -pnlShortcuts.AutoScrollPosition.Y;
                    int nextScrollY = Math.Max(0, Math.Min(maxScrollY, currentScrollY + scrollDelta));
                    if (nextScrollY != currentScrollY)
                    {
                        pnlShortcuts.AutoScrollPosition = new Point(0, nextScrollY);
                    }
                }
            }

            UpdateShortcutDrag();
        }

        private void MoveShortcut(int fromIndex, int toIndex)
        {
            ProgramShortcut item = Category.ShortcutList[fromIndex];
            Category.ShortcutList.RemoveAt(fromIndex);
            Category.ShortcutList.Insert(toIndex, item);

            pnlShortcuts.SuspendLayout();
            try
            {
                foreach (ucProgramShortcut uc in pnlShortcuts.Controls)
                {
                    int newPos = Category.ShortcutList.IndexOf(uc.Shortcut);
                    if (newPos != -1)
                    {
                        uc.Position = newPos;
                        uc.Location = new Point(25, newPos * 50 + pnlShortcuts.AutoScrollPosition.Y);
                        uc.UpdateOrderButtons();
                    }
                }

                for (int i = 0; i < Category.ShortcutList.Count; i++)
                {
                    foreach (ucProgramShortcut uc in pnlShortcuts.Controls)
                    {
                        if (uc.Shortcut == Category.ShortcutList[i])
                        {
                            pnlShortcuts.Controls.SetChildIndex(uc, i);
                            break;
                        }
                    }
                }
            }
            finally
            {
                pnlShortcuts.ResumeLayout(true);
            }
        }



        //--------------------------------------
        // IMAGE HANDLERS
        //--------------------------------------

        // Adding icon by button
        private void cmdAddGroupIcon_Click(object sender, EventArgs e)
        {
            resetSelection();

            lblErrorIcon.Visible = false;  //resetting error msg

            OpenFileDialog openFileDialog = new OpenFileDialog  // ask user to select img as group icon
            {
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                Title = "Select Group Icon",
                CheckFileExists = true,
                CheckPathExists = true,
                DefaultExt = "img",
                Filter = "Image files and exec (*.jpg, *.jpeg, *.jpe, *.jfif, *.png, *.exe, *.ico) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png; *.ico; *.exe",
                FilterIndex = 2,
                RestoreDirectory = true,
                ReadOnlyChecked = true,
                DereferenceLinks = false,
        };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {

                String imageExtension = Path.GetExtension(openFileDialog.FileName).ToLower();

                handleIcon(openFileDialog.FileName, imageExtension);
            }
        }

        // Handle drag and dropped images
        private void pnlDragDropImg(object sender, DragEventArgs e)
        {
            resetSelection();

            var files = (String[])e.Data.GetData(DataFormats.FileDrop);

            String imageExtension = Path.GetExtension(files[0]).ToLower();

            if (files.Length == 1 && newExt.Contains(imageExtension) && System.IO.File.Exists(files[0]))
            {
                // Checks if the files being added/dropped are an .exe or .lnk in which tye icons need to be extracted/processed
                handleIcon(files[0], imageExtension);
            }
        }

        private void handleIcon(String file, String imageExtension)
        {
            // Checks if the files being added/dropped are an .exe or .lnk in which tye icons need to be extracted/processed
            if (specialImageExt.Contains(imageExtension))
            {
                if (imageExtension == ".lnk")
                {
                    cmdAddGroupIcon.BackgroundImage = handleLnkExt(file);
                }
                else
                {
                    cmdAddGroupIcon.BackgroundImage = Icon.ExtractAssociatedIcon(file).ToBitmap();
                }
            }
            else
            {
                cmdAddGroupIcon.BackgroundImage = Image.FromFile(file);
            }
            lblAddGroupIcon.Text = "Change group icon";
        }

        // Handle returning images of icon files (.lnk)
        public static Bitmap handleLnkExt(String file)
        {
            IWshShortcut lnkIcon = (IWshShortcut)new WshShell().CreateShortcut(file);
            String[] icLocation = lnkIcon.IconLocation.Split(',');
            // Check if iconLocation exists to get an .ico from; if not then take the image from the .exe it is referring to
            // Checks for link iconLocations as those are used by some applications
            if (icLocation[0] != "" && !lnkIcon.IconLocation.Contains("http"))
            {
                return Icon.ExtractAssociatedIcon(Path.GetFullPath(Environment.ExpandEnvironmentVariables(icLocation[0]))).ToBitmap();
            }
            else if (icLocation[0] == "" && lnkIcon.TargetPath == "")
            {
                return handleWindowsApp.getWindowsAppIcon(file);
            } else
            {
                return Icon.ExtractAssociatedIcon(Path.GetFullPath(Environment.ExpandEnvironmentVariables(lnkIcon.TargetPath))).ToBitmap();
            }
        }


        public static String handleExtName(String file)
        {
            string fileName = Path.GetFileName(file);
            file = Path.GetDirectoryName(Path.GetFullPath(file));
            Shell32.Folder shellFolder = shell.NameSpace(file);
            Shell32.FolderItem shellItem = shellFolder.Items().Item(fileName);

            return shellItem.Name;
        }

        // Below two functions highlights the background as you would if you hovered over it with a mosue
        // Use checkExtension to allow file dropping after a series of checks
        // Only highlights if the files being dropped are valid in extension wise
        private void pnlDragDropEnterExt(object sender, DragEventArgs e)
        {
            resetSelection();

            if (checkExtensions(e, extensionExt))
            {
                pnlAddShortcut.BackColor = Color.FromArgb(23, 23, 23);
            }
        }

        private void pnlDragDropEnterImg(object sender, DragEventArgs e)
        {
            resetSelection();

            if (checkExtensions(e, imageExt.Concat(specialImageExt).ToArray()))
            {
                pnlGroupIcon.BackColor = Color.FromArgb(23, 23, 23);
            }
        }

        // Series of checks to make sure it can be dropped
        private Boolean checkExtensions(DragEventArgs e, String[] exts)
        {

            // Make sure the file can be dragged dropped
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return false;

            if (e.Data.GetDataPresent("Shell IDList Array"))
            {
                 e.Effect = e.AllowedEffect;
                 return true;
            }


            // Get the list of files of the files dropped
            String[] files = (String[])e.Data.GetData(DataFormats.FileDrop);

            // Loop through each file and make sure the extension is allowed as defined by a series of arrays at the top of the script
            foreach (var file in files)
            {
                String ext = Path.GetExtension(file);

                if (exts.Contains(ext.ToLower()) || Directory.Exists(file))
                {
                    // Gives the effect that it can be dropped and unlocks the ability to drop files in
                    e.Effect = DragDropEffects.Copy;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        //--------------------------------------
        // SAVE/EXIT/DELETE GROUP
        //--------------------------------------

        // Exit editor
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
            Client.Reload(); //flush and reload category panels
        }

        // Save group
        private void cmdSave_Click(object sender, EventArgs e)
        {
            resetSelection();

            //List <Directory> directories = 

            string groupTitle = txtGroupName.Text.Trim();
            string normalizedTitle = Regex.Replace(groupTitle, @"\s+", "_");

            if (groupTitle == Localization.T("group_name_placeholder") || string.IsNullOrWhiteSpace(groupTitle)) // Verify category name
            {
                lblErrorTitle.Text = Localization.T("err_select_name");
                lblErrorTitle.Visible = true;
            }
            else if (IsNew && Directory.Exists(@MainPath.path + @"\config\" + normalizedTitle) ||
                     !IsNew && Category.Name != normalizedTitle && Directory.Exists(@MainPath.path + @"\config\" + normalizedTitle))
            {
                lblErrorTitle.Text = Localization.T("err_group_exists");
                lblErrorTitle.Visible = true;
            }
            else if (!Regex.IsMatch(groupTitle, @"^[\p{L}\p{N} _\-]+$"))
            {
                lblErrorTitle.Text = Localization.T("err_invalid_chars");
                lblErrorTitle.Visible = true;
            }
            else if (cmdAddGroupIcon.BackgroundImage ==
                global::client.Properties.Resources.AddWhite) // Verify icon
            {
                lblErrorIcon.Text = Localization.T("err_select_icon");
                lblErrorIcon.Visible = true;
            }
            else if (Category.ShortcutList.Count == 0) // Verify shortcuts
            {
                lblErrorShortcut.Text = Localization.T("err_min_shortcut");
                lblErrorShortcut.Visible = true;
            }
            else
            {
                try
                {

                    foreach(ProgramShortcut shortcutModifiedItem in shortcutChanged)
                    {
                        if (!Directory.Exists(shortcutModifiedItem.WorkingDirectory))
                        {
                            shortcutModifiedItem.WorkingDirectory = getProperDirectory(shortcutModifiedItem.FilePath);
                        }
                    }


                    PreloadExistingCustomIcons();

                    if (!IsNew)
                    {
                        //
                        // Delete old config
                        //
                        string configPath = @MainPath.path + @"\config\" + Category.Name;
                        string shortcutPath = @MainPath.path + @"\Shortcuts\" + Regex.Replace(Category.Name, @"(_)+", " ") + ".lnk";

                        try
                        {
                            IFileManager fm = new TxFileManager();
                            using (TransactionScope scope1 = new TransactionScope())
                            {
                                fm.DeleteDirectory(configPath);
                                fm.Delete(shortcutPath);
                                scope1.Complete();
                            }
                        } catch (Exception)
                        {
                            MessageBox.Show(Localization.T("msg_close_programs_save"));
                            return;
                        }
                    }
                    //
                    // Creating new config
                    //
                    //int width = int.Parse(lblNum.Text);

                    Category.Width = int.Parse(lblNum.Text);

                    //Category category = new Category(txtGroupName.Text, Category.ShortcutList, width, System.Drawing.ColorTranslator.ToHtml(CategoryColor), Category.Opacity); // Instantiate category

                    // Normalize string so it can be used in path; remove spaces
                    Category.Name = Regex.Replace(txtGroupName.Text, @"\s+", "_");

                    Category.CreateConfig(cmdAddGroupIcon.BackgroundImage, pendingCustomIcons); // Creating group config files
                    Client.LoadCategory(Path.GetFullPath(@"config\" + Category.Name)); // Loading visuals
                    
                    this.Dispose();
                    Client.Reload();
                }
                catch (IOException ex)
                {
                    MessageBox.Show(ex.Message);
                }

                Client.Reset();
            }

        }

        // Delete group
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            resetSelection();

            try
            {
                string configPath = @MainPath.path + @"\config\" + Category.Name;
                string shortcutPath = @MainPath.path + @"\Shortcuts\" + Regex.Replace(Category.Name, @"(_)+", " ") + ".lnk";

                var dir = new DirectoryInfo(configPath);

                try
                {
                    IFileManager fm = new TxFileManager();
                    using (TransactionScope scope1 = new TransactionScope())
                    {
                        fm.DeleteDirectory(configPath);
                        fm.Delete(shortcutPath);
                        this.Hide();
                        this.Dispose();
                        Client.Reload(); //flush and reload category panels
                        scope1.Complete();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show(Localization.T("msg_close_programs_delete"));
                    return;
                }

            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message);
            }
            Client.Reset();

        }

        //--------------------------------------
        // UI CUSTOMIZATION
        //--------------------------------------

        // Change category width
        private void cmdWidthUp_Click(object sender, EventArgs e)
        {
            resetSelection();

            int num = int.Parse(lblNum.Text);
            if (num > 19)
            {
                lblErrorNum.Text = "Max width";
                lblErrorNum.Visible = true;
            }
            else
            {
                num++;
                lblErrorNum.Visible = false;
                lblNum.Text = num.ToString();
            }
        }
        private void cmdWidthDown_Click(object sender, EventArgs e)
        {
            resetSelection();

            int num = int.Parse(lblNum.Text);
            if (num == 1)
            {
                lblErrorNum.Text = "Width cant be less than 1";
                lblErrorNum.Visible = true;
            }
            else
            {
                num--;
                lblErrorNum.Visible = false;
                lblNum.Text = num.ToString();
            }
        }

        // Color radio buttons
        private void radioCustom_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                Category.ColorString = System.Drawing.ColorTranslator.ToHtml(colorDialog.Color);
                pnlCustomColor.Visible = true;
                pnlCustomColor.BackColor = colorDialog.Color;
            }
        }

        private void radioDark_Click(object sender, EventArgs e)
        {
            Category.ColorString = System.Drawing.ColorTranslator.ToHtml(Color.FromArgb(31, 31, 31));
            pnlCustomColor.Visible = false;
        }

        private void radioLight_Click(object sender, EventArgs e)
        {
            Category.ColorString = System.Drawing.ColorTranslator.ToHtml(Color.FromArgb(230, 230, 230));
            pnlCustomColor.Visible = false;
        }

        // Opacity buttons
        private void numOpacUp_Click(object sender, EventArgs e)
        {
            double op = double.Parse(lblOpacity.Text);
            op += 10;
            Category.Opacity = op;
            lblOpacity.Text = op.ToString();
            numOpacDown.Enabled = true;
            numOpacDown.BackgroundImage = global::client.Properties.Resources.NumDownWhite;

            if (op > 90)
            {
                numOpacUp.Enabled = false;
                numOpacUp.BackgroundImage = global::client.Properties.Resources.NumUpGray;
            }
        }

        private void numOpacDown_Click(object sender, EventArgs e)
        {
            double op = double.Parse(lblOpacity.Text);
            op -= 10;
            Category.Opacity = op;
            lblOpacity.Text = op.ToString();
            numOpacUp.Enabled = true;
            numOpacUp.BackgroundImage = global::client.Properties.Resources.NumUpWhite;

            if (op < 10)
            {
                numOpacDown.Enabled = false;
                numOpacDown.BackgroundImage = global::client.Properties.Resources.NumDownGray;
            }
        }

        //--------------------------------------
        // FORM VISUAL INTERACTIONS
        //--------------------------------------

        private void pnlGroupIcon_MouseEnter(object sender, EventArgs e)
        {
            pnlGroupIcon.BackColor = Color.FromArgb(23, 23, 23);
        }

        private void pnlGroupIcon_MouseLeave(object sender, EventArgs e)
        {
            pnlGroupIcon.BackColor = Color.FromArgb(31, 31, 31);
        }

        private void pnlAddShortcut_MouseEnter(object sender, EventArgs e)
        {
            pnlAddShortcut.BackColor = Color.FromArgb(23, 23, 23);
        }

        private void pnlAddShortcut_MouseLeave(object sender, EventArgs e)
        {
            pnlAddShortcut.BackColor = Color.FromArgb(31, 31, 31);
        }

        // Handles placeholder text for group name
        private void txtGroupName_MouseClick(object sender, MouseEventArgs e)
        {
            resetSelection();
            if (txtGroupName.Text == Localization.T("group_name_placeholder"))
                txtGroupName.Text = "";
        }

        private void txtGroupName_Leave(object sender, EventArgs e)
        {
            if (txtGroupName.Text == "")
                txtGroupName.Text = Localization.T("group_name_placeholder");
        }

        // Error labels
        private void txtGroupName_TextChanged(object sender, EventArgs e)
        {
            lblErrorTitle.Visible = false;
        }

        //--------------------------------------
        // SHORTCUT/PRGORAM SELECTION
        //--------------------------------------

        // Deselect selected program/shortcut
        public void resetSelection()
        {
            pnlArgumentTextbox.Enabled = false;
            pnlWorkingDirectory.Enabled = false;
            cmdSelectDirectory.Enabled = false;
            pnlShortcutPath.Enabled = false;
            cmdSelectShortcutPath.Enabled = false;
            picShortcutIcon.BackgroundImage = null;
            cmdResetShortcutIcon.Visible = false;
            if (selectedShortcut != null)
            {
                pnlColor.Visible = true;
                pnlArguments.Visible = false;
                selectedShortcut.ucDeselected();
                selectedShortcut.IsSelected = false;
                selectedShortcut = null;
            }
        }

        // Enable the argument textbox once a shortcut/program has been selected
        public void enableSelection(ucProgramShortcut passedShortcut)
        {
            selectedShortcut = passedShortcut;
            passedShortcut.ucSelected();
            passedShortcut.IsSelected = true;

            pnlArgumentTextbox.Text = Category.ShortcutList[selectedShortcut.Position].Arguments;
            pnlArgumentTextbox.Enabled = true;

            pnlWorkingDirectory.Text = Category.ShortcutList[selectedShortcut.Position].WorkingDirectory;
            pnlWorkingDirectory.Enabled = true;
            cmdSelectDirectory.Enabled = true;

            suppressShortcutPathChange = true;
            pnlShortcutPath.Text = Category.ShortcutList[selectedShortcut.Position].FilePath;
            suppressShortcutPathChange = false;
            pnlShortcutPath.Enabled = true;
            cmdSelectShortcutPath.Enabled = true;

            picShortcutIcon.BackgroundImage = passedShortcut.logo;
            cmdResetShortcutIcon.Visible = HasCustomIcon(passedShortcut.Shortcut);

            pnlColor.Visible = false;
            pnlArguments.Visible = true;
        }

        public Image GetPendingCustomIcon(ProgramShortcut psc)
        {
            if (psc != null && pendingCustomIcons.TryGetValue(psc, out Image img))
                return img;
            return null;
        }

        public bool IsCustomIconCleared(ProgramShortcut psc)
        {
            return psc != null && clearedCustomIcons.Contains(psc);
        }

        private bool HasCustomIcon(ProgramShortcut psc)
        {
            if (psc == null)
                return false;
            if (pendingCustomIcons.ContainsKey(psc))
                return true;
            return !clearedCustomIcons.Contains(psc) && !string.IsNullOrEmpty(psc.CustomIconPath);
        }

        private void PreloadExistingCustomIcons()
        {
            if (Category.ShortcutList == null || string.IsNullOrEmpty(Category.Name))
                return;

            foreach (ProgramShortcut psc in Category.ShortcutList)
            {
                if (pendingCustomIcons.ContainsKey(psc) || clearedCustomIcons.Contains(psc))
                    continue;

                if (!string.IsNullOrEmpty(psc.CustomIconPath))
                {
                    string existingPath = Path.Combine(MainPath.path, "config", Category.Name, "Icons", psc.CustomIconPath);
                    if (System.IO.File.Exists(existingPath))
                    {
                        using (MemoryStream ms = new MemoryStream(System.IO.File.ReadAllBytes(existingPath)))
                        using (Image img = Image.FromStream(ms))
                        {
                            pendingCustomIcons[psc] = new Bitmap(img);
                        }
                    }
                }
            }
        }

        private void cmdSelectShortcutIcon_Click(object sender, EventArgs e)
        {
            if (selectedShortcut == null)
                return;

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = Localization.T("btn_select_icon"),
                CheckFileExists = true,
                CheckPathExists = true,
                Filter = "Icon & Image files (*.png, *.jpg, *.jpeg, *.bmp, *.ico, *.exe, *.dll)|*.png;*.jpg;*.jpeg;*.jpe;*.jfif;*.bmp;*.ico;*.exe;*.dll|Executable & DLL files (*.exe, *.dll)|*.exe;*.dll|Image files (*.png, *.jpg, *.jpeg, *.bmp, *.ico)|*.png;*.jpg;*.jpeg;*.jpe;*.jfif;*.bmp;*.ico",
                RestoreDirectory = true
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string file = openFileDialog.FileName;
            string ext = Path.GetExtension(file).ToLowerInvariant();
            Bitmap chosenBitmap = null;

            try
            {
                if (ext == ".exe" || ext == ".dll")
                {
                    List<Bitmap> extracted = IconExtractor.ExtractIconsFromFile(file, 48);
                    if (extracted.Count == 0)
                    {
                        MessageBox.Show(Localization.T("msg_no_icons_found"), Localization.T("btn_select_icon"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else if (extracted.Count == 1)
                    {
                        chosenBitmap = extracted[0];
                    }
                    else
                    {
                        using (frmIconPicker picker = new frmIconPicker(extracted, Path.GetFileName(file)))
                        {
                            if (picker.ShowDialog(this) == DialogResult.OK && picker.SelectedIcon != null)
                            {
                                chosenBitmap = picker.SelectedIcon;
                            }
                        }

                        foreach (Bitmap bmp in extracted)
                            bmp.Dispose();
                    }
                }
                else
                {
                    chosenBitmap = IconExtractor.LoadIconFromImageFile(file);
                }

                if (chosenBitmap == null)
                    return;

                ProgramShortcut targetShortcut = selectedShortcut.Shortcut;
                if (pendingCustomIcons.TryGetValue(targetShortcut, out Image oldPending))
                {
                    oldPending?.Dispose();
                }

                pendingCustomIcons[targetShortcut] = chosenBitmap;
                clearedCustomIcons.Remove(targetShortcut);

                selectedShortcut.SetCustomIcon(chosenBitmap);
                picShortcutIcon.BackgroundImage = selectedShortcut.logo;
                cmdResetShortcutIcon.Visible = true;
            }
            catch (Exception ex)
            {
                chosenBitmap?.Dispose();
                MessageBox.Show($"{Localization.T("msg_could_not_load_icon")}: {ex.Message}", Localization.T("btn_select_icon"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdResetShortcutIcon_Click(object sender, EventArgs e)
        {
            if (selectedShortcut == null)
                return;

            ProgramShortcut targetShortcut = selectedShortcut.Shortcut;
            if (pendingCustomIcons.TryGetValue(targetShortcut, out Image oldPending))
            {
                oldPending?.Dispose();
                pendingCustomIcons.Remove(targetShortcut);
            }

            clearedCustomIcons.Add(targetShortcut);
            targetShortcut.CustomIconPath = "";

            selectedShortcut.ResetToDefaultIcon();
            picShortcutIcon.BackgroundImage = selectedShortcut.logo;
            cmdResetShortcutIcon.Visible = false;
        }

        // Set the argument property to whatever the user set
        private void pnlArgumentTextbox_TextChanged(object sender, EventArgs e)
        {
            Category.ShortcutList[selectedShortcut.Position].Arguments = pnlArgumentTextbox.Text;
        }

        // Clear textbox focus
        private void pnlArgumentTextbox_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lblAddGroupIcon.Focus();


                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Manage the checkbox allowing opening all shortcuts
        private void pnlAllowOpenAll_CheckedChanged(object sender, EventArgs e)
        {
            Category.allowOpenAll = pnlAllowOpenAll.Checked;
        }

        private void chkActivateRunning_CheckedChanged(object sender, EventArgs e)
        {
            Category.activateRunningWindow = chkActivateRunning.Checked;
        }

        private void chkShowLabels_CheckedChanged(object sender, EventArgs e)
        {
            Category.showLabels = chkShowLabels.Checked;
        }

        private void cmbIconSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIconSize.SelectedIndex >= 0)
            {
                Category.IconSizeMode = cmbIconSize.SelectedIndex;
            }
        }

        private void cmdSelectDirectory_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog openFileDialog = new CommonOpenFileDialog()
            {
                EnsurePathExists = true,
                IsFolderPicker = true,
                InitialDirectory = Category.ShortcutList[selectedShortcut.Position].WorkingDirectory
            };

            if (openFileDialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                this.Focus();
                pnlWorkingDirectory.Text = openFileDialog.FileName;
                Category.ShortcutList[selectedShortcut.Position].WorkingDirectory = openFileDialog.FileName;
            }
        }

        private void cmdSelectShortcutPath_Click(object sender, EventArgs e)
        {
            if (selectedShortcut == null)
                return;

            ProgramShortcut shortcut = Category.ShortcutList[selectedShortcut.Position];
            string initialDir = @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs";
            try
            {
                if (!string.IsNullOrWhiteSpace(shortcut.FilePath))
                {
                    string parent = Path.GetDirectoryName(shortcut.FilePath);
                    if (!string.IsNullOrWhiteSpace(parent) && Directory.Exists(parent))
                        initialDir = parent;
                    else if (!string.IsNullOrWhiteSpace(shortcut.WorkingDirectory) && Directory.Exists(shortcut.WorkingDirectory))
                        initialDir = shortcut.WorkingDirectory;
                }
            }
            catch { }

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = initialDir,
                Title = Localization.T("btn_select_file"),
                CheckFileExists = true,
                CheckPathExists = true,
                Filter = "Exe or Shortcut (.exe, .lnk, .url)|*.exe;*.lnk;*.url|All files (*.*)|*.*",
                RestoreDirectory = true,
                DereferenceLinks = false
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                this.Focus();
                string oldDir = getProperDirectory(shortcut.FilePath);
                shortcut.isWindowsApp = false;
                pnlShortcutPath.Text = openFileDialog.FileName;

                if (string.IsNullOrWhiteSpace(shortcut.WorkingDirectory) ||
                    string.Equals(shortcut.WorkingDirectory.TrimEnd('\\'), oldDir?.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                {
                    pnlWorkingDirectory.Text = getProperDirectory(openFileDialog.FileName);
                }
            }
        }

        private void pnlShortcutPath_TextChanged(object sender, EventArgs e)
        {
            if (suppressShortcutPathChange || selectedShortcut == null)
                return;

            ProgramShortcut shortcut = Category.ShortcutList[selectedShortcut.Position];
            shortcut.FilePath = pnlShortcutPath.Text.Trim();

            if (!shortcutChanged.Contains(shortcut))
                shortcutChanged.Add(shortcut);

            if (!HasCustomIcon(shortcut) && (System.IO.File.Exists(shortcut.FilePath) || Directory.Exists(shortcut.FilePath)))
            {
                selectedShortcut.ResetToDefaultIcon();
                picShortcutIcon.BackgroundImage = selectedShortcut.logo;
            }
        }

        private void pnlWorkingDirectory_TextChanged(object sender, EventArgs e)
        {
            Category.ShortcutList[selectedShortcut.Position].WorkingDirectory = pnlWorkingDirectory.Text;

            if (!shortcutChanged.Contains(Category.ShortcutList[selectedShortcut.Position]))
            {
                shortcutChanged.Add(Category.ShortcutList[selectedShortcut.Position]);
            }
        }

        private String getProperDirectory(String file)
        {
            try {
                if (Path.GetExtension(file).ToLower() == ".lnk")
                {
                    IWshShortcut extension = (IWshShortcut)new WshShell().CreateShortcut(file);

                    return Path.GetDirectoryName(extension.TargetPath);
                }
                else
                {
                    return Path.GetDirectoryName(file);
                }
            } catch (Exception)
            {
                return MainPath.exeString;
            }
        }

        private void frmGroup_MouseClick(object sender, MouseEventArgs e)
        {
            resetSelection();
        }
    }
}
