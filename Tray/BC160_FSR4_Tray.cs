// BC160_FSR4_Tray.exe — Lightweight System Tray Switcher for AMD BC-160 Native FSR 4
// Green icon (4.0) = Native FSR 4.0.2 RDNA1 ON (~1.83 ms, Singleplayer, No OptiScaler)
// Blue  icon (4.1) = Native FSR 4.1.2 INT8 Full ON (Singleplayer)
// Red   icon (AC)  = 100% Stock Signed AMD (Anti-Cheat Safe: PUBG / Fortnite / EAC / BattlEye / Vanguard)
// IMPORTANT: Always keeps UserModeDriverName[3] = "C:\AMD_UMD_Custom\26.11.2\amdxc64.dll"
// because games call GetModuleHandleA("amdxc64.dll") and dxgkrnl caches the filename!
// Switching swaps the file in-place via Win32 rename + CreateHardLinkW (instant, zero reboot).
// Remembers last active FSR 4 mode (4.0.2 or 4.1.2) across Stock <-> FSR toggles.
// Supports both KMD 2210 (amdwddmg) and KMD 2320 AM5 (amduw23g).
// by @Ex1zeQuat

using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BC160Fsr4Tray
{
    static class Program
    {
        private const string MutexName   = "Global\\BC160_FSR4_Tray_SingleInstance_v1";
        private const string ClassRegSub = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
        private const string PrefRegSub  = @"Software\BC160_FSR4_Tray";
        private const string CustomRoot  = @"C:\AMD_UMD_Custom";
        private const string UmdDir      = @"C:\AMD_UMD_Custom\26.11.2";
        private const string AssetsDir   = @"C:\AMD_UMD_Custom\FSR4_Assets";
        private const string BackupDir   = @"C:\AMD_UMD_Custom\Backup_FSR4";
        private const string TaskName    = "BC160_FSR4_Tray";

        private static readonly byte[] PatXcStock = {
            0x8D,0x41,0xDC,0x83,0xF8,0x03,0x76,0x0F,0x83,0xF9,0x29,0x74,0x0A,
            0xC7,0x87,0x54,0x2B,0x00,0x00,0x00,0x00,0x00,0x00
        };
        private static readonly byte[] PatXcPatched = {
            0x8D,0x41,0xDC,0x83,0xF8,0x03,0xEB,0x0F,0x83,0xF9,0x29,0x74,0x0A,
            0xC7,0x87,0x54,0x2B,0x00,0x00,0x00,0x00,0x00,0x00
        };
        private static readonly byte[] PatFfx412 = {
            0x81,0x7C,0x24,0x34,0x8F,0x00,0x00,0x00,0x75,0x10,0x8B,0x4C,0x24,0x30,
            0x83,0xC1,0xD8,0x83,0xF9,0x27,0x77,0x04
        };

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateHardLinkW(string lpFileName, string lpExistingFileName, IntPtr lpSecurityAttributes);

        private enum FsrMode { Stock, Rdna1, Full412 }

        private static NotifyIcon _tray;
        private static Icon _iconGreen;
        private static Icon _iconBlue;
        private static Icon _iconRed;
        private static Icon _iconClean;
        private static Icon _iconGreenUpd;
        private static Icon _iconBlueUpd;
        private static Icon _iconRedUpd;
        private static Icon _iconCleanUpd;
        private static ToolStripMenuItem _miStatus;
        private static ToolStripMenuItem _miRdna1;
        private static ToolStripMenuItem _miFull412;
        private static ToolStripMenuItem _miStock;
        private static ToolStripMenuItem _miCheckUpdate;
        private static ToolStripMenuItem _miAutoUpdate;
        private static ToolStripMenuItem _miAutostart;
        private static System.Windows.Forms.Timer _updTimer;
        private static bool _isFsr4Edition = true;
        private static UpdateManifest _pendingUpdate = null;
        private static bool _balloonForUpdate = false;
        private static FsrMode _lastActiveFsrMode = FsrMode.Rdna1;

        [STAThread]
        static void Main(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                if (string.Equals(args[0], "--selftest", StringComparison.OrdinalIgnoreCase))
                {
                    RunSelfTest();
                    return;
                }
                if (string.Equals(args[0], "--check-update", StringComparison.OrdinalIgnoreCase))
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    CheckForUpdatesInteractive(true);
                    return;
                }
            }

            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew) return;

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                var localInfo = UpdateManager.GetLocalInstallInfo();
                _isFsr4Edition = string.Equals(localInfo.Edition, "FSR4", StringComparison.OrdinalIgnoreCase) ||
                                 File.Exists(Path.Combine(AssetsDir, "amdxcffx64_rdna1_proxy.dll"));

                _lastActiveFsrMode = LoadLastFsrMode();
                var initMode = DetectCurrentMode();
                if (initMode != FsrMode.Stock)
                {
                    _lastActiveFsrMode = initMode;
                    SaveLastFsrMode(initMode);
                }

                _iconGreen    = CreateStatusIcon(Color.FromArgb(34, 197, 94),  Color.FromArgb(20, 83, 45),   "4.0", false);
                _iconBlue     = CreateStatusIcon(Color.FromArgb(59, 130, 246), Color.FromArgb(30, 58, 138),  "4.1", false);
                _iconRed      = CreateStatusIcon(Color.FromArgb(239, 68, 68),  Color.FromArgb(127, 29, 29),  "AC",  false);
                _iconClean    = CreateStatusIcon(Color.FromArgb(14, 165, 233), Color.FromArgb(12, 74, 110),  "BC",  false);
                _iconGreenUpd = CreateStatusIcon(Color.FromArgb(34, 197, 94),  Color.FromArgb(20, 83, 45),   "4.0", true);
                _iconBlueUpd  = CreateStatusIcon(Color.FromArgb(59, 130, 246), Color.FromArgb(30, 58, 138),  "4.1", true);
                _iconRedUpd   = CreateStatusIcon(Color.FromArgb(239, 68, 68),  Color.FromArgb(127, 29, 29),  "AC",  true);
                _iconCleanUpd = CreateStatusIcon(Color.FromArgb(14, 165, 233), Color.FromArgb(12, 74, 110),  "BC",  true);

                var menu = new ContextMenuStrip();
                _miStatus = new ToolStripMenuItem("BC-160 Driver Control") { Enabled = false };
                _miStatus.Font = new Font(menu.Font, FontStyle.Bold);

                _miRdna1   = new ToolStripMenuItem("FSR 4.0.2 RDNA1 (~1.83 ms, Сингл-игры)", null, (s, e) => SwitchMode(FsrMode.Rdna1));
                _miFull412 = new ToolStripMenuItem("FSR 4.1.2 INT8 Full (Сток Navi2)", null, (s, e) => SwitchMode(FsrMode.Full412));
                _miStock   = new ToolStripMenuItem("Stock Signed AMD (Античиты: PUBG/Fortnite/EAC/BE)", null, (s, e) => SwitchMode(FsrMode.Stock));

                _miCheckUpdate = new ToolStripMenuItem("Проверить обновления...", null, (s, e) => CheckForUpdatesInteractive(false));
                _miAutoUpdate  = new ToolStripMenuItem("Автопроверка обновлений", null, (s, e) => ToggleAutoUpdate());
                _miAutostart   = new ToolStripMenuItem("Автозапуск с Windows (без UAC)", null, (s, e) => ToggleAutostart());
                var miRefresh  = new ToolStripMenuItem("Обновить статус", null, (s, e) => RefreshUi());
                var miExit     = new ToolStripMenuItem("Выход", null, (s, e) => ExitApp());

                menu.Items.Add(_miStatus);
                if (_isFsr4Edition)
                {
                    menu.Items.Add(new ToolStripSeparator());
                    menu.Items.Add(_miRdna1);
                    menu.Items.Add(_miFull412);
                    menu.Items.Add(_miStock);
                }
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(_miCheckUpdate);
                menu.Items.Add(_miAutoUpdate);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(_miAutostart);
                menu.Items.Add(miRefresh);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(miExit);

                menu.Opening += (s, e) => RefreshUi();

                _tray = new NotifyIcon
                {
                    ContextMenuStrip = menu,
                    Visible = true
                };
                _tray.BalloonTipClicked += (s, e) =>
                {
                    if (_balloonForUpdate && _pendingUpdate != null)
                    {
                        _balloonForUpdate = false;
                        ShowUpdateDialog(_pendingUpdate);
                    }
                };
                _tray.MouseDoubleClick += (s, e) =>
                {
                    if (e.Button != MouseButtons.Left) return;
                    if (!_isFsr4Edition)
                    {
                        CheckForUpdatesInteractive(false);
                        return;
                    }
                    var cur = DetectCurrentMode();
                    if (cur == FsrMode.Stock)
                    {
                        SwitchMode(_lastActiveFsrMode);
                    }
                    else
                    {
                        _lastActiveFsrMode = cur;
                        SaveLastFsrMode(cur);
                        SwitchMode(FsrMode.Stock);
                    }
                };

                // Silent background update checker: 25s after startup, then every 12 hours
                _updTimer = new System.Windows.Forms.Timer { Interval = 25000 };
                _updTimer.Tick += (s, e) =>
                {
                    _updTimer.Interval = 12 * 60 * 60 * 1000;
                    if (UpdateManager.IsAutoCheckEnabled())
                        CheckForUpdatesSilentAsync();
                };
                _updTimer.Start();

                RefreshUi();
                Application.Run();
            }
        }

        private static void RunSelfTest()
        {
            string logPath = Path.Combine(Path.GetTempPath(), "bc160_updater_selftest.txt");
            try
            {
                var local = UpdateManager.GetLocalInstallInfo();
                var m = UpdateManager.FetchManifest(local);
                bool newer = UpdateManager.IsNewerVersion(m.LatestVersion, local.Version);
                string txt = string.Format(
                    "OK\r\nLocalVersion={0}\r\nEdition={1}\r\nKernel={2}\r\nRemoteVersion={3}\r\nIsNewer={4}\r\nUseDelta={5}\r\nDownloadUrl={6}\r\nSha256={7}\r\nSize={8}\r\n",
                    local.Version, local.Edition, local.Kernel, m.LatestVersion, newer, m.UseDelta, m.DownloadUrl, m.ExpectedSha256, m.ExpectedSize);
                File.WriteAllText(logPath, txt, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                File.WriteAllText(logPath, "ERR: " + ex.ToString(), System.Text.Encoding.UTF8);
            }
        }

        private static void ToggleAutoUpdate()
        {
            bool next = !UpdateManager.IsAutoCheckEnabled();
            UpdateManager.SetAutoCheckEnabled(next);
            RefreshUi();
            _tray.ShowBalloonTip(2000,
                next ? "Автопроверка обновлений ВКЛ" : "Автопроверка обновлений ВЫКЛ",
                next ? "Трей будет тихо проверять новые релизы BC-160 на GitHub." : "Обновления можно проверять вручную через меню трея.",
                ToolTipIcon.Info);
        }

        private static async void CheckForUpdatesSilentAsync()
        {
            try
            {
                var local = UpdateManager.GetLocalInstallInfo();
                var manifest = await Task.Run(() => UpdateManager.FetchManifest(local));
                if (manifest != null && UpdateManager.IsNewerVersion(manifest.LatestVersion, local.Version))
                {
                    bool firstNotify = (_pendingUpdate == null || !string.Equals(_pendingUpdate.LatestVersion, manifest.LatestVersion, StringComparison.OrdinalIgnoreCase));
                    _pendingUpdate = manifest;
                    RefreshUi();
                    if (firstNotify && _tray != null)
                    {
                        _balloonForUpdate = true;
                        string kind = manifest.UseDelta ? "Быстрый патч в 1 клик" : "Новый полный релиз";
                        _tray.ShowBalloonTip(6000,
                            "Доступно обновление BC-160 v" + manifest.LatestVersion,
                            kind + ". Нажмите на это уведомление или выберите «Обновить» в трее.",
                            ToolTipIcon.Info);
                    }
                }
            }
            catch { }
        }

        private static async void CheckForUpdatesInteractive(bool standalone)
        {
            try
            {
                var local = UpdateManager.GetLocalInstallInfo();
                if (_miCheckUpdate != null)
                {
                    _miCheckUpdate.Text = "Проверка обновлений...";
                    _miCheckUpdate.Enabled = false;
                }

                UpdateManifest manifest = await Task.Run(() => UpdateManager.FetchManifest(local));
                if (UpdateManager.IsNewerVersion(manifest.LatestVersion, local.Version))
                    _pendingUpdate = manifest;
                else
                    _pendingUpdate = null;

                if (!standalone) RefreshUi();
                ShowUpdateDialog(manifest);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось проверить обновления на GitHub:\n" + ex.Message,
                    "AMD BC-160 Updater", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!standalone && _miCheckUpdate != null)
                {
                    _miCheckUpdate.Enabled = true;
                    RefreshUi();
                }
            }
        }

        private static void ShowUpdateDialog(UpdateManifest manifest)
        {
            var local = UpdateManager.GetLocalInstallInfo();
            using (var dlg = new UpdateDialog(local, manifest))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _pendingUpdate = null;
                    if (_tray != null) RefreshUi();
                }
            }
        }

        private static bool IsElevated()
        {
            try
            {
                using (var id = WindowsIdentity.GetCurrent())
                {
                    var p = new WindowsPrincipal(id);
                    return p.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch { return false; }
        }

        private static FsrMode LoadLastFsrMode()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(PrefRegSub, false))
                {
                    var val = k != null ? k.GetValue("LastFsrMode") as string : null;
                    if (string.Equals(val, "Full412", StringComparison.OrdinalIgnoreCase))
                        return FsrMode.Full412;
                }
            }
            catch { }
            return FsrMode.Rdna1;
        }

        private static void SaveLastFsrMode(FsrMode mode)
        {
            if (mode == FsrMode.Stock) return;
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(PrefRegSub))
                {
                    if (k != null) k.SetValue("LastFsrMode", mode == FsrMode.Full412 ? "Full412" : "Rdna1", RegistryValueKind.String);
                }
            }
            catch { }
        }

        private static Icon CreateStatusIcon(Color fill, Color border, string label, bool updateBadge)
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                using (var br = new SolidBrush(fill))
                using (var pen = new Pen(border, 2.2f))
                {
                    g.FillEllipse(br, 2, 2, 27, 27);
                    g.DrawEllipse(pen, 2, 2, 27, 27);
                }

                float fontSize = label.Length >= 3 ? 9.5f : 10.5f;
                using (var font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var textBrush = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(label, font, textBrush, new RectangleF(0.5f, 2, 31, 29), sf);
                }

                if (updateBadge)
                {
                    using (var badgeBr = new SolidBrush(Color.FromArgb(250, 204, 21)))
                    using (var badgePen = new Pen(Color.FromArgb(24, 24, 28), 1.8f))
                    {
                        g.FillEllipse(badgeBr, 20, 1, 11, 11);
                        g.DrawEllipse(badgePen, 20, 1, 11, 11);
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try { return (Icon)Icon.FromHandle(hIcon).Clone(); }
                finally { DestroyIcon(hIcon); }
            }
        }

        private static string FindBc160KeyName()
        {
            using (var root = Registry.LocalMachine.OpenSubKey(ClassRegSub, false))
            {
                if (root == null) return null;
                foreach (var sub in root.GetSubKeyNames())
                {
                    if (sub.Length != 4) continue;
                    using (var k = root.OpenSubKey(sub, false))
                    {
                        if (k == null) continue;
                        var id = (k.GetValue("MatchingDeviceId") as string) ?? "";
                        if (id.IndexOf("ven_1002", StringComparison.OrdinalIgnoreCase) >= 0 &&
                            id.IndexOf("7360", StringComparison.OrdinalIgnoreCase) >= 0)
                            return ClassRegSub + "\\" + sub;
                    }
                }
            }
            return null;
        }

        private static string GetServiceDriverDir(string svcName)
        {
            using (var svc = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\" + svcName, false))
            {
                var img = svc != null ? svc.GetValue("ImagePath") as string : null;
                if (!string.IsNullOrEmpty(img))
                {
                    if (img.StartsWith(@"\SystemRoot\", StringComparison.OrdinalIgnoreCase))
                        img = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), img.Substring(12));
                    var dir = Path.GetDirectoryName(img);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        return dir;
                }
            }
            return null;
        }

        private static string GetDriverStoreFfxPath()
        {
            // Check active BC-160 driver version first to pick amduw23g (KMD 2320) vs amdwddmg (KMD 2210)
            bool prefer23 = false;
            try
            {
                string keyPath = FindBc160KeyName();
                if (keyPath != null)
                {
                    using (var k = Registry.LocalMachine.OpenSubKey(keyPath, false))
                    {
                        string ver = k != null ? (k.GetValue("DriverVersion") as string) ?? "" : "";
                        if (ver.StartsWith("32.0.13031.", StringComparison.OrdinalIgnoreCase) ||
                            ver.StartsWith("31.0.22044.", StringComparison.OrdinalIgnoreCase))
                            prefer23 = true;
                    }
                }
            }
            catch { }

            string[] order = prefer23
                ? new[] { "amduw23g", "amdwddmg", "amdkmdag" }
                : new[] { "amdwddmg", "amduw23g", "amdkmdag" };

            foreach (var svcName in order)
            {
                string dir = GetServiceDriverDir(svcName);
                if (!string.IsNullOrEmpty(dir))
                {
                    string ffx = Path.Combine(dir, "amdxcffx64.dll");
                    if (File.Exists(ffx)) return ffx;
                }
            }
            foreach (var svcName in order)
            {
                string dir = GetServiceDriverDir(svcName);
                if (!string.IsNullOrEmpty(dir))
                    return Path.Combine(dir, "amdxcffx64.dll");
            }
            return null;
        }

        private static bool IsFileXcPatched(string xcPath)
        {
            if (string.IsNullOrEmpty(xcPath) || !File.Exists(xcPath)) return false;
            try
            {
                using (var fs = new FileStream(xcPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    if (fs.Length > 0x26B800)
                    {
                        byte[] buf = new byte[PatXcPatched.Length];
                        fs.Seek(0x26B7E2, SeekOrigin.Begin);
                        if (fs.Read(buf, 0, buf.Length) == buf.Length)
                        {
                            bool isPat = true, isStk = true;
                            for (int i = 0; i < buf.Length; i++)
                            {
                                if (buf[i] != PatXcPatched[i]) isPat = false;
                                if (buf[i] != PatXcStock[i]) isStk = false;
                            }
                            if (isPat) return true;
                            if (isStk) return false;
                        }
                    }
                }
                byte[] all = File.ReadAllBytes(xcPath);
                return FindBytes(all, PatXcPatched) >= 0;
            }
            catch { return false; }
        }

        private static bool IsActiveXcPatched()
        {
            return IsFileXcPatched(Path.Combine(UmdDir, "amdxc64.dll"));
        }

        private static FsrMode DetectCurrentMode()
        {
            if (!IsActiveXcPatched()) return FsrMode.Stock;
            // Check both DriverStore amdxcffx64.dll and UmdDir amdxcffx64.dll
            var dsFfx = GetDriverStoreFfxPath();
            if (dsFfx != null && File.Exists(dsFfx))
            {
                long len = new FileInfo(dsFfx).Length;
                return len < 500000 ? FsrMode.Rdna1 : FsrMode.Full412;
            }
            string umdFfx = Path.Combine(UmdDir, "amdxcffx64.dll");
            if (File.Exists(umdFfx))
            {
                long len = new FileInfo(umdFfx).Length;
                return len < 500000 ? FsrMode.Rdna1 : FsrMode.Full412;
            }
            return FsrMode.Rdna1;
        }

        private static void RefreshUi()
        {
            bool hasUpd = (_pendingUpdate != null);
            var local = UpdateManager.GetLocalInstallInfo();

            if (_miAutoUpdate != null) _miAutoUpdate.Checked = UpdateManager.IsAutoCheckEnabled();
            if (_miAutostart  != null) _miAutostart.Checked  = IsAutostartEnabled();
            if (_miCheckUpdate != null)
            {
                if (hasUpd)
                {
                    _miCheckUpdate.Text = "Доступно обновление v" + _pendingUpdate.LatestVersion + "!";
                    _miCheckUpdate.Font = new Font(_miCheckUpdate.Font, FontStyle.Bold);
                    _miCheckUpdate.ForeColor = Color.FromArgb(22, 163, 74);
                }
                else
                {
                    _miCheckUpdate.Text = "Проверить обновления (v" + local.Version + ")...";
                    _miCheckUpdate.Font = new Font(_miCheckUpdate.Font, FontStyle.Regular);
                    _miCheckUpdate.ForeColor = SystemColors.ControlText;
                }
            }

            if (!_isFsr4Edition)
            {
                _tray.Icon = hasUpd ? _iconCleanUpd : _iconClean;
                _miStatus.Text = "BC-160 v" + local.Version + " (Clean / Античиты ОК)";
                _tray.Text = hasUpd
                    ? "BC-160: Доступно обновление v" + _pendingUpdate.LatestVersion + "!"
                    : "BC-160 v" + local.Version + " (Stock AMD)";
                return;
            }

            var mode = DetectCurrentMode();
            if (mode != FsrMode.Stock)
            {
                _lastActiveFsrMode = mode;
                SaveLastFsrMode(mode);
            }

            _tray.Icon = mode == FsrMode.Rdna1
                ? (hasUpd ? _iconGreenUpd : _iconGreen)
                : (mode == FsrMode.Full412
                    ? (hasUpd ? _iconBlueUpd : _iconBlue)
                    : (hasUpd ? _iconRedUpd : _iconRed));

            _miRdna1.Checked   = (mode == FsrMode.Rdna1);
            _miFull412.Checked = (mode == FsrMode.Full412);
            _miStock.Checked   = (mode == FsrMode.Stock);

            string updSuffix = hasUpd ? " [v" + _pendingUpdate.LatestVersion + "!]" : "";
            if (mode == FsrMode.Rdna1)
            {
                _miStatus.Text = "v" + local.Version + " | FSR 4.0.2 RDNA1 ВКЛ (~1.83 ms)";
                _tray.Text     = "BC-160: FSR 4.0.2 ВКЛ" + updSuffix;
            }
            else if (mode == FsrMode.Full412)
            {
                _miStatus.Text = "v" + local.Version + " | FSR 4.1.2 INT8 Full ВКЛ";
                _tray.Text     = "BC-160: FSR 4.1.2 ВКЛ" + updSuffix;
            }
            else
            {
                string nextLbl = _lastActiveFsrMode == FsrMode.Full412 ? "4.1.2" : "4.0.2";
                _miStatus.Text = "v" + local.Version + " | Stock AMD (Античиты ОК)";
                _tray.Text     = "BC-160: Stock (2x -> " + nextLbl + ")" + updSuffix;
            }
        }

        private static int FindBytes(byte[] hay, byte[] ndl)
        {
            for (int i = 0; i <= hay.Length - ndl.Length; i++)
            {
                if (hay[i] != ndl[0]) continue;
                bool ok = true;
                for (int j = 1; j < ndl.Length; j++)
                    if (hay[i + j] != ndl[j]) { ok = false; break; }
                if (ok) return i;
            }
            return -1;
        }

        private static void RunHidden(string exe, string args)
        {
            var psi = new ProcessStartInfo(exe, args)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            using (var p = Process.Start(psi))
            {
                if (p != null) p.WaitForExit(10000);
            }
        }

        private static void GrantAccess(string path)
        {
            if (string.IsNullOrEmpty(path) || (!File.Exists(path) && !Directory.Exists(path))) return;
            RunHidden("takeown.exe", "/f \"" + path + "\" /a");
            RunHidden("icacls.exe", "\"" + path + "\" /grant *S-1-5-32-544:F");
        }

        // Instant zero-reboot file swap even if Chrome/Discord holds an open handle to dst!
        private static void InstantReplace(string src, string dst)
        {
            string oldBase = dst + ".old_";
            string dir = Path.GetDirectoryName(dst);
            string nm  = Path.GetFileName(dst);
            try
            {
                foreach (var f in Directory.GetFiles(dir, nm + ".old_*"))
                {
                    try { File.Delete(f); } catch { }
                }
            }
            catch { }

            if (File.Exists(dst))
            {
                try { File.Delete(dst); }
                catch
                {
                    string moved = oldBase + Environment.TickCount;
                    File.Move(dst, moved);
                }
            }
            if (!CreateHardLinkW(dst, src, IntPtr.Zero))
            {
                File.Copy(src, dst, true);
            }
        }

        private static string FindAsset(string fileName)
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = {
                Path.Combine(AssetsDir, fileName),
                Path.Combine(BackupDir, fileName),
                Path.Combine(UmdDir, fileName),
                Path.Combine(exeDir, fileName),
                Path.Combine(exeDir, @"Data\FSR4_RDNA1", fileName),
                Path.Combine(exeDir, @"Data\UMD_26.11.2", fileName)
            };
            foreach (var c in candidates)
                if (File.Exists(c)) return c;
            return null;
        }

        private static string FindStockAmdFfx()
        {
            string c1 = FindAsset("amdxcffx64_amd.dll");
            if (c1 != null && new FileInfo(c1).Length > 50000000) return c1;
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] extra = {
                Path.Combine(exeDir, @"Data\UMD_26.11.2\amdxcffx64.dll"),
                Path.Combine(UmdDir, "amdxcffx64_amd.dll"),
                Path.Combine(UmdDir, "amdxcffx64.dll")
            };
            foreach (var c in extra)
                if (File.Exists(c) && new FileInfo(c).Length > 50000000) return c;
            return null;
        }

        private static void SafeWriteNewFile(string path, byte[] data)
        {
            if (File.Exists(path))
            {
                try { File.Delete(path); }
                catch
                {
                    string moved = path + ".old_" + Environment.TickCount;
                    File.Move(path, moved);
                }
            }
            File.WriteAllBytes(path, data);
        }

        private static void EnsureXcPairReady(out string stockXcAsset, out string fsr4XcAsset)
        {
            Directory.CreateDirectory(AssetsDir);
            stockXcAsset = Path.Combine(AssetsDir, "amdxc64_stock.dll");
            fsr4XcAsset  = Path.Combine(AssetsDir, "amdxc64_fsr4.dll");

            // Auto-heal stockXcAsset if missing OR previously corrupted to 0xEB via NTFS hardlink overwrite
            if (!File.Exists(stockXcAsset) || IsFileXcPatched(stockXcAsset))
            {
                string srcStock = File.Exists(stockXcAsset) ? stockXcAsset : (FindAsset("amdxc64.dll.orig") ?? Path.Combine(UmdDir, "amdxc64.dll"));
                if (File.Exists(srcStock))
                {
                    byte[] sb = File.ReadAllBytes(srcStock);
                    int pi = FindBytes(sb, PatXcPatched);
                    if (pi >= 0) sb[pi + 6] = 0x76;
                    SafeWriteNewFile(stockXcAsset, sb);
                }
            }
            if (!File.Exists(stockXcAsset) || IsFileXcPatched(stockXcAsset))
                throw new Exception("Не найден чистый amdxc64_stock.dll. Запустите Install_BC160.bat [1].");

            // Auto-heal fsr4XcAsset if missing OR not patched to 0xEB
            if (!File.Exists(fsr4XcAsset) || !IsFileXcPatched(fsr4XcAsset))
            {
                byte[] pb = File.ReadAllBytes(stockXcAsset);
                int si = FindBytes(pb, PatXcStock);
                if (si < 0) throw new Exception("Паттерн FsrOverride не найден в amdxc64.dll.");
                pb[si + 6] = 0xEB;
                SafeWriteNewFile(fsr4XcAsset, pb);
            }
        }

        private static void SwitchMode(FsrMode mode)
        {
            try
            {
                if (!IsElevated())
                {
                    var ask = MessageBox.Show(
                        "Переключатель запущен без прав администратора — перезапустить с правами администратора (UAC)?",
                        "BC-160 FSR 4 Switcher", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (ask == DialogResult.Yes)
                    {
                        string curExe = Process.GetCurrentProcess().MainModule.FileName;
                        Process.Start(new ProcessStartInfo(curExe) { UseShellExecute = true, Verb = "runas" });
                        ExitApp();
                    }
                    return;
                }

                string keyPath = FindBc160KeyName();
                if (keyPath == null)
                    throw new Exception("Видеокарта AMD BC-160 (DEV_7360) не найдена в реестре.");

                string activeXc = Path.Combine(UmdDir, "amdxc64.dll");
                string dsFfx    = GetDriverStoreFfxPath();
                string dsDir    = dsFfx != null ? Path.GetDirectoryName(dsFfx) : null;

                string stockXcAsset, fsr4XcAsset;
                EnsureXcPairReady(out stockXcAsset, out fsr4XcAsset);

                using (var k = Registry.LocalMachine.OpenSubKey(keyPath, true))
                {
                    var cur = k.GetValue("UserModeDriverName") as string[];
                    if (cur != null && cur.Length >= 4 && !string.Equals(cur[3], activeXc, StringComparison.OrdinalIgnoreCase))
                    {
                        cur[3] = activeXc;
                        k.SetValue("UserModeDriverName", cur, RegistryValueKind.MultiString);
                    }

                    if (mode == FsrMode.Stock)
                    {
                        InstantReplace(stockXcAsset, activeXc);

                        string origDs = Path.Combine(BackupDir, "amdxcffx64.driverstore.orig");
                        if (dsFfx != null && File.Exists(origDs))
                        {
                            GrantAccess(dsDir);
                            GrantAccess(dsFfx);
                            InstantReplace(origDs, dsFfx);
                            try { File.Delete(Path.Combine(dsDir, "amdxcffx64_amd.dll")); } catch { }
                            try { File.Delete(Path.Combine(dsDir, "amd_fidelityfx_upscaler_dx12_rdna1.dll")); } catch { }
                        }
                        string amdFfx = FindStockAmdFfx();
                        if (amdFfx != null) InstantReplace(amdFfx, Path.Combine(UmdDir, "amdxcffx64.dll"));
                    }
                    else
                    {
                        if (dsFfx == null) throw new Exception("Не найдена папка DriverStore для amdxcffx64.dll.");
                        GrantAccess(dsDir);
                        GrantAccess(dsFfx);

                        if (mode == FsrMode.Rdna1)
                        {
                            string proxy   = FindAsset("amdxcffx64_rdna1_proxy.dll");
                            string rdna1   = FindAsset("amd_fidelityfx_upscaler_dx12_rdna1.dll");
                            string amdOrig = FindStockAmdFfx();
                            if (proxy == null || rdna1 == null)
                                throw new Exception("Файлы FSR 4 RDNA1 не найдены в C:\\AMD_UMD_Custom\\FSR4_Assets\\. Запустите Install_BC160.bat [1].");

                            if (amdOrig != null) InstantReplace(amdOrig, Path.Combine(dsDir, "amdxcffx64_amd.dll"));
                            InstantReplace(rdna1, Path.Combine(dsDir, "amd_fidelityfx_upscaler_dx12_rdna1.dll"));
                            InstantReplace(proxy, dsFfx);
                            InstantReplace(proxy, Path.Combine(UmdDir, "amdxcffx64.dll"));
                        }
                        else // Full412
                        {
                            string ffx412Asset = Path.Combine(AssetsDir, "amdxcffx64_full412.dll");
                            if (!File.Exists(ffx412Asset) || new FileInfo(ffx412Asset).Length < 50000000)
                            {
                                string amdOrig = FindStockAmdFfx();
                                if (amdOrig == null) throw new Exception("Не найден amdxcffx64_amd.dll (85 МБ, 26.11.2). Запустите Install_BC160.bat [1].");
                                byte[] fb = File.ReadAllBytes(amdOrig);
                                int fi = FindBytes(fb, PatFfx412);
                                if (fi < 0) throw new Exception("Паттерн FSR4_Int8_Navi2 не найден в amdxcffx64_amd.dll.");
                                fb[fi + 20] = 0x90;
                                fb[fi + 21] = 0x90;
                                File.WriteAllBytes(ffx412Asset, fb);
                            }
                            InstantReplace(ffx412Asset, dsFfx);
                            InstantReplace(ffx412Asset, Path.Combine(UmdDir, "amdxcffx64.dll"));
                        }

                        InstantReplace(fsr4XcAsset, activeXc);

                        using (var umd = k.CreateSubKey("UMD"))
                        {
                            if (umd != null) umd.SetValue("FsrOverride", new byte[] { 0x31, 0x00 }, RegistryValueKind.Binary);
                        }

                        _lastActiveFsrMode = mode;
                        SaveLastFsrMode(mode);
                    }
                }

                var actual = DetectCurrentMode();
                RefreshUi();
                if (actual != mode)
                {
                    MessageBox.Show(
                        "Не удалось подтвердить переключение режима (ожидалось: " + mode + ", фактически: " + actual + "). Проверьте права администратора и антивирус.",
                        "BC-160 FSR 4 Switcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string title = mode == FsrMode.Stock ? "Stock Signed AMD (Античиты ОК)" : (mode == FsrMode.Rdna1 ? "FSR 4.0.2 RDNA1 ВКЛ (~1.83 ms)" : "FSR 4.1.2 INT8 Full ВКЛ");
                string msg   = mode == FsrMode.Stock ? "Оригинальная подписанная amdxc64.dll активна. Можно запускать PUBG / Fortnite / EAC / BE." : "Нативный FSR 4 активен прямо сейчас (без перезагрузки и без OptiScaler).";
                _tray.ShowBalloonTip(2500, title, msg, ToolTipIcon.Info);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BC-160 FSR 4 Switcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool IsAutostartEnabled()
        {
            var psi = new ProcessStartInfo("schtasks.exe", "/query /tn \"" + TaskName + "\"")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            try
            {
                using (var p = Process.Start(psi))
                {
                    p.WaitForExit(4000);
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }

        private static void ToggleAutostart()
        {
            if (IsAutostartEnabled())
            {
                RunHidden("schtasks.exe", "/delete /tn \"" + TaskName + "\" /f");
                _tray.ShowBalloonTip(2000, "Автозапуск отключён", "BC-160 FSR 4 Switcher больше не запускается автоматически.", ToolTipIcon.Info);
            }
            else
            {
                string targetExe = Path.Combine(CustomRoot, "BC160_FSR4_Tray.exe");
                string curExe = Process.GetCurrentProcess().MainModule.FileName;
                if (!string.Equals(curExe, targetExe, StringComparison.OrdinalIgnoreCase))
                {
                    Directory.CreateDirectory(CustomRoot);
                    try { File.Copy(curExe, targetExe, true); } catch { targetExe = curExe; }
                }
                RunHidden("schtasks.exe", "/create /tn \"" + TaskName + "\" /tr \"\\\"" + targetExe + "\\\"\" /sc onlogon /rl highest /f");
                _tray.ShowBalloonTip(2000, "Автозапуск включён", "Иконка будет запускаться в трее при входе в Windows без UAC.", ToolTipIcon.Info);
            }
            RefreshUi();
        }

        private static void ExitApp()
        {
            if (_updTimer != null) { _updTimer.Stop(); _updTimer.Dispose(); }
            _tray.Visible = false;
            _tray.Dispose();
            if (_iconGreen    != null) _iconGreen.Dispose();
            if (_iconBlue     != null) _iconBlue.Dispose();
            if (_iconRed      != null) _iconRed.Dispose();
            if (_iconClean    != null) _iconClean.Dispose();
            if (_iconGreenUpd != null) _iconGreenUpd.Dispose();
            if (_iconBlueUpd  != null) _iconBlueUpd.Dispose();
            if (_iconRedUpd   != null) _iconRedUpd.Dispose();
            if (_iconCleanUpd != null) _iconCleanUpd.Dispose();
            Application.Exit();
        }
    }
}
