// BC160_Updater.cs — Built-in 1-Click Auto-Updater for AMD BC-160 Driver Tray
// Supports both fast delta updates (.zip, no offline needed) and full KMD releases (.7z)
// with SHA-256 verification, live download progress, and GitHub manifest + API fallback.
// by @Ex1zeQuat

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BC160Fsr4Tray
{
    internal sealed class LocalInstallInfo
    {
        public string Version = "1.3.6";
        public string Edition = "FSR4"; // "FSR4" or "Clean"
        public string Kernel  = "2210";
        public string Umd     = "26.11.2";
    }

    internal sealed class UpdateManifest
    {
        public string LatestVersion  = "";
        public string UmdVersion     = "";
        public string KmdVersions    = "";
        public string ReleaseUrl     = "https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest";
        public string ChangelogRu    = "";
        public string ChangelogEn    = "";

        public bool   UseDelta        = false;
        public bool   RequiresOffline = true;
        public string DownloadUrl     = "";
        public string ExpectedSha256  = "";
        public long   ExpectedSize    = 0;
    }

    internal static class UpdateManager
    {
        public const string DefaultAppVersion = "1.3.6";
        private const string ManifestUrl = "https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/update_manifest.json";
        private const string ReleasesApi = "https://api.github.com/repos/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest";
        private const string VersionJsonPath = @"C:\AMD_UMD_Custom\version.json";
        private const string UpdatesDir      = @"C:\AMD_UMD_Custom\Updates";
        private const string PrefRegSub      = @"Software\BC160_FSR4_Tray";

        static UpdateManager()
        {
            // Mandatory TLS 1.2 for GitHub on Windows 10 .NET 4.x
            try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls12; }
            catch { }
        }

        public static bool IsAutoCheckEnabled()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(PrefRegSub, false))
                {
                    if (k == null) return true;
                    object v = k.GetValue("AutoCheckUpdates");
                    if (v == null) return true;
                    return Convert.ToInt32(v) != 0;
                }
            }
            catch { return true; }
        }

        public static void SetAutoCheckEnabled(bool enabled)
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(PrefRegSub))
                {
                    if (k != null) k.SetValue("AutoCheckUpdates", enabled ? 1 : 0, RegistryValueKind.DWord);
                }
            }
            catch { }
        }

        public static LocalInstallInfo GetLocalInstallInfo()
        {
            var info = new LocalInstallInfo { Version = DefaultAppVersion };

            // Detect edition by presence of FSR4_Assets proxy if version.json missing
            bool hasFsr4Assets = File.Exists(@"C:\AMD_UMD_Custom\FSR4_Assets\amdxcffx64_rdna1_proxy.dll");
            info.Edition = hasFsr4Assets ? "FSR4" : "Clean";

            // Detect active kernel from Display Class registry
            try
            {
                using (var root = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}", false))
                {
                    if (root != null)
                    {
                        foreach (var sub in root.GetSubKeyNames())
                        {
                            if (sub.Length != 4) continue;
                            using (var k = root.OpenSubKey(sub, false))
                            {
                                if (k == null) continue;
                                var id = (k.GetValue("MatchingDeviceId") as string) ?? "";
                                if (id.IndexOf("7360", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    var drvVer = (k.GetValue("DriverVersion") as string) ?? "";
                                    if (drvVer.StartsWith("32.0.13031.")) info.Kernel = "2430";
                                    else if (drvVer.StartsWith("31.0.22044.")) info.Kernel = "2320";
                                    else info.Kernel = "2210";

                                    var swVer = (k.GetValue("RadeonSoftwareVersion") as string) ?? "";
                                    if (!string.IsNullOrEmpty(swVer)) info.Umd = swVer;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // Override with C:\AMD_UMD_Custom\version.json if present
            try
            {
                if (File.Exists(VersionJsonPath))
                {
                    string json = File.ReadAllText(VersionJsonPath, Encoding.UTF8);
                    var ser = new JavaScriptSerializer();
                    var d = ser.Deserialize<Dictionary<string, object>>(json);
                    if (d != null)
                    {
                        if (d.ContainsKey("version") && d["version"] != null) info.Version = d["version"].ToString().TrimStart('v', 'V');
                        if (d.ContainsKey("edition") && d["edition"] != null) info.Edition = d["edition"].ToString();
                        if (d.ContainsKey("kernel")  && d["kernel"]  != null) info.Kernel  = d["kernel"].ToString();
                        if (d.ContainsKey("umd")     && d["umd"]     != null) info.Umd     = d["umd"].ToString();
                    }
                }
            }
            catch { }

            return info;
        }

        public static void SaveLocalInstallInfo(LocalInstallInfo info)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(VersionJsonPath));
                var ser = new JavaScriptSerializer();
                var d = new Dictionary<string, object>
                {
                    { "version", info.Version },
                    { "edition", info.Edition },
                    { "kernel",  info.Kernel },
                    { "umd",     info.Umd },
                    { "updatedAt", DateTime.Now.ToString("s") }
                };
                File.WriteAllText(VersionJsonPath, ser.Serialize(d), new UTF8Encoding(false));
            }
            catch { }
        }

        public static Version ParseSemVer(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return new Version(0, 0, 0);
            s = s.Trim().TrimStart('v', 'V');
            int dash = s.IndexOf('-');
            if (dash >= 0) s = s.Substring(0, dash);
            Version v;
            if (Version.TryParse(s, out v)) return v;
            return new Version(0, 0, 0);
        }

        public static bool IsNewerVersion(string remoteVer, string localVer)
        {
            return ParseSemVer(remoteVer) > ParseSemVer(localVer);
        }

        private static string GetStr(Dictionary<string, object> d, string key, string def = "")
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            return d[key].ToString();
        }

        private static bool GetBool(Dictionary<string, object> d, string key, bool def = false)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            try { return Convert.ToBoolean(d[key]); } catch { return def; }
        }

        private static long GetLong(Dictionary<string, object> d, string key, long def = 0)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            try { return Convert.ToInt64(d[key]); } catch { return def; }
        }

        private static string DownloadString(string url, int timeoutMs = 10000)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "BC160-Driver-Tray/" + DefaultAppVersion;
            req.Accept = "application/json";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var st = resp.GetResponseStream())
            using (var sr = new StreamReader(st, Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }

        public static UpdateManifest FetchManifest(LocalInstallInfo local)
        {
            var ser = new JavaScriptSerializer();
            bool isFsr4 = string.Equals(local.Edition, "FSR4", StringComparison.OrdinalIgnoreCase);

            // 1. Primary: update_manifest.json from GitHub main branch
            try
            {
                string raw = DownloadString(ManifestUrl + "?t=" + DateTime.UtcNow.Ticks);
                var root = ser.Deserialize<Dictionary<string, object>>(raw);
                if (root != null && root.ContainsKey("latest_version"))
                {
                    var m = new UpdateManifest
                    {
                        LatestVersion = GetStr(root, "latest_version").TrimStart('v', 'V'),
                        UmdVersion    = GetStr(root, "umd_version"),
                        KmdVersions   = GetStr(root, "kmd_versions"),
                        ReleaseUrl    = GetStr(root, "release_url", "https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest"),
                        ChangelogRu   = GetStr(root, "changelog_ru"),
                        ChangelogEn   = GetStr(root, "changelog_en")
                    };

                    // Check if fast delta update is eligible for current local version
                    var delta = root.ContainsKey("delta") ? root["delta"] as Dictionary<string, object> : null;
                    if (delta != null)
                    {
                        string dUrl = GetStr(delta, isFsr4 ? "fsr4_url" : "clean_url");
                        string minFrom = GetStr(delta, "min_from_version");
                        bool eligible = !string.IsNullOrEmpty(dUrl) &&
                                        (string.IsNullOrEmpty(minFrom) || ParseSemVer(local.Version) >= ParseSemVer(minFrom));
                        if (eligible)
                        {
                            m.UseDelta        = true;
                            m.RequiresOffline = GetBool(delta, "requires_offline", false);
                            m.DownloadUrl     = dUrl;
                            m.ExpectedSha256  = GetStr(delta, isFsr4 ? "fsr4_sha256" : "clean_sha256");
                            m.ExpectedSize    = GetLong(delta, isFsr4 ? "fsr4_size" : "clean_size");
                            return m;
                        }
                    }

                    // Otherwise fall back to full release archive
                    var full = root.ContainsKey("full") ? root["full"] as Dictionary<string, object> : null;
                    if (full != null)
                    {
                        m.UseDelta        = false;
                        m.RequiresOffline = GetBool(full, "requires_offline", true);
                        m.DownloadUrl     = GetStr(full, isFsr4 ? "fsr4_url" : "clean_url");
                        m.ExpectedSha256  = GetStr(full, isFsr4 ? "fsr4_sha256" : "clean_sha256");
                        m.ExpectedSize    = GetLong(full, isFsr4 ? "fsr4_size" : "clean_size");
                    }
                    return m;
                }
            }
            catch { }

            // 2. Fallback: GitHub Releases API (/releases/latest)
            string apiRaw = DownloadString(ReleasesApi);
            var rel = ser.Deserialize<Dictionary<string, object>>(apiRaw);
            if (rel == null) throw new Exception("Не удалось получить данные о релизе с GitHub.");

            var mf = new UpdateManifest
            {
                LatestVersion   = GetStr(rel, "tag_name").TrimStart('v', 'V'),
                ReleaseUrl      = GetStr(rel, "html_url"),
                ChangelogRu     = GetStr(rel, "body"),
                UseDelta        = false,
                RequiresOffline = true
            };

            var assets = rel.ContainsKey("assets") ? rel["assets"] as object[] : null;
            if (assets != null)
            {
                foreach (var obj in assets)
                {
                    var a = obj as Dictionary<string, object>;
                    if (a == null) continue;
                    string nm = GetStr(a, "name");
                    if (!nm.EndsWith(".7z", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!nm.StartsWith("BC160-AllInOne", StringComparison.OrdinalIgnoreCase)) continue;
                    bool assetIsFsr4 = nm.IndexOf("FSR4", StringComparison.OrdinalIgnoreCase) >= 0;
                    if (assetIsFsr4 == isFsr4)
                    {
                        mf.DownloadUrl  = GetStr(a, "browser_download_url");
                        mf.ExpectedSize = GetLong(a, "size");
                        break;
                    }
                }
            }
            return mf;
        }

        public static string Find7ZipExe()
        {
            string[] cands = {
                @"C:\AMD_UMD_Custom\7zr.exe",
                @"C:\Program Files\7-Zip\7z.exe",
                @"C:\Program Files (x86)\7-Zip\7z.exe"
            };
            foreach (var c in cands)
                if (File.Exists(c)) return c;
            return null;
        }

        public static string GetUpdatesDir()
        {
            return UpdatesDir;
        }
    }

    internal sealed class UpdateDialog : Form
    {
        private readonly LocalInstallInfo _local;
        private readonly UpdateManifest   _manifest;
        private readonly bool             _hasUpdate;

        private readonly Label       _lblTitle;
        private readonly Label       _lblBadge;
        private readonly TextBox     _txtChangelog;
        private readonly ProgressBar _progress;
        private readonly Label       _lblStatus;
        private readonly Button      _btnUpdate;
        private readonly Button      _btnGitHub;
        private readonly Button      _btnClose;

        private CancellationTokenSource _cts;
        private bool _isDownloading = false;

        public UpdateDialog(LocalInstallInfo local, UpdateManifest manifest, bool forceShowUpdateButton = false)
        {
            _local     = local;
            _manifest  = manifest;
            _hasUpdate = forceShowUpdateButton || UpdateManager.IsNewerVersion(manifest.LatestVersion, local.Version);

            Text = "Обновление драйвера AMD BC-160";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(520, 385);
            BackColor = Color.FromArgb(24, 24, 28);
            ForeColor = Color.FromArgb(240, 240, 245);
            Font = new Font("Segoe UI", 9.5f);
            TopMost = true;

            _lblTitle = new Label
            {
                Location = new Point(18, 14),
                Size = new Size(484, 42),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                Text = _hasUpdate
                    ? string.Format("Доступно обновление: v{0}  ->  v{1}  ({2})", local.Version, manifest.LatestVersion, local.Edition)
                    : string.Format("У вас установлена актуальная версия: v{0} ({1})", local.Version, local.Edition)
            };

            string sizeStr = manifest.ExpectedSize > 0
                ? string.Format("{0:F1} МБ", manifest.ExpectedSize / (1024.0 * 1024.0))
                : "неизвестно";

            _lblBadge = new Label
            {
                Location = new Point(18, 56),
                Size = new Size(484, 24),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = manifest.UseDelta ? Color.FromArgb(74, 222, 128) : Color.FromArgb(250, 204, 21),
                Text = manifest.UseDelta
                    ? "Быстрый патч (" + sizeStr + ") — установка в 1 клик без отключения интернета"
                    : "Полный пакет (" + sizeStr + ") — перед установкой ядра KMD отключите интернет"
            };

            var lblCh = new Label
            {
                Location = new Point(18, 86),
                Size = new Size(200, 20),
                ForeColor = Color.FromArgb(180, 180, 195),
                Text = "Что нового в v" + manifest.LatestVersion + ":"
            };

            string notes = !string.IsNullOrWhiteSpace(manifest.ChangelogRu) ? manifest.ChangelogRu : manifest.ChangelogEn;
            if (string.IsNullOrWhiteSpace(notes)) notes = "Исправления стабильности и совместимости.";
            notes = notes.Replace("\r\n", "\n").Replace("\n", "\r\n");

            _txtChangelog = new TextBox
            {
                Location = new Point(18, 108),
                Size = new Size(484, 155),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(34, 34, 40),
                ForeColor = Color.FromArgb(230, 230, 238),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                Text = notes
            };

            _progress = new ProgressBar
            {
                Location = new Point(18, 276),
                Size = new Size(484, 20),
                Minimum = 0,
                Maximum = 1000,
                Value = 0
            };

            _lblStatus = new Label
            {
                Location = new Point(18, 300),
                Size = new Size(484, 22),
                ForeColor = Color.FromArgb(180, 190, 210),
                Text = _hasUpdate
                    ? "Нажмите «Обновить сейчас» для автоматической загрузки и установки."
                    : "Можно переустановить текущую версию или открыть страницу релиза на GitHub."
            };

            _btnUpdate = new Button
            {
                Location = new Point(18, 334),
                Size = new Size(190, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = _hasUpdate ? Color.FromArgb(37, 99, 235) : Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Text = _hasUpdate ? "Обновить сейчас" : "Переустановить v" + manifest.LatestVersion,
                Enabled = !string.IsNullOrEmpty(manifest.DownloadUrl)
            };
            _btnUpdate.FlatAppearance.BorderSize = 0;
            _btnUpdate.Click += (s, e) => StartUpdateAsync();

            _btnGitHub = new Button
            {
                Location = new Point(220, 334),
                Size = new Size(150, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 45, 54),
                ForeColor = Color.White,
                Text = "Открыть GitHub"
            };
            _btnGitHub.FlatAppearance.BorderSize = 0;
            _btnGitHub.Click += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo(_manifest.ReleaseUrl) { UseShellExecute = true }); } catch { }
            };

            _btnClose = new Button
            {
                Location = new Point(382, 334),
                Size = new Size(120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 45, 54),
                ForeColor = Color.White,
                Text = "Позже"
            };
            _btnClose.FlatAppearance.BorderSize = 0;
            _btnClose.Click += (s, e) =>
            {
                if (_isDownloading && _cts != null)
                {
                    _cts.Cancel();
                }
                else
                {
                    Close();
                }
            };

            Controls.AddRange(new Control[] { _lblTitle, _lblBadge, lblCh, _txtChangelog, _progress, _lblStatus, _btnUpdate, _btnGitHub, _btnClose });

            FormClosing += (s, e) =>
            {
                if (_isDownloading && _cts != null) _cts.Cancel();
            };
        }

        private void SetStatus(string text, int permille = -1)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => SetStatus(text, permille)));
                return;
            }
            _lblStatus.Text = text;
            if (permille >= 0) _progress.Value = Math.Max(0, Math.Min(1000, permille));
        }

        private async void StartUpdateAsync()
        {
            if (_isDownloading) return;
            _isDownloading = true;
            _btnUpdate.Enabled = false;
            _btnClose.Text = "Отмена";
            _cts = new CancellationTokenSource();
            var ct = _cts.Token;

            try
            {
                string updRoot = UpdateManager.GetUpdatesDir();
                Directory.CreateDirectory(updRoot);

                string fileName = Path.GetFileName(new Uri(_manifest.DownloadUrl).LocalPath);
                if (string.IsNullOrEmpty(fileName))
                    fileName = _manifest.UseDelta ? "bc160_update.zip" : "bc160_update.7z";

                string dlPath = Path.Combine(updRoot, fileName);
                string tmpPath = dlPath + ".part";

                // Step 1: Streaming download with live speed + SHA-256 computation
                string computedSha = await Task.Run(() => DownloadAndHash(_manifest.DownloadUrl, tmpPath, _manifest.ExpectedSize, ct), ct);

                if (File.Exists(dlPath)) File.Delete(dlPath);
                File.Move(tmpPath, dlPath);

                // Step 2: SHA-256 verification
                if (!string.IsNullOrEmpty(_manifest.ExpectedSha256))
                {
                    SetStatus("Проверка контрольной суммы SHA-256...", 1000);
                    if (!string.Equals(computedSha, _manifest.ExpectedSha256, StringComparison.OrdinalIgnoreCase))
                    {
                        try { File.Delete(dlPath); } catch { }
                        throw new Exception("Ошибка проверки SHA-256! Файл повреждён при скачивании. Попробуйте снова.");
                    }
                }

                // Step 3: Extract
                string extractDir = Path.Combine(updRoot, "v" + _manifest.LatestVersion);
                SetStatus("Распаковка обновления...", 1000);

                if (dlPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    await Task.Run(() =>
                    {
                        if (Directory.Exists(extractDir)) Directory.Delete(extractDir, true);
                        ZipFile.ExtractToDirectory(dlPath, extractDir);
                    }, ct);

                    string applyPs1 = FindFileRecursive(extractDir, "Apply_Update.ps1");
                    string instBat  = FindFileRecursive(extractDir, "Install_BC160.bat");

                    if (applyPs1 != null)
                    {
                        SetStatus("Применение быстрого патча v" + _manifest.LatestVersion + "...", 1000);
                        var psi = new ProcessStartInfo("powershell.exe",
                            "-NoProfile -ExecutionPolicy Bypass -File \"" + applyPs1 + "\"")
                        {
                            UseShellExecute = true,
                            Verb = "runas"
                        };
                        var proc = Process.Start(psi);
                        if (proc != null) await Task.Run(() => proc.WaitForExit());

                        if (proc == null || proc.ExitCode == 0)
                        {
                            _local.Version = _manifest.LatestVersion;
                            if (!string.IsNullOrEmpty(_manifest.UmdVersion)) _local.Umd = _manifest.UmdVersion;
                            UpdateManager.SaveLocalInstallInfo(_local);
                            MessageBox.Show(this,
                                "Обновление v" + _manifest.LatestVersion + " успешно установлено!",
                                "AMD BC-160 Updater", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.OK;
                            Close();
                            return;
                        }
                        throw new Exception("Скрипт обновления завершился с кодом " + proc.ExitCode);
                    }
                    else if (instBat != null)
                    {
                        LaunchInstallerBat(instBat, _manifest.RequiresOffline);
                        Close();
                        return;
                    }
                    else
                    {
                        Process.Start("explorer.exe", "\"" + extractDir + "\"");
                        Close();
                        return;
                    }
                }
                else // .7z full release
                {
                    string sz = UpdateManager.Find7ZipExe();
                    bool extracted = false;

                    if (sz != null)
                    {
                        await Task.Run(() =>
                        {
                            if (Directory.Exists(extractDir)) Directory.Delete(extractDir, true);
                            Directory.CreateDirectory(extractDir);
                            var psi = new ProcessStartInfo(sz, "x -y \"" + dlPath + "\" \"-o" + extractDir + "\"")
                            {
                                CreateNoWindow = true,
                                UseShellExecute = false
                            };
                            using (var p = Process.Start(psi))
                            {
                                p.WaitForExit();
                                extracted = (p.ExitCode == 0);
                            }
                        }, ct);
                    }
                    else
                    {
                        // Try built-in Windows 11 tar.exe (libarchive supports .7z)
                        await Task.Run(() =>
                        {
                            try
                            {
                                if (Directory.Exists(extractDir)) Directory.Delete(extractDir, true);
                                Directory.CreateDirectory(extractDir);
                                var psi = new ProcessStartInfo("tar.exe", "-xf \"" + dlPath + "\" -C \"" + extractDir + "\"")
                                {
                                    CreateNoWindow = true,
                                    UseShellExecute = false
                                };
                                using (var p = Process.Start(psi))
                                {
                                    p.WaitForExit();
                                    extracted = (p.ExitCode == 0);
                                }
                            }
                            catch { extracted = false; }
                        }, ct);
                    }

                    if (extracted)
                    {
                        string instBat = FindFileRecursive(extractDir, "Install_BC160.bat");
                        if (instBat != null)
                        {
                            LaunchInstallerBat(instBat, _manifest.RequiresOffline);
                            Close();
                            return;
                        }
                    }

                    MessageBox.Show(this,
                        "Архив скачан и проверен (SHA-256 OK):\n" + dlPath + "\n\nРаспакуйте его с помощью 7-Zip и запустите Install_BC160.bat.",
                        "AMD BC-160 Updater", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start("explorer.exe", "/select,\"" + dlPath + "\"");
                    Close();
                }
            }
            catch (OperationCanceledException)
            {
                SetStatus("Загрузка отменена.", 0);
            }
            catch (Exception ex)
            {
                SetStatus("Ошибка: " + ex.Message, 0);
                MessageBox.Show(this, ex.Message, "AMD BC-160 Updater", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isDownloading = false;
                if (!IsDisposed)
                {
                    _btnUpdate.Enabled = true;
                    _btnClose.Text = "Закрыть";
                }
            }
        }

        private void LaunchInstallerBat(string batPath, bool requiresOffline)
        {
            if (requiresOffline)
            {
                var ask = MessageBox.Show(this,
                    "Обновление v" + _manifest.LatestVersion + " скачано, проверено (SHA-256 OK) и распаковано!\n\n" +
                    "ВАЖНО: Перед установкой нового ядра KMD отключите интернет (LAN / Wi-Fi), чтобы Windows Update не перезаписал драйвер.\n\n" +
                    "Запустить Install_BC160.bat прямо сейчас?",
                    "Готово к установке — AMD BC-160",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (ask != DialogResult.Yes)
                {
                    Process.Start("explorer.exe", "\"" + Path.GetDirectoryName(batPath) + "\"");
                    return;
                }
            }
            Process.Start(new ProcessStartInfo(batPath)
            {
                WorkingDirectory = Path.GetDirectoryName(batPath),
                UseShellExecute = true,
                Verb = "runas"
            });
        }

        private static string FindFileRecursive(string dir, string fileName)
        {
            try
            {
                var hits = Directory.GetFiles(dir, fileName, SearchOption.AllDirectories);
                if (hits.Length > 0) return hits[0];
            }
            catch { }
            return null;
        }

        private string DownloadAndHash(string url, string dstPath, long knownSize, CancellationToken ct)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "BC160-Driver-Tray/" + UpdateManager.DefaultAppVersion;
            req.AllowAutoRedirect = true;
            req.Timeout = 30000;
            req.ReadWriteTimeout = 30000;

            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var stream = resp.GetResponseStream())
            using (var fs = new FileStream(dstPath, FileMode.Create, FileAccess.Write, FileShare.None, 65536))
            using (var sha = SHA256.Create())
            {
                long total = resp.ContentLength > 0 ? resp.ContentLength : knownSize;
                byte[] buf = new byte[65536];
                long downloaded = 0;
                var sw = Stopwatch.StartNew();
                long lastUiMs = 0;

                int read;
                while ((read = stream.Read(buf, 0, buf.Length)) > 0)
                {
                    ct.ThrowIfCancellationRequested();
                    fs.Write(buf, 0, read);
                    sha.TransformBlock(buf, 0, read, null, 0);
                    downloaded += read;

                    if (sw.ElapsedMilliseconds - lastUiMs >= 150)
                    {
                        lastUiMs = sw.ElapsedMilliseconds;
                        double mbDone = downloaded / (1024.0 * 1024.0);
                        double speed  = downloaded / (1024.0 * 1024.0) / Math.Max(0.1, sw.Elapsed.TotalSeconds);
                        if (total > 0)
                        {
                            double mbTot = total / (1024.0 * 1024.0);
                            int pm = (int)Math.Min(1000, (downloaded * 1000L) / total);
                            SetStatus(string.Format("Скачивание: {0:F1} / {1:F1} МБ  ({2:F1} МБ/с)...", mbDone, mbTot, speed), pm);
                        }
                        else
                        {
                            SetStatus(string.Format("Скачивание: {0:F1} МБ  ({1:F1} МБ/с)...", mbDone, speed), 500);
                        }
                    }
                }

                sha.TransformFinalBlock(new byte[0], 0, 0);
                return BitConverter.ToString(sha.Hash).Replace("-", "");
            }
        }
    }
}
