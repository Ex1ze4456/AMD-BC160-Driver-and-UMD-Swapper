// BC160_FSR4_Tray.exe — Instant System Tray Switcher for AMD BC-160 Dual-WHQL WDDM 3.1 v3.0 + Native FSR 4.1.2 Lite
// Green icon (4L) = Native FSR 4.1.2 INT8 Lite (DP4a — Primary, Singleplayer, No OptiScaler)
// Blue icon  (4F) = Native FSR 4.1.2 INT8 Full (Stock Navi2 model — heavier, Singleplayer)
// Red icon   (AC) = 100% Stock Signed AMD (Anti-Cheat Safe: PUBG / Fortnite / EAC / BattlEye / Vanguard)
// Supports Dual-WHQL WDDM 3.1 kernels: 24.5.1 (amduw23g, primary), 22.10.3 (amdwddmg, AM4 Vega), plus legacy 25.3.1/22.Q2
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
using System.Windows.Forms;
using Microsoft.Win32;

namespace BC160Fsr4Tray
{
    static class Program
    {
        private const string MutexName   = "Global\\BC160_FSR4_Tray_SingleInstance_v2";
        private const string ClassRegSub = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
        private const string UserPrefKey = @"Software\BC160_FSR4_Tray";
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
        private static readonly byte[] PatFfxLiteStock = {
            0x32,0xC9,0x81,0xFA,0x90,0x00,0x00,0x00,0x75,0xE0,0xFF,0xC8,0x83,0xF8,0x7E,0x77,0xD9
        };
        private static readonly byte[] PatFfxLitePatched = {
            0x32,0xC9,0x81,0xFA,0x8F,0x00,0x00,0x00,0x75,0xE0,0xFF,0xC8,0x83,0xF8,0x7E,0x77,0xD9
        };
        private static readonly byte[] PatFfxFullStock = {
            0x81,0x7C,0x24,0x34,0x8F,0x00,0x00,0x00,0x75,0x10,0x8B,0x4C,0x24,0x30,
            0x83,0xC1,0xD8,0x83,0xF9,0x27,0x77,0x04
        };
        private static readonly byte[] PatFfxFullPatched = {
            0x81,0x7C,0x24,0x34,0x8F,0x00,0x00,0x00,0x75,0x10,0x8B,0x4C,0x24,0x30,
            0x83,0xC1,0xD8,0x83,0xF9,0x27,0x90,0x90
        };

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private enum FsrMode { Stock, Lite412, Full412 }

        private static NotifyIcon _tray;
        private static Icon _iconGreen;
        private static Icon _iconBlue;
        private static Icon _iconRed;
        private static ToolStripMenuItem _miStatus;
        private static ToolStripMenuItem _miLite412;
        private static ToolStripMenuItem _miFull412;
        private static ToolStripMenuItem _miStock;
        private static ToolStripMenuItem _miAutostart;

        private static bool IsAdministrator()
        {
            try
            {
                using (var id = WindowsIdentity.GetCurrent())
                    return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }

        [STAThread]
        static void Main()
        {
            if (!IsAdministrator())
            {
                try
                {
                    var psi = new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName)
                    {
                        UseShellExecute = true,
                        Verb = "runas"
                    };
                    Process.Start(psi);
                }
                catch { }
                return;
            }

            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew) return;

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                _iconGreen = CreateStatusIcon(Color.FromArgb(34, 197, 94),  Color.FromArgb(20, 83, 45),   "4L");
                _iconBlue  = CreateStatusIcon(Color.FromArgb(59, 130, 246), Color.FromArgb(30, 58, 138),  "4F");
                _iconRed   = CreateStatusIcon(Color.FromArgb(239, 68, 68),  Color.FromArgb(127, 29, 29),  "AC");

                var menu = new ContextMenuStrip();
                _miStatus = new ToolStripMenuItem("BC-160 FSR 4 Switcher v3.0") { Enabled = false };
                _miStatus.Font = new Font(menu.Font, FontStyle.Bold);

