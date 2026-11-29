// BC160_FSR4_Tray.exe — Lightweight System Tray Switcher for AMD BC-160 Native FSR 4
// Green icon = Native FSR 4 ON (Singleplayer, No OptiScaler)
// Red icon   = Stock Signed AMD (Anti-Cheat Safe: PUBG / Fortnite / EAC / BattlEye / Vanguard)
// by @Ex1zeQuat

using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BC160Fsr4Tray
{
    static class Program
    {
        private const string MutexName     = "Global\\BC160_FSR4_Tray_SingleInstance_v1";
        private const string ClassRegSub   = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
        private const string CustomRoot    = @"C:\AMD_UMD_Custom";
        private const string UmdDir        = @"C:\AMD_UMD_Custom\26.11.2";
        private const string AssetsDir     = @"C:\AMD_UMD_Custom\FSR4_Assets";
        private const string BackupDir     = @"C:\AMD_UMD_Custom\Backup_FSR4";
        private const string TaskName      = "BC160_FSR4_Tray";

        private static readonly byte[] PatXcFsr4 = {
            0x8D,0x41,0xDC,0x83,0xF8,0x03,0x76,0x0F,0x83,0xF9,0x29,0x74,0x0A,
            0xC7,0x87,0x54,0x2B,0x00,0x00,0x00,0x00,0x00,0x00
        };
        private static readonly byte[] PatFfx412 = {
            0x81,0x7C,0x24,0x34,0x8F,0x00,0x00,0x00,0x75,0x10,0x8B,0x4C,0x24,0x30,
            0x83,0xC1,0xD8,0x83,0xF9,0x27,0x77,0x04
        };

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private enum FsrMode { Stock, Rdna1, Full412 }

        private static NotifyIcon _tray;
        private static Icon _iconGreen;
        private static Icon _iconRed;
        private static ToolStripMenuItem _miStatus;
        private static ToolStripMenuItem _miRdna1;
        private static ToolStripMenuItem _miFull412;
        private static ToolStripMenuItem _miStock;
        private static ToolStripMenuItem _miAutostart;

        [STAThread]
        static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew) return; // Already running in tray

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                _iconGreen = CreateStatusIcon(Color.FromArgb(34, 197, 94), Color.FromArgb(20, 83, 45), "F4");
                _iconRed   = CreateStatusIcon(Color.FromArgb(239, 68, 68), Color.FromArgb(127, 29, 29), "AC");

                var menu = new ContextMenuStrip();
                _miStatus = new ToolStripMenuItem("BC-160 FSR 4 Switcher") { Enabled = false };
                _miStatus.Font = new Font(menu.Font, FontStyle.Bold);

                _miRdna1   = new ToolStripMenuItem("FSR 4.0.2 RDNA1 (~1.83 ms, Сингл-игры)", null, (s, e) => SwitchMode(FsrMode.Rdna1));
                _miFull412 = new ToolStripMenuItem("FSR 4.1.2 INT8 Full (Сток Navi2)", null, (s, e) => SwitchMode(FsrMode.Full412));
                _miStock   = new ToolStripMenuItem("Stock Signed AMD (Античиты: PUBG/Fortnite/EAC/BE)", null, (s, e) => SwitchMode(FsrMode.Stock));

                _miAutostart = new ToolStripMenuItem("Автозапуск с Windows (без UAC)", null, (s, e) => ToggleAutostart());
                var miRefresh = new ToolStripMenuItem("Обновить статус", null, (s, e) => RefreshUi());
                var miExit    = new ToolStripMenuItem("Выход", null, (s, e) => ExitApp());

                menu.Items.Add(_miStatus);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(_miRdna1);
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
                        SwitchMode(cur == FsrMode.Stock ? FsrMode.Rdna1 : FsrMode.Stock);
                    }
                };

                RefreshUi();
                Application.Run();
            }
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
                try
                {
                    return (Icon)Icon.FromHandle(hIcon).Clone();
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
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
                        {
                            return ClassRegSub + "\\" + sub;
                        }
                    }
                }
            }
            return null;
        }

        private static string GetDriverStoreFfxPath()
        {
            using (var svc = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\amdwddmg", false))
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
            return null;
        }

        private static FsrMode DetectCurrentMode()
        {
            string keyPath = FindBc160KeyName();
            if (keyPath == null) return FsrMode.Stock;
            using (var k = Registry.LocalMachine.OpenSubKey(keyPath, false))
            {
                var umd = k != null ? k.GetValue("UserModeDriverName") as string[] : null;
                if (umd != null && umd.Length >= 4 && umd[3].EndsWith("amdxc64_fsr4.dll", StringComparison.OrdinalIgnoreCase))
                {
                    var dsFfx = GetDriverStoreFfxPath();
                    if (dsFfx != null && File.Exists(dsFfx) && new FileInfo(dsFfx).Length < 500000)
                        return FsrMode.Rdna1;
                    return FsrMode.Full412;
                }
            }
            return FsrMode.Stock;
        }

        private static void RefreshUi()
        {
            var mode = DetectCurrentMode();
            bool isFsrOn = (mode != FsrMode.Stock);

            _tray.Icon = isFsrOn ? _iconGreen : _iconRed;
            _miRdna1.Checked   = (mode == FsrMode.Rdna1);
            _miFull412.Checked = (mode == FsrMode.Full412);
            _miStock.Checked   = (mode == FsrMode.Stock);
            _miAutostart.Checked = IsAutostartEnabled();

            if (mode == FsrMode.Rdna1)
            {
                _miStatus.Text = "Статус: FSR 4.0.2 RDNA1 ВКЛ (~1.83 ms)";
                _tray.Text = "BC-160: FSR 4.0.2 RDNA1 ВКЛ (Сингл)";
            }
            else if (mode == FsrMode.Full412)
            {
                _miStatus.Text = "Статус: FSR 4.1.2 Full ВКЛ";
                _tray.Text = "BC-160: FSR 4.1.2 Full ВКЛ (Сингл)";
            }
            else
            {
                _miStatus.Text = "Статус: Stock AMD (Античиты ОК)";
                _tray.Text = "BC-160: Stock AMD (Античиты ОК)";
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

        private static void SafeCopy(string src, string dst)
        {
            string tmpOld = dst + ".old_tray";
            try { if (File.Exists(tmpOld)) File.Delete(tmpOld); } catch { }
            try
            {
                File.Copy(src, dst, true);
            }
            catch
            {
                if (File.Exists(dst)) File.Move(dst, tmpOld);
                File.Copy(src, dst, true);
            }
        }

        private static string FindAsset(string fileName)
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = {
                Path.Combine(AssetsDir, fileName),
                Path.Combine(UmdDir, fileName),
                Path.Combine(exeDir, fileName),
                Path.Combine(exeDir, @"Data\FSR4_RDNA1", fileName),
                Path.Combine(exeDir, @"Data\UMD_26.11.2", fileName),
                Path.Combine(BackupDir, fileName)
            };
            foreach (var c in candidates)
                if (File.Exists(c)) return c;
            return null;
        }

        private static void SwitchMode(FsrMode mode)
        {
            try
            {
                string keyPath = FindBc160KeyName();
                if (keyPath == null)
                    throw new Exception("Видеокарта AMD BC-160 (DEV_7360) не найдена в реестре.");

                string stockXc = Path.Combine(UmdDir, "amdxc64.dll");
                string fsr4Xc  = Path.Combine(UmdDir, "amdxc64_fsr4.dll");
                string dsFfx   = GetDriverStoreFfxPath();
                string dsDir   = dsFfx != null ? Path.GetDirectoryName(dsFfx) : null;

                if (!File.Exists(stockXc))
                    throw new Exception("Не найден " + stockXc + " — сначала установите драйвер через Install_BC160.bat [1].");

                using (var k = Registry.LocalMachine.OpenSubKey(keyPath, true))
                {
                    var cur = k.GetValue("UserModeDriverName") as string[];
                    if (cur == null || cur.Length < 4)
                        throw new Exception("Ключ UserModeDriverName не готов.");

                    if (mode == FsrMode.Stock)
                    {
                        cur[3] = stockXc;
                        k.SetValue("UserModeDriverName", cur, RegistryValueKind.MultiString);

                        string origDs = Path.Combine(BackupDir, "amdxcffx64.driverstore.orig");
                        if (dsFfx != null && File.Exists(origDs))
                        {
                            GrantAccess(dsDir);
                            GrantAccess(dsFfx);
                            SafeCopy(origDs, dsFfx);
                            try { File.Delete(Path.Combine(dsDir, "amdxcffx64_amd.dll")); } catch { }
                            try { File.Delete(Path.Combine(dsDir, "amd_fidelityfx_upscaler_dx12_rdna1.dll")); } catch { }
                        }
                        string amdFfx = FindAsset("amdxcffx64_amd.dll");
                        if (amdFfx != null) SafeCopy(amdFfx, Path.Combine(UmdDir, "amdxcffx64.dll"));
                    }
                    else
                    {
                        // Ensure side-by-side amdxc64_fsr4.dll exists
                        if (!File.Exists(fsr4Xc))
                        {
                            byte[] b = File.ReadAllBytes(stockXc);
                            int idx = FindBytes(b, PatXcFsr4);
                            if (idx < 0) throw new Exception("Паттерн FsrOverride не найден в amdxc64.dll.");
                            b[idx + 6] = 0xEB;
                            File.WriteAllBytes(fsr4Xc, b);
                        }

                        if (dsFfx == null) throw new Exception("Не найдена папка DriverStore для amdxcffx64.dll.");
                        GrantAccess(dsDir);
                        GrantAccess(dsFfx);

                        if (mode == FsrMode.Rdna1)
                        {
                            string proxy = FindAsset("amdxcffx64_rdna1_proxy.dll");
                            string rdna1 = FindAsset("amd_fidelityfx_upscaler_dx12_rdna1.dll");
                            string amdOrig = FindAsset("amdxcffx64_amd.dll");
                            if (proxy == null || rdna1 == null)
                                throw new Exception("Файлы FSR 4 RDNA1 не найдены в C:\\AMD_UMD_Custom\\FSR4_Assets\\. Запустите Install_BC160.bat [1].");

                            if (amdOrig != null) SafeCopy(amdOrig, Path.Combine(dsDir, "amdxcffx64_amd.dll"));
                            SafeCopy(rdna1, Path.Combine(dsDir, "amd_fidelityfx_upscaler_dx12_rdna1.dll"));
                            SafeCopy(proxy, dsFfx);
                            SafeCopy(proxy, Path.Combine(UmdDir, "amdxcffx64.dll"));
                        }
                        else // Full412
                        {
                            string amdOrig = FindAsset("amdxcffx64_amd.dll");
                            if (amdOrig == null) throw new Exception("Не найден amdxcffx64_amd.dll (2.4.0.4541).");
                            byte[] fb = File.ReadAllBytes(amdOrig);
                            int fi = FindBytes(fb, PatFfx412);
                            if (fi < 0) throw new Exception("Паттерн FSR4_Int8_Navi2 не найден.");
                            fb[fi + 20] = 0x90;
                            fb[fi + 21] = 0x90;
                            string tmp = Path.Combine(BackupDir, "amdxcffx64_412.tmp");
                            Directory.CreateDirectory(BackupDir);
                            File.WriteAllBytes(tmp, fb);
                            SafeCopy(tmp, dsFfx);
                            SafeCopy(tmp, Path.Combine(UmdDir, "amdxcffx64.dll"));
                            try { File.Delete(tmp); } catch { }
                        }

                        cur[3] = fsr4Xc;
                        k.SetValue("UserModeDriverName", cur, RegistryValueKind.MultiString);

                        using (var umd = k.CreateSubKey("UMD"))
                        {
                            if (umd != null) umd.SetValue("FsrOverride", new byte[] { 0x31, 0x00 }, RegistryValueKind.Binary);
                        }
                    }
                }

                RefreshUi();
                string title = mode == FsrMode.Stock ? "Stock Signed AMD (Античиты ОК)" : (mode == FsrMode.Rdna1 ? "FSR 4.0.2 RDNA1 ВКЛ (~1.83 ms)" : "FSR 4.1.2 INT8 Full ВКЛ");
                string msg   = mode == FsrMode.Stock ? "Оригинальные подписанные DLL AMD активны. Можно запускать PUBG / Fortnite / EAC / BE." : "Нативный FSR 4 активен для новых DX12-игр (без OptiScaler).";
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
            if (_iconRed != null) _iconRed.Dispose();
            Application.Exit();
        }
    }
}
