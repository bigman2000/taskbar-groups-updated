using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.Data.Json;

namespace client.Classes
{
    public sealed class ReleaseCheckResult
    {
        public string StatusKey;
        public string Tag;
        public string DownloadUrl;
        public bool IsUpdateAvailable;
    }

    public static class AppUpdater
    {
        private const string ReleasesApiUrl = "https://api.github.com/repos/bigman2000/taskbar-groups-updated/releases";

        public static async Task<ReleaseCheckResult> CheckLatestReleaseAsync(HttpClient httpClient)
        {
            try
            {
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, ReleasesApiUrl))
                {
                    request.Headers.Add("User-Agent", "taskbar-groups-updated");
                    using (HttpResponseMessage res = await httpClient.SendAsync(request))
                    {
                        res.EnsureSuccessStatusCode();
                        string responseBody = await res.Content.ReadAsStringAsync();

                        JsonArray releases = JsonArray.Parse(responseBody);
                        if (releases.Count == 0)
                            return new ReleaseCheckResult { StatusKey = "no_releases" };

                        JsonObject latest = releases[0].GetObject();
                        string tag = latest.ContainsKey("tag_name") ? latest["tag_name"].GetString() : string.Empty;
                        string downloadUrl = null;

                        if (latest.ContainsKey("assets") && latest["assets"].ValueType == JsonValueType.Array)
                        {
                            JsonArray assets = latest["assets"].GetArray();
                            foreach (IJsonValue item in assets)
                            {
                                JsonObject asset = item.GetObject();
                                string name = asset.ContainsKey("name") ? asset["name"].GetString() : string.Empty;
                                if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) && asset.ContainsKey("browser_download_url"))
                                {
                                    downloadUrl = asset["browser_download_url"].GetString();
                                    break;
                                }
                            }
                        }

                        bool isUpdateAvailable = false;
                        if (!string.IsNullOrWhiteSpace(tag) && !string.IsNullOrEmpty(downloadUrl))
                        {
                            Version latestVersion = ParseTagVersion(tag);
                            Version currentVersion = Assembly.GetEntryAssembly()?.GetName().Version;
                            if (latestVersion != null && currentVersion != null)
                                isUpdateAvailable = latestVersion > currentVersion;
                        }

                        return new ReleaseCheckResult
                        {
                            StatusKey = null,
                            Tag = tag,
                            DownloadUrl = downloadUrl,
                            IsUpdateAvailable = isUpdateAvailable
                        };
                    }
                }
            }
            catch
            {
                return new ReleaseCheckResult { StatusKey = "not_found" };
            }
        }

        private static Version ParseTagVersion(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
                return null;

            string raw = tag.Trim().TrimStart('v', 'V');
            string[] parts = raw.Split('.');
            if (parts.Length < 2)
                return null;

            int[] nums = new int[4];
            for (int i = 0; i < 4 && i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out nums[i]))
                    return null;
            }

            return new Version(nums[0], nums[1], nums[2], nums[3]);
        }

        public static async Task DownloadAndInstallAsync(HttpClient httpClient, string downloadUrl)
        {
            if (string.IsNullOrWhiteSpace(downloadUrl))
                throw new InvalidOperationException("Update download URL is missing.");

            string tempRoot = Path.Combine(Path.GetTempPath(), "TaskbarGroupsUpdate_" + Guid.NewGuid().ToString("N"));
            string zipPath = Path.Combine(tempRoot, "update.zip");
            string extractedDir = Path.Combine(tempRoot, "extracted");
            Directory.CreateDirectory(extractedDir);

            try
            {
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, downloadUrl))
                {
                    request.Headers.Add("User-Agent", "taskbar-groups-updated");
                    using (HttpResponseMessage response = await httpClient.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();
                        using (FileStream fs = File.Create(zipPath))
                        {
                            await response.Content.CopyToAsync(fs);
                        }
                    }
                }

                ZipFile.ExtractToDirectory(zipPath, extractedDir);

                string[] foundExes = Directory.GetFiles(extractedDir, "TaskbarGroups.exe", SearchOption.AllDirectories);
                if (foundExes.Length == 0)
                    throw new InvalidOperationException("TaskbarGroups.exe not found in update archive.");

                string sourceDir = Path.GetDirectoryName(foundExes[0]);
                int currentPid = Process.GetCurrentProcess().Id;

                string srcEsc = EscapePowerShellSingleQuoted(sourceDir);
                string dstEsc = EscapePowerShellSingleQuoted(MainPath.path);
                string exeEsc = EscapePowerShellSingleQuoted(MainPath.exeString);
                string tmpEsc = EscapePowerShellSingleQuoted(tempRoot);

                string script =
                    $"Wait-Process -Id {currentPid} -ErrorAction SilentlyContinue; " +
                    "Start-Sleep -Milliseconds 500; " +
                    $"Copy-Item -Path '{srcEsc}\\*' -Destination '{dstEsc}' -Recurse -Force; " +
                    $"Start-Process -FilePath '{exeEsc}'; " +
                    $"Remove-Item -LiteralPath '{tmpEsc}' -Recurse -Force -ErrorAction SilentlyContinue";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                Process.Start(psi);
                Application.Exit();
            }
            catch
            {
                try
                {
                    if (Directory.Exists(tempRoot))
                        Directory.Delete(tempRoot, true);
                }
                catch { }
                throw;
            }
        }

        private static string EscapePowerShellSingleQuoted(string value)
        {
            return (value ?? string.Empty).Replace("'", "''");
        }
    }
}