                _miLite412 = new ToolStripMenuItem("FSR 4.1.2 INT8 Lite (Основной — Сингл)", null, (s, e) => SwitchMode(FsrMode.Lite412));
                _miFull412 = new ToolStripMenuItem("FSR 4.1.2 INT8 Full (Тяжёлый Navi2 — Сингл)", null, (s, e) => SwitchMode(FsrMode.Full412));
                _miStock   = new ToolStripMenuItem("Stock Signed AMD (Античиты: PUBG/Fortnite/EAC/BE)", null, (s, e) => SwitchMode(FsrMode.Stock));

                _miAutostart = new ToolStripMenuItem("Автозапуск с Windows (без UAC)", null, (s, e) => ToggleAutostart());
                var miRefresh = new ToolStripMenuItem("Обновить статус", null, (s, e) => RefreshUi());
                var miExit    = new ToolStripMenuItem("Выход", null, (s, e) => ExitApp());

                menu.Items.Add(_miStatus);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(_miLite412);
                menu.Items.Add(_miFull412);
                menu.Items.Add(_miStock);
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
                _tray.MouseDoubleClick += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        var cur = DetectCurrentMode();
                        if (cur == FsrMode.Stock)
                            SwitchMode(LoadLastFsrMode());
                        else
                            SwitchMode(FsrMode.Stock);
                    }
                };

                RefreshUi();
                Application.Run();
            }
        }

        private static FsrMode LoadLastFsrMode()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(UserPrefKey, false))
                {
                    string v = k != null ? (k.GetValue("LastFsrMode") as string) : null;
                    if (string.Equals(v, "Full412", StringComparison.OrdinalIgnoreCase)) return FsrMode.Full412;
                }
            }
            catch { }
            return FsrMode.Lite412;
        }

        private static void SaveLastFsrMode(FsrMode mode)
        {
            if (mode == FsrMode.Stock) return;
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(UserPrefKey))
                {
                    if (k != null) k.SetValue("LastFsrMode", mode == FsrMode.Full412 ? "Full412" : "Lite412", RegistryValueKind.String);
                }
            }
            catch { }
        }

        private static Icon CreateStatusIcon(Color fill, Color border, string label)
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

                using (var font = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var textBrush = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(label, font, textBrush, new RectangleF(1, 2, 30, 29), sf);
                }

                IntPtr hIcon = bmp.GetHicon();
                try { return (Icon)Icon.FromHandle(hIcon).Clone(); }
                finally { DestroyIcon(hIcon); }
            }
        }

        private static string FindBc160KeyName()
        {
            // 1. Accurate hardware lookup via Enum\PCI\VEN_1002&DEV_7360* -> Driver value (works even when bound as RX 5600 XT DEV_731F!)
            try
            {
                using (var pci = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\PCI", false))
                {
                    if (pci != null)
                    {
                        foreach (var devKey in pci.GetSubKeyNames())
                        {
                            if (devKey.IndexOf("VEN_1002", StringComparison.OrdinalIgnoreCase) < 0 ||
                                devKey.IndexOf("DEV_7360", StringComparison.OrdinalIgnoreCase) < 0)
                                continue;
                            using (var dk = pci.OpenSubKey(devKey, false))
                            {
                                if (dk == null) continue;
                                foreach (var inst in dk.GetSubKeyNames())
                                {
                                    using (var ik = dk.OpenSubKey(inst, false))
                                    {
                                        var drv = ik != null ? (ik.GetValue("Driver") as string) : null;
                                        if (!string.IsNullOrEmpty(drv) &&
                                            drv.IndexOf("4d36e968-e325-11ce-bfc1-08002be10318", StringComparison.OrdinalIgnoreCase) >= 0 &&
                                            drv.LastIndexOf('\\') >= 0)
                                        {
                                            string idx = drv.Substring(drv.LastIndexOf('\\') + 1);
                                            if (idx.Length == 4)
                                            {
                                                string candidate = ClassRegSub + "\\" + idx;
                                                using (var chk = Registry.LocalMachine.OpenSubKey(candidate, false))
                                                {
                                                    if (chk != null) return candidate;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // 2. Fallback: scan Display Class keys
            using (var root = Registry.LocalMachine.OpenSubKey(ClassRegSub, false))
            {
                if (root == null) return null;
                string firstAmd = null;
                foreach (var sub in root.GetSubKeyNames())
                {
                    if (sub.Length != 4) continue;
                    using (var k = root.OpenSubKey(sub, false))
                    {
                        if (k == null) continue;
                        var id = (k.GetValue("MatchingDeviceId") as string) ?? "";
                        if (id.IndexOf("ven_1002", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            if (firstAmd == null) firstAmd = ClassRegSub + "\\" + sub;
                            if (id.IndexOf("7360", StringComparison.OrdinalIgnoreCase) >= 0)
                                return ClassRegSub + "\\" + sub;
                        }
                    }
                }
                return firstAmd;
            }
        }

        private static string GetDriverStoreFfxPath(string bcKeyPath)
        {
            string drvVer = "";
            if (!string.IsNullOrEmpty(bcKeyPath))
            {
                try
                {
                    using (var k = Registry.LocalMachine.OpenSubKey(bcKeyPath, false))
                        drvVer = (k != null ? (k.GetValue("DriverVersion") as string) : "") ?? "";
                }
                catch { }
            }

            string[] svcOrder = (drvVer.StartsWith("31.0.24033.", StringComparison.OrdinalIgnoreCase) || drvVer.StartsWith("32.0.13031.", StringComparison.OrdinalIgnoreCase))
                ? new[] { "amduw23g", "amdwddmg" }
                : new[] { "amdwddmg", "amduw23g" };

            foreach (var sn in svcOrder)
            {
                try
                {
                    using (var svc = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\" + sn, false))
                    {
                        var img = svc != null ? svc.GetValue("ImagePath") as string : null;
                        if (!string.IsNullOrEmpty(img))
                        {
                            if (img.StartsWith(@"\SystemRoot\", StringComparison.OrdinalIgnoreCase))
                                img = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), img.Substring(12));
                            var dir = Path.GetDirectoryName(img);
                            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                                return Path.Combine(dir, "amdxcffx64.dll");
                        }
                    }
                }
                catch { }
            }
            return null;
        }

        private static bool CheckBytesAt(string path, int offset, byte[] pat)
        {
            if (!File.Exists(path)) return false;
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    if (fs.Length < offset + pat.Length) return false;
                    byte[] buf = new byte[pat.Length];
                    fs.Seek(offset, SeekOrigin.Begin);
                    if (fs.Read(buf, 0, buf.Length) != buf.Length) return false;
                    for (int i = 0; i < pat.Length; i++)
                        if (buf[i] != pat[i]) return false;
                    return true;
                }
            }
            catch { return false; }
        }

        private static bool IsActiveXcPatched()
        {
            string xc = Path.Combine(UmdDir, "amdxc64.dll");
            if (!File.Exists(xc)) return false;
            if (CheckBytesAt(xc, 0x26B7E2, PatXcPatched)) return true;
            if (CheckBytesAt(xc, 0x26B7E2, PatXcStock)) return false;
            try
            {
                byte[] all = File.ReadAllBytes(xc);
                return FindBytes(all, PatXcPatched) >= 0;
            }
            catch { return false; }
        }

        private static FsrMode DetectCurrentMode()
        {
            if (!IsActiveXcPatched()) return FsrMode.Stock;
            string activeFfx = Path.Combine(UmdDir, "amdxcffx64.dll");
            if (CheckBytesAt(activeFfx, 0x111F14, PatFfxLitePatched)) return FsrMode.Lite412;
            if (CheckBytesAt(activeFfx, 0x112949, PatFfxFullPatched)) return FsrMode.Full412;
            try
            {
                if (File.Exists(activeFfx))
                {
                    byte[] all = File.ReadAllBytes(activeFfx);
                    if (FindBytes(all, PatFfxLitePatched) >= 0) return FsrMode.Lite412;
                    if (FindBytes(all, PatFfxFullPatched) >= 0) return FsrMode.Full412;
                }
            }
            catch { }
            return FsrMode.Lite412;
        }

        private static void RefreshUi()
        {
            var mode = DetectCurrentMode();

            _tray.Icon = mode == FsrMode.Stock ? _iconRed : (mode == FsrMode.Full412 ? _iconBlue : _iconGreen);
            _miLite412.Checked   = (mode == FsrMode.Lite412);
            _miFull412.Checked   = (mode == FsrMode.Full412);
            _miStock.Checked     = (mode == FsrMode.Stock);
            _miAutostart.Checked = IsAutostartEnabled();

            if (mode == FsrMode.Lite412)
            {
                _miStatus.Text = "Статус: FSR 4.1.2 INT8 Lite ВКЛ";
                _tray.Text     = "BC-160: FSR 4.1.2 Lite ВКЛ (Сингл)";
            }
            else if (mode == FsrMode.Full412)
            {
                _miStatus.Text = "Статус: FSR 4.1.2 INT8 Full ВКЛ";
                _tray.Text     = "BC-160: FSR 4.1.2 Full ВКЛ (Сингл)";
            }
            else
            {
                _miStatus.Text = "Статус: Stock AMD (Античиты ОК)";
                _tray.Text     = "BC-160: Stock AMD (Античиты ОК)";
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

        // Safe zero-reboot replace: NEVER mutates src in place (unlinks/renames dst before copying!)
        private static void SafeReplace(string src, string dst)
        {
            string oldBase = dst + ".old_";
            string dir = Path.GetDirectoryName(dst);
            string nm  = Path.GetFileName(dst);
            try
            {
                foreach (var f in Directory.GetFiles(dir, nm + ".old_*"))
                    try { File.Delete(f); } catch { }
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
            File.Copy(src, dst, true);
        }

        private static string FindAsset(string fileName)
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = {
                Path.Combine(AssetsDir, fileName),
                Path.Combine(BackupDir, fileName),
                Path.Combine(UmdDir, fileName),
                Path.Combine(exeDir, fileName),
                Path.Combine(exeDir, @"Data\UMD_26.11.2", fileName)
            };
            foreach (var c in candidates)
                if (File.Exists(c)) return c;
            return null;
        }

        private static void EnsureAssetsReady(out string stockXcAsset, out string fsr4XcAsset, out string stockFfxAsset, out string liteFfxAsset, out string fullFfxAsset)
        {
            Directory.CreateDirectory(AssetsDir);
            stockXcAsset  = Path.Combine(AssetsDir, "amdxc64_stock.dll");
            fsr4XcAsset   = Path.Combine(AssetsDir, "amdxc64_fsr4.dll");
            stockFfxAsset = Path.Combine(AssetsDir, "amdxcffx64_stock.dll");
            liteFfxAsset  = Path.Combine(AssetsDir, "amdxcffx64_lite412.dll");
            fullFfxAsset  = Path.Combine(AssetsDir, "amdxcffx64_full412.dll");

            if (!File.Exists(stockXcAsset))
            {
                string src = FindAsset("amdxc64.dll.orig") ?? Path.Combine(UmdDir, "amdxc64.dll");
                if (File.Exists(src) && CheckBytesAt(src, 0x26B7E2, PatXcStock))
                    File.Copy(src, stockXcAsset, true);
            }
            if (!File.Exists(stockXcAsset))
                throw new Exception("Не найден оригинальный amdxc64_stock.dll. Запустите Install_BC160_WHQL_v3.0.bat [1].");

            if (!File.Exists(fsr4XcAsset))
            {
                byte[] pb = File.ReadAllBytes(stockXcAsset);
                int si = FindBytes(pb, PatXcStock);
                if (si < 0) throw new Exception("Паттерн FsrOverride не найден в amdxc64.dll.");
                pb[si + 6] = 0xEB;
                File.WriteAllBytes(fsr4XcAsset, pb);
            }

            if (!File.Exists(stockFfxAsset))
            {
                string src = FindAsset("amdxcffx64_amd.dll") ?? Path.Combine(UmdDir, "amdxcffx64.dll");
                if (File.Exists(src) && CheckBytesAt(src, 0x111F14, PatFfxLiteStock) && CheckBytesAt(src, 0x112949, PatFfxFullStock))
                    File.Copy(src, stockFfxAsset, true);
            }
            if (!File.Exists(stockFfxAsset))
                throw new Exception("Не найден оригинальный amdxcffx64_stock.dll. Запустите Install_BC160_WHQL_v3.0.bat [1].");

            if (!File.Exists(liteFfxAsset))
            {
                byte[] lb = File.ReadAllBytes(stockFfxAsset);
                int li = FindBytes(lb, PatFfxLiteStock);
                if (li < 0) throw new Exception("Паттерн FSR4Lite_Int8 не найден в amdxcffx64.dll.");
                lb[li + 4] = 0x8F;
                File.WriteAllBytes(liteFfxAsset, lb);
            }

            if (!File.Exists(fullFfxAsset))
            {
                byte[] fb = File.ReadAllBytes(stockFfxAsset);
                int fi = FindBytes(fb, PatFfxFullStock);
                if (fi < 0) throw new Exception("Паттерн FSR4_Int8_Navi2 не найден в amdxcffx64.dll.");
                fb[fi + 20] = 0x90;
                fb[fi + 21] = 0x90;
                File.WriteAllBytes(fullFfxAsset, fb);
            }
        }

        private static void SwitchMode(FsrMode mode)
        {
            try
            {
                string keyPath = FindBc160KeyName();
                if (keyPath == null)
                    throw new Exception("Видеокарта AMD BC-160 (DEV_7360) не найдена в реестре.");

                string activeXc  = Path.Combine(UmdDir, "amdxc64.dll");
                string activeFfx = Path.Combine(UmdDir, "amdxcffx64.dll");
                string dsFfx     = GetDriverStoreFfxPath(keyPath);
                string dsDir     = dsFfx != null ? Path.GetDirectoryName(dsFfx) : null;

                string stockXcAsset, fsr4XcAsset, stockFfxAsset, liteFfxAsset, fullFfxAsset;
                EnsureAssetsReady(out stockXcAsset, out fsr4XcAsset, out stockFfxAsset, out liteFfxAsset, out fullFfxAsset);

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
                        SafeReplace(stockXcAsset, activeXc);
                        SafeReplace(stockFfxAsset, activeFfx);

                        if (dsFfx != null && Directory.Exists(dsDir))
                        {
                            string origDs = Path.Combine(BackupDir, "amdxcffx64.driverstore.orig");
                            GrantAccess(dsDir);
                            if (File.Exists(origDs))
                            {
                                GrantAccess(dsFfx);
                                SafeReplace(origDs, dsFfx);
                            }
                            else if (File.Exists(dsFfx))
                            {
                                // WHQL 22.Q2 & 22.10.3 did not originally have amdxcffx64.dll in DriverStore — remove cleanly!
                                GrantAccess(dsFfx);
                                try { File.Delete(dsFfx); } catch { }
                            }
                        }
                    }
                    else
                    {
                        string chosenFfx = (mode == FsrMode.Full412) ? fullFfxAsset : liteFfxAsset;
                        SafeReplace(chosenFfx, activeFfx);
                        if (dsFfx != null && Directory.Exists(dsDir))
                        {
                            GrantAccess(dsDir);
                            if (File.Exists(dsFfx)) GrantAccess(dsFfx);
                            SafeReplace(chosenFfx, dsFfx);
                        }
                        SafeReplace(fsr4XcAsset, activeXc);

                        using (var umd = k.CreateSubKey("UMD"))
                        {
                            if (umd != null) umd.SetValue("FsrOverride", new byte[] { 0x31, 0x00 }, RegistryValueKind.Binary);
                        }
                        SaveLastFsrMode(mode);
                    }
                }

                RefreshUi();
                string title = mode == FsrMode.Stock ? "Stock Signed AMD (Античиты ОК)" : (mode == FsrMode.Lite412 ? "FSR 4.1.2 INT8 Lite ВКЛ" : "FSR 4.1.2 INT8 Full ВКЛ");
                string msg   = mode == FsrMode.Stock ? "Оригинальная подписанная amdxc64.dll активна. Можно запускать PUBG / Fortnite / EAC / BE." : "Нативный FSR 4.1.2 активен прямо сейчас (без перезагрузки и без OptiScaler).";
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
            _tray.Visible = false;
            _tray.Dispose();
            if (_iconGreen != null) _iconGreen.Dispose();
            if (_iconBlue  != null) _iconBlue.Dispose();
            if (_iconRed   != null) _iconRed.Dispose();
            Application.Exit();
        }
    }
}
