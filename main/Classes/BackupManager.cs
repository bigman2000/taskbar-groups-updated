using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace client.Classes
{
    public static class BackupManager
    {
        private const string ManifestFileName = "backup-manifest.txt";

        public static void ExportFullBackup(string destinationPath)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "TaskbarGroupsBackup_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(tempDir);
                File.WriteAllText(Path.Combine(tempDir, ManifestFileName), "TaskbarGroupsFullBackup=1" + Environment.NewLine);

                string sourceConfig = Path.Combine(MainPath.path, "config");
                string targetConfig = Path.Combine(tempDir, "config");
                if (Directory.Exists(sourceConfig))
                    CopyDirectory(sourceConfig, targetConfig);
                else
                    Directory.CreateDirectory(targetConfig);

                if (File.Exists(destinationPath))
                    File.Delete(destinationPath);

                ZipFile.CreateFromDirectory(tempDir, destinationPath);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            }
        }

        public static int RestoreFullBackup(string archivePath)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "TaskbarGroupsRestore_" + Guid.NewGuid().ToString("N"));
            try
            {
                ZipFile.ExtractToDirectory(archivePath, tempDir);

                string sourceConfig = Path.Combine(tempDir, "config");
                if (!Directory.Exists(sourceConfig))
                {
                    bool hasManifest = File.Exists(Path.Combine(tempDir, ManifestFileName));
                    bool hasGroupSubdir = false;
                    foreach (string subDir in Directory.GetDirectories(tempDir))
                    {
                        if (File.Exists(Path.Combine(subDir, "ObjectData.xml")))
                        {
                            hasGroupSubdir = true;
                            break;
                        }
                    }

                    if (!hasManifest && !hasGroupSubdir)
                        throw new InvalidDataException(Localization.T("backup_invalid_archive"));

                    sourceConfig = tempDir;
                }

                string liveConfigDir = Path.Combine(MainPath.path, "config");
                string liveShortcutsDir = Path.Combine(MainPath.path, "Shortcuts");
                Directory.CreateDirectory(liveConfigDir);
                Directory.CreateDirectory(liveShortcutsDir);

                foreach (string file in Directory.GetFiles(sourceConfig))
                {
                    string fileName = Path.GetFileName(file);
                    if (string.Equals(fileName, ManifestFileName, StringComparison.OrdinalIgnoreCase))
                        continue;
                    File.Copy(file, Path.Combine(liveConfigDir, fileName), true);
                }

                int restoredGroups = 0;
                foreach (string groupDir in Directory.GetDirectories(sourceConfig))
                {
                    if (!File.Exists(Path.Combine(groupDir, "ObjectData.xml")))
                        continue;

                    string groupName = Path.GetFileName(groupDir);
                    string targetGroupDir = Path.Combine(liveConfigDir, groupName);
                    if (Directory.Exists(targetGroupDir))
                        Directory.Delete(targetGroupDir, true);

                    CopyDirectory(groupDir, targetGroupDir);

                    string shortcutDisplayName = Regex.Replace(groupName, @"(_)+", " ");
                    string tempLnk = Path.Combine(targetGroupDir, groupName + ".lnk");
                    string finalLnk = Path.GetFullPath(Path.Combine(liveShortcutsDir, shortcutDisplayName + ".lnk"));
                    ShellLink.InstallShortcut(
                        Path.GetFullPath(MainPath.exeString),
                        "bigman2000.taskbarGroupUpdated.menu." + groupName,
                        targetGroupDir + " shortcut",
                        Path.GetFullPath(targetGroupDir),
                        Path.GetFullPath(Path.Combine(targetGroupDir, "GroupIcon.ico")),
                        tempLnk,
                        groupName
                    );
                    if (File.Exists(finalLnk))
                        File.Delete(finalLnk);
                    File.Move(tempLnk, finalLnk);

                    restoredGroups++;
                }

                AppSettings.Load();
                string langPath = Path.Combine(liveConfigDir, "lang.txt");
                if (File.Exists(langPath))
                {
                    string code = File.ReadAllText(langPath).Trim();
                    if (!string.IsNullOrEmpty(code))
                        Localization.SetLanguage(code);
                }

                return restoredGroups;
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            }
        }

        public static int RebuildAllIconCaches()
        {
            string configDir = Path.Combine(MainPath.path, "config");
            if (!Directory.Exists(configDir))
                return 0;

            int rebuiltCount = 0;
            foreach (string groupDir in Directory.GetDirectories(configDir))
            {
                if (!File.Exists(Path.Combine(groupDir, "ObjectData.xml")))
                    continue;

                string iconsDir = Path.Combine(groupDir, "Icons");
                Dictionary<string, byte[]> preservedCustomIcons = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
                if (Directory.Exists(iconsDir))
                {
                    foreach (string customFile in Directory.GetFiles(iconsDir, "custom_*.png"))
                    {
                        preservedCustomIcons[Path.GetFileName(customFile)] = File.ReadAllBytes(customFile);
                    }
                }

                Category cat = new Category(groupDir);
                cat.cacheIcons();

                if (preservedCustomIcons.Count > 0)
                {
                    Directory.CreateDirectory(iconsDir);
                    foreach (KeyValuePair<string, byte[]> kvp in preservedCustomIcons)
                    {
                        File.WriteAllBytes(Path.Combine(iconsDir, kvp.Key), kvp.Value);
                    }
                }

                rebuiltCount++;
            }

            return rebuiltCount;
        }

        public static int ClearJitProfiles()
        {
            string jitDir = Path.Combine(MainPath.path, "JITComp");
            if (!Directory.Exists(jitDir))
                return 0;

            int deletedCount = 0;
            foreach (string file in Directory.GetFiles(jitDir))
            {
                try
                {
                    File.Delete(file);
                    deletedCount++;
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            return deletedCount;
        }

        private static void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            }
            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                CopyDirectory(subDir, Path.Combine(destDir, Path.GetFileName(subDir)));
            }
        }
    }
}
