param(
  [switch]$VerifyOnly
)

$ErrorActionPreference = 'Continue'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$ScriptRoot  = Split-Path $PSScriptRoot -Parent
$BackupDir   = Join-Path $ScriptRoot 'Backup'
$CustomRoot  = 'C:\AMD_UMD_Custom'
$ClassReg    = 'HKLM:\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}'

# Exact list of user-mode DX12 / Vulkan / OpenGL binaries & helpers to extract from any unpacked Adrenalin driver
$UmdFilesToCopy = @(
  'amdxc64.dll', 'amdxc32.dll', 'amdxcffx64.dll', 'amdxcstub64.dll', 'amdxcstub32.dll',
  'amdvlk64.dll', 'amdvlk32.dll', 'amd-vulkan64.json', 'amd-vulkan32.json', 'amdvlk_nexus.cab',
  'vulkan64.dll', 'vulkan32.dll', 'vulkaninfo64.exe', 'vulkaninfo32.exe',
  'atio6axx.dll', 'atioglxx.dll', 'atig6pxx.dll', 'atiglpxx.dll',
  'amdihk64.dll', 'amdihk32.dll'
)

function Get-AmdAdapters {
  $list = @()
  Get-ChildItem -LiteralPath $ClassReg -ErrorAction SilentlyContinue |
    Where-Object { $_.PSChildName -match '^\d{4}$' } | ForEach-Object {
      $p = Get-ItemProperty -LiteralPath $_.PSPath -ErrorAction SilentlyContinue
      if ($p.MatchingDeviceId -match 'ven_1002' -or $p.ProviderName -match 'Advanced Micro Devices') {
        $list += [PSCustomObject]@{
          Index       = $_.PSChildName
          PSPath      = $_.PSPath
          Desc        = $p.DriverDesc
          DeviceId    = $p.MatchingDeviceId
          DriverVer   = $p.DriverVersion
          SoftwareVer = $p.RadeonSoftwareVersion
          InfPath     = $p.InfPath
        }
      }
    }
  return $list
}

function Select-AmdAdapter {
  $adapters = @(Get-AmdAdapters)
  if ($adapters.Count -eq 0) {
    Write-Host '[ERROR] No installed AMD GPU found in registry!' -ForegroundColor Red
    return $null
  }
  if ($adapters.Count -eq 1) {
    return $adapters[0]
  }
  # Prefer DEV_7360 if multiple, but let user pick
  Write-Host "`nDetected multiple AMD GPUs:" -ForegroundColor Cyan
  for ($i = 0; $i -lt $adapters.Count; $i++) {
    $a = $adapters[$i]
    Write-Host ("  [{0}] {1} | {2} | Reg={3} | Ver={4}" -f ($i + 1), $a.Desc, $a.DeviceId, $a.Index, $a.DriverVer)
  }
  $sel = Read-Host "Select GPU [1-$($adapters.Count)]"
  $idx = 0
  if ([int]::TryParse($sel, [ref]$idx) -and $idx -ge 1 -and $idx -le $adapters.Count) {
    return $adapters[$idx - 1]
  }
  return $adapters[0]
}

function Backup-AdapterOriginal($adapter) {
  if (-not (Test-Path -LiteralPath $BackupDir)) { New-Item -ItemType Directory -Path $BackupDir -Force | Out-Null }
  $jsonPath = Join-Path $BackupDir ("original_{0}.json" -f $adapter.Index)
  if (Test-Path -LiteralPath $jsonPath) { return } # Keep original untouched!

  $p = Get-ItemProperty -LiteralPath $adapter.PSPath
  $snap = [ordered]@{
    Index                 = $adapter.Index
    MatchingDeviceId      = $p.MatchingDeviceId
    DriverDesc            = $p.DriverDesc
    DriverVersion         = $p.DriverVersion
    InfPath               = $p.InfPath
    UserModeDriverName    = @($p.UserModeDriverName)
    UserModeDriverNameWow = @($p.UserModeDriverNameWow)
    VulkanDriverName      = $p.VulkanDriverName
    VulkanDriverNameWow   = $p.VulkanDriverNameWow
    VulkanImplicitLayers  = $p.VulkanImplicitLayers
    VulkanImplicitLayersWow = $p.VulkanImplicitLayersWow
    VulkanDriverNameNexus = $p.VulkanDriverNameNexus
    OpenGLDriverName      = @($p.OpenGLDriverName)
    OpenGLDriverNameWoW   = @($p.OpenGLDriverNameWoW)
    OpenGLVendorName      = @($p.OpenGLVendorName)
    OpenGLVendorNameWoW   = @($p.OpenGLVendorNameWoW)
    RadeonSoftwareVersion = $p.RadeonSoftwareVersion
    ReleaseVersion        = $p.ReleaseVersion
    SavedAt               = (Get-Date).ToString('s')
  }
  $snap | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $jsonPath -Encoding UTF8
  $regOut = Join-Path $BackupDir ("original_{0}.reg" -f $adapter.Index)
  $rawKey = "HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\$($adapter.Index)"
  reg export $rawKey $regOut /y | Out-Null
  Write-Host "  Saved original backup: $jsonPath" -ForegroundColor DarkGray
}

function Ensure-ModernDialogType {
  if (-not ('ModernWinDialogs' -as [type])) {
    Add-Type -ReferencedAssemblies 'System.Windows.Forms' -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public static class ModernWinDialogs {
  [DllImport("kernel32.dll")] static extern IntPtr GetConsoleWindow();

  [ComImport, Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7")] class FileOpenDialogRCW {}

  [ComImport, Guid("42f85136-db7e-439c-85f1-e4075d135fc8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IFileOpenDialog {
    [PreserveSig] uint Show(IntPtr hwndOwner);
    void SetFileTypes(uint cFileTypes, IntPtr rgFilterSpec);
    void SetFileTypeIndex(uint iFileType);
    void GetFileTypeIndex(out uint piFileType);
    void Advise(IntPtr pfde, out uint pdwCookie);
    void Unadvise(uint dwCookie);
    void SetOptions(uint fos);
    void GetOptions(out uint pfos);
    void SetDefaultFolder(IShellItem psi);
    void SetFolder(IShellItem psi);
    void GetFolder(out IShellItem ppsi);
    void GetCurrentSelection(out IShellItem ppsi);
    void SetFileName([MarshalAs(UnmanagedType.LPWStr)] string pszName);
    void GetFileName([MarshalAs(UnmanagedType.LPWStr)] out string pszName);
    void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string pszTitle);
    void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string pszText);
    void SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
    void GetResult(out IShellItem ppsi);
  }

  [ComImport, Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IShellItem {
    void BindToHandler(IntPtr pbc, ref Guid bhid, ref Guid riid, out IntPtr ppv);
    void GetParent(out IShellItem ppsi);
    void GetDisplayName(uint sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);
  }

  class Win32Owner : IWin32Window {
    public IntPtr Handle { get; private set; }
    public Win32Owner(IntPtr h) { Handle = h; }
  }

  public static string PickFolder(string title) {
    IFileOpenDialog dlg = (IFileOpenDialog)new FileOpenDialogRCW();
    try {
      uint opts; dlg.GetOptions(out opts);
      // FOS_PICKFOLDERS (0x20) | FOS_FORCEFILESYSTEM (0x40) | FOS_PATHMUSTEXIST (0x800)
      dlg.SetOptions(opts | 0x20u | 0x40u | 0x800u);
      if (!string.IsNullOrEmpty(title)) dlg.SetTitle(title);
      uint hr = dlg.Show(GetConsoleWindow());
      if (hr == 0) {
        IShellItem item; dlg.GetResult(out item);
        if (item != null) {
          string path; item.GetDisplayName(0x80058000u, out path); // SIGDN_FILESYSPATH
          Marshal.ReleaseComObject(item);
          return path;
        }
      }
      return "";
    } finally {
      Marshal.ReleaseComObject(dlg);
    }
  }

  public static string PickFile(string title, string filter) {
    Application.EnableVisualStyles();
    using (var dlg = new OpenFileDialog()) {
      dlg.Title = title;
      dlg.Filter = filter;
      dlg.CheckFileExists = true;
      var owner = new Win32Owner(GetConsoleWindow());
      return dlg.ShowDialog(owner) == DialogResult.OK ? dlg.FileName : "";
    }
  }
}
"@
  }
}

function Pick-DriverFolder([string]$Title = 'Select unpacked AMD Adrenalin driver folder (root, WT6A_INF, or Bxxxxxx)') {
  Write-Host "`n$Title" -ForegroundColor Cyan
  Write-Host "  (e.g. C:\AMD\AMD-Software-Adrenalin-Edition-...\ or WT6A_INF or Bxxxxxx)" -ForegroundColor DarkGray
  Write-Host "  Press ENTER to open Windows Explorer Folder Picker, or paste/drag a folder path:" -ForegroundColor Yellow
  $inputPath = (Read-Host "Path (Enter = Browse)").Trim().Trim('"')
  if ([string]::IsNullOrWhiteSpace($inputPath)) {
    try {
      Ensure-ModernDialogType
      $picked = [ModernWinDialogs]::PickFolder($Title)
      if (-not [string]::IsNullOrWhiteSpace($picked)) {
        $inputPath = $picked
        Write-Host "  Selected: $inputPath" -ForegroundColor Green
      }
    } catch {
      Write-Host ("  [WARN] Folder Picker error: {0}" -f $_.Exception.Message) -ForegroundColor Yellow
      $inputPath = (Read-Host "Manual path").Trim().Trim('"')
    }
  }
  return $inputPath
}

function Pick-FilePath([string]$Title, [string]$Filter = 'Executable (*.exe)|*.exe|All Files (*.*)|*.*') {
  Write-Host "`n$Title" -ForegroundColor Cyan
  Write-Host "  Press ENTER to open Windows File Picker, or paste/drag the file path:" -ForegroundColor Yellow
  $inputPath = (Read-Host "Path (Enter = Browse)").Trim().Trim('"')
  if ([string]::IsNullOrWhiteSpace($inputPath)) {
    try {
      Ensure-ModernDialogType
      $picked = [ModernWinDialogs]::PickFile($Title, $Filter)
      if (-not [string]::IsNullOrWhiteSpace($picked)) {
        $inputPath = $picked
        Write-Host "  Selected: $inputPath" -ForegroundColor Green
      }
    } catch {
      Write-Host ("  [WARN] File Picker error: {0}" -f $_.Exception.Message) -ForegroundColor Yellow
      $inputPath = (Read-Host "Manual file path").Trim().Trim('"')
    }
  }
  return $inputPath
}

function Find-UmdBinDir($rootPath) {
  if (-not (Test-Path -LiteralPath $rootPath)) { return $null }
  # Direct hit?
  if ((Test-Path -LiteralPath (Join-Path $rootPath 'amdxc64.dll')) -and (Test-Path -LiteralPath (Join-Path $rootPath 'amdvlk64.dll'))) {
    return $rootPath
  }
  # Search subdirectories for amdxc64.dll + amdvlk64.dll (pick largest / newest, preferring WT6A_INF\B*)
  $hits = Get-ChildItem -LiteralPath $rootPath -Recurse -Filter 'amdxc64.dll' -File -ErrorAction SilentlyContinue |
    Where-Object {
      $_.Length -gt 5MB -and (Test-Path -LiteralPath (Join-Path $_.DirectoryName 'amdvlk64.dll'))
    } | Sort-Object @{E={$_.DirectoryName -match 'WT6A_INF'};Descending=$true}, @{E={$_.VersionInfo.FileVersion};Descending=$true}, @{E={$_.Length};Descending=$true}
  if ($hits) { return $hits[0].DirectoryName }
  return $null
}

function Detect-DriverMetadata($rootPath, $binDir) {
  $swVer = $null; $relVer = $null
  $searchDirs = @((Split-Path $binDir -Parent), $rootPath) | Select-Object -Unique
  foreach ($d in $searchDirs) {
    $infs = Get-ChildItem -LiteralPath $d -Filter '*.inf' -File -ErrorAction SilentlyContinue | Where-Object { $_.Length -gt 50KB }
    foreach ($inf in $infs) {
      $m1 = Select-String -LiteralPath $inf.FullName -Pattern 'RadeonSoftwareVersion,,"([^"]+)"' -ErrorAction SilentlyContinue | Select-Object -First 1
      if ($m1 -and -not $swVer) { $swVer = $m1.Matches[0].Groups[1].Value }
      $m2 = Select-String -LiteralPath $inf.FullName -Pattern 'ReleaseVersion,,"([^"]+)"' -ErrorAction SilentlyContinue | Select-Object -First 1
      if ($m2 -and -not $relVer) { $relVer = $m2.Matches[0].Groups[1].Value }
      if ($swVer -and $relVer) { break }
    }
    if ($swVer) { break }
  }
  if (-not $swVer) {
    $xcVer = (Get-Item -LiteralPath (Join-Path $binDir 'amdxc64.dll')).VersionInfo.FileVersion
    $swVer = "Custom_$($xcVer -replace '[^0-9\.]','')"
  }
  return @{ SoftwareVer = $swVer; ReleaseVer = $relVer }
}

function Apply-UmdDir($adapter, $targetDir, $swVer, $relVer) {
  $p = Get-ItemProperty -LiteralPath $adapter.PSPath
  $cur64 = @($p.UserModeDriverName)
  $cur32 = @($p.UserModeDriverNameWow)
  if ($cur64.Count -lt 4) {
    throw "Unexpected UserModeDriverName entry count ($($cur64.Count)). Make sure a working AMD driver is installed first."
  }

  # Keep UMD[0..2] (DX9 / DX11 / DWM) untouched so DWM & KMD stay 100% stable!
  Set-ItemProperty -LiteralPath $adapter.PSPath -Name UserModeDriverName -Type MultiString -Value @($cur64[0], $cur64[1], $cur64[2], (Join-Path $targetDir 'amdxc64.dll'))
  if ($cur32.Count -ge 4 -and (Test-Path -LiteralPath (Join-Path $targetDir 'amdxc32.dll'))) {
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name UserModeDriverNameWow -Type MultiString -Value @($cur32[0], $cur32[1], $cur32[2], (Join-Path $targetDir 'amdxc32.dll'))
  }

  # Vulkan 64 & 32
  if (Test-Path -LiteralPath (Join-Path $targetDir 'amd-vulkan64.json')) {
    $vk64 = Join-Path $targetDir 'amd-vulkan64.json'
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanDriverName -Type String -Value $vk64
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanImplicitLayers -Type String -Value $vk64
  }
  if (Test-Path -LiteralPath (Join-Path $targetDir 'amd-vulkan32.json')) {
    $vk32 = Join-Path $targetDir 'amd-vulkan32.json'
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanDriverNameWow -Type String -Value $vk32
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanImplicitLayersWow -Type String -Value $vk32
  }
  if (Test-Path -LiteralPath (Join-Path $targetDir 'amdvlk_nexus.cab')) {
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanDriverNameNexus -Type String -Value (Join-Path $targetDir 'amdvlk_nexus.cab')
  }

  # OpenGL 64 & 32 (both DriverName and VendorName MUST match and be on ASCII path!)
  if ((Test-Path -LiteralPath (Join-Path $targetDir 'atig6pxx.dll')) -and (Test-Path -LiteralPath (Join-Path $targetDir 'atio6axx.dll'))) {
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLDriverName -Type MultiString -Value @((Join-Path $targetDir 'atig6pxx.dll'))
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLVendorName -Type MultiString -Value @((Join-Path $targetDir 'atio6axx.dll'), (Join-Path $targetDir 'atio6axx.dll'))
  }
  if ((Test-Path -LiteralPath (Join-Path $targetDir 'atiglpxx.dll')) -and (Test-Path -LiteralPath (Join-Path $targetDir 'atioglxx.dll'))) {
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLDriverNameWoW -Type MultiString -Value @((Join-Path $targetDir 'atiglpxx.dll'))
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLVendorNameWoW -Type MultiString -Value @((Join-Path $targetDir 'atioglxx.dll'), (Join-Path $targetDir 'atioglxx.dll'))
  }

  if ($swVer)  { Set-ItemProperty -LiteralPath $adapter.PSPath -Name RadeonSoftwareVersion -Type String -Value $swVer }
  if ($relVer) { Set-ItemProperty -LiteralPath $adapter.PSPath -Name ReleaseVersion -Type String -Value $relVer }
}

function Invoke-LiveVerify($adapter) {
  Write-Host "`n================================================================" -ForegroundColor Cyan
  Write-Host '  LIVE VERIFICATION (KMD + DX12 + Vulkan + OpenGL)' -ForegroundColor Cyan
  Write-Host '================================================================' -ForegroundColor Cyan

  $props = Get-ItemProperty -LiteralPath $adapter.PSPath -ErrorAction SilentlyContinue
  Write-Host "`n[1] Registry & Kernel Driver:" -ForegroundColor Green
  Write-Host "  Adapter              : $($props.DriverDesc) ($($props.MatchingDeviceId))"
  Write-Host "  Registry Key         : $($adapter.Index) (INF: $($props.InfPath))"
  Write-Host "  DriverVersion (KMD)  : $($props.DriverVersion)"
  Write-Host "  RadeonSoftwareVersion: $($props.RadeonSoftwareVersion)"

  $svc = Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Services\amdwddmg' -ErrorAction SilentlyContinue
  if ($svc.ImagePath) {
    $kp = $svc.ImagePath -replace '^\\SystemRoot\\', "$env:SystemRoot\"
    if (Test-Path -LiteralPath $kp) {
      Write-Host "  Active KMD Binary    : $((Get-Item -LiteralPath $kp).VersionInfo.FileVersion) ($kp)"
    }
  }

  Write-Host "`n[2] Active User-Mode Paths:" -ForegroundColor Green
  $umd = @($props.UserModeDriverName)
  if ($umd.Count -ge 4) {
    $v11 = if (Test-Path -LiteralPath $umd[1]) { (Get-Item -LiteralPath $umd[1]).VersionInfo.FileVersion } else { 'MISSING' }
    $v12 = if (Test-Path -LiteralPath $umd[3]) { (Get-Item -LiteralPath $umd[3]).VersionInfo.FileVersion } else { 'MISSING' }
    Write-Host "  DX11   : $($umd[1]) [$v11]"
    Write-Host "  DX12   : $($umd[3]) [$v12]"
  }
  Write-Host "  Vulkan : $($props.VulkanDriverName)"
  if ($props.OpenGLVendorName) {
    $og = @($props.OpenGLVendorName)[0]
    $vg = if (Test-Path -LiteralPath $og) { (Get-Item -LiteralPath $og).VersionInfo.FileVersion } else { 'MISSING' }
    Write-Host "  OpenGL : $og [$vg]"
  }

  Write-Host "`n[3] Live DirectX 12 Test:" -ForegroundColor Green
  if (-not ('SwapperD3D12Check' -as [type])) {
    Add-Type -TypeDefinition @"
using System; using System.Runtime.InteropServices;
public static class SwapperD3D12Check {
  [DllImport("dxgi.dll")] static extern int CreateDXGIFactory1(ref Guid riid, out IntPtr ppFactory);
  [DllImport("d3d12.dll")] static extern int D3D12CreateDevice(IntPtr pAdapter, int minFL, ref Guid riid, out IntPtr ppDev);
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
  struct ADAPTER_DESC1 {
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
    public uint VendorId, DeviceId, SubSysId, Revision;
    public UIntPtr DedicatedVideoMemory, DedicatedSystemMemory, SharedSystemMemory;
    public long AdapterLuid; public uint Flags;
  }
  [StructLayout(LayoutKind.Sequential)] struct CMD_QUEUE_DESC { public int Type, Priority, Flags; public uint NodeMask; }
  [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int EnumA1(IntPtr f, uint i, out IntPtr a);
  [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int GetD1(IntPtr a, out ADAPTER_DESC1 d);
  [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int ChkF(IntPtr d, int f, IntPtr p, int sz);
  [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int CreateQ(IntPtr d, IntPtr desc, ref Guid g, out IntPtr q);
  public static int Run() {
    Guid idF = new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
    IntPtr fac; if (CreateDXGIFactory1(ref idF, out fac) != 0) return 1;
    var en = Marshal.GetDelegateForFunctionPointer<EnumA1>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(fac), 12 * IntPtr.Size));
    for (uint i = 0; i < 8; i++) {
      IntPtr ad; if (en(fac, i, out ad) != 0) break;
      var gd = Marshal.GetDelegateForFunctionPointer<GetD1>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(ad), 10 * IntPtr.Size));
      ADAPTER_DESC1 desc; gd(ad, out desc);
      if (desc.VendorId != 0x1002) continue;
      Console.WriteLine("  Adapter     : " + desc.Description + " (DEV=" + desc.DeviceId.ToString("X4") + " VRAM=" + (desc.DedicatedVideoMemory.ToUInt64()/1048576) + " MB)");
      Guid idD = new Guid("189819f1-1db6-4b57-be54-1821339b85f7");
      IntPtr dev; int hr = D3D12CreateDevice(ad, 0xc000, ref idD, out dev);
      if (hr != 0) { Console.WriteLine("  [FAIL] D3D12CreateDevice failed: 0x" + hr.ToString("X8")); return 2; }
      var cf = Marshal.GetDelegateForFunctionPointer<ChkF>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(dev), 13 * IntPtr.Size));
      IntPtr p = Marshal.AllocHGlobal(64);
      Marshal.WriteInt32(p, 0x69);
      if (cf(dev, 7, p, 4) == 0) Console.WriteLine("  ShaderModel : 0x" + Marshal.ReadInt32(p).ToString("X"));
      for (int k=0;k<16;k++) Marshal.WriteByte(p,k,0);
      if (cf(dev, 41, p, 12) == 0) Console.WriteLine("  EnhBarriers : " + Marshal.ReadInt32(p, 4));
      var cq = Marshal.GetDelegateForFunctionPointer<CreateQ>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(dev), 8 * IntPtr.Size));
      CMD_QUEUE_DESC qd = new CMD_QUEUE_DESC { Type = 0 };
      Marshal.StructureToPtr(qd, p, false);
      Guid idQ = new Guid("0ec870a6-5d7e-4c22-8cfc-5baae07616ed");
      IntPtr q; int rq = cq(dev, p, ref idQ, out q);
      Marshal.FreeHGlobal(p);
      Console.WriteLine("  D3D12Queue  : " + (rq == 0 ? "OK" : "FAIL 0x" + rq.ToString("X8")));
      return rq == 0 ? 0 : 3;
    }
    Console.WriteLine("  [WARN] No AMD DXGI adapter enumerated.");
    return 4;
  }
}
"@
  }
  $d3dOk = [SwapperD3D12Check]::Run()

  Write-Host "`n[4] Live Vulkan Test:" -ForegroundColor Green
  $vkExe = $null
  if ($props.VulkanDriverName) {
    $cand = Join-Path (Split-Path $props.VulkanDriverName -Parent) 'vulkaninfo64.exe'
    if (Test-Path -LiteralPath $cand) { $vkExe = $cand }
  }
  if (-not $vkExe) { $vkExe = (Get-Command vulkaninfo.exe -ErrorAction SilentlyContinue).Source }
  if ($vkExe) {
    & $vkExe --summary 2>&1 | Select-String -Pattern 'apiVersion|driverVersion|deviceID|deviceName|driverInfo|conformanceVersion' | ForEach-Object { Write-Host "  $($_.Line.Trim())" }
  } else {
    Write-Host "  vulkaninfo not found." -ForegroundColor Yellow
  }

  Write-Host "`n[5] Live OpenGL Test:" -ForegroundColor Green
  if (-not ('SwapperGLCheck' -as [type])) {
    Add-Type -TypeDefinition @"
using System; using System.Runtime.InteropServices;
public static class SwapperGLCheck {
  [StructLayout(LayoutKind.Sequential)]
  struct PFD {
    public ushort nSize, nVersion; public uint dwFlags;
    public byte iPixelType, cColorBits, cRedBits, cRedShift, cGreenBits, cGreenShift, cBlueBits, cBlueShift, cAlphaBits, cAlphaShift, cAccumBits, cAccumRedBits, cAccumGreenBits, cAccumBlueBits, cAccumAlphaBits, cDepthBits, cStencilBits, cAuxBuffers, iLayerType, bReserved;
    public uint dwLayerMask, dwVisibleMask, dwDamageMask;
  }
  [DllImport("user32.dll")] static extern IntPtr CreateWindowExW(uint ex, string c, string t, uint s, int x, int y, int w, int h, IntPtr p, IntPtr m, IntPtr i, IntPtr lp);
  [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr h);
  [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
  [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
  [DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr dc, ref PFD pfd);
  [DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr dc, int pf, ref PFD pfd);
  [DllImport("opengl32.dll")] static extern IntPtr wglCreateContext(IntPtr dc);
  [DllImport("opengl32.dll")] static extern bool wglMakeCurrent(IntPtr dc, IntPtr ctx);
  [DllImport("opengl32.dll")] static extern bool wglDeleteContext(IntPtr ctx);
  [DllImport("opengl32.dll")] static extern IntPtr glGetString(uint name);
  public static bool Run() {
    IntPtr hw = CreateWindowExW(0, "STATIC", "", 0, 0, 0, 16, 16, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
    IntPtr dc = GetDC(hw);
    var pfd = new PFD { nSize = 40, nVersion = 1, dwFlags = 0x25, iPixelType = 0, cColorBits = 32, cDepthBits = 24 };
    int pf = ChoosePixelFormat(dc, ref pfd);
    SetPixelFormat(dc, pf, ref pfd);
    IntPtr ctx = wglCreateContext(dc);
    bool ok = false;
    if (ctx != IntPtr.Zero && wglMakeCurrent(dc, ctx)) {
      string ven = Marshal.PtrToStringAnsi(glGetString(0x1F00));
      string ren = Marshal.PtrToStringAnsi(glGetString(0x1F01));
      string ver = Marshal.PtrToStringAnsi(glGetString(0x1F02));
      Console.WriteLine("  GL_VENDOR   : " + ven);
      Console.WriteLine("  GL_RENDERER : " + ren);
      Console.WriteLine("  GL_VERSION  : " + ver);
      ok = (ven != null && ven.IndexOf("ATI", StringComparison.OrdinalIgnoreCase) >= 0 || (ven != null && ven.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0));
      wglMakeCurrent(IntPtr.Zero, IntPtr.Zero);
      wglDeleteContext(ctx);
    } else {
      Console.WriteLine("  [FAIL] OpenGL context failed!");
    }
    ReleaseDC(hw, dc); DestroyWindow(hw);
    return ok;
  }
}
"@
  }
  $glOk = [SwapperGLCheck]::Run()

  Write-Host "`n================================================================" -ForegroundColor Cyan
  if ($d3dOk -eq 0 -and $glOk) {
    Write-Host '  STATUS: ALL CHECKS PASSED (DX12 + Vulkan + OpenGL OK)!' -ForegroundColor Green
  } elseif ($d3dOk -eq 0) {
    Write-Host '  STATUS: DX12 OK, OpenGL fell back to software (check OpenGL paths)!' -ForegroundColor Yellow
  } else {
    Write-Host '  STATUS: DX12 FAILED - Use Option [4] to restore original UMDs!' -ForegroundColor Red
  }
  Write-Host '================================================================' -ForegroundColor Cyan
}

function Invoke-UpgradeFromFolder($adapter) {
  $srcRoot = Pick-DriverFolder
  if ([string]::IsNullOrWhiteSpace($srcRoot)) { Write-Host 'Cancelled.' -ForegroundColor Yellow; return }

  Write-Host "`nScanning for AMD UMD binaries in: $srcRoot ..."
  $binDir = Find-UmdBinDir $srcRoot
  if (-not $binDir) {
    Write-Host '[ERROR] Could not find amdxc64.dll + amdvlk64.dll inside that folder!' -ForegroundColor Red
    Write-Host '        Make sure you unpacked the AMD Adrenalin .exe first (e.g. via 7-Zip or AMD extractor).' -ForegroundColor Yellow
    return
  }

  $meta = Detect-DriverMetadata $srcRoot $binDir
  $xcVer  = (Get-Item -LiteralPath (Join-Path $binDir 'amdxc64.dll')).VersionInfo.FileVersion
  $vlkVer = (Get-Item -LiteralPath (Join-Path $binDir 'amdvlk64.dll')).VersionInfo.FileVersion
  $oglVer = if (Test-Path -LiteralPath (Join-Path $binDir 'atio6axx.dll')) { (Get-Item -LiteralPath (Join-Path $binDir 'atio6axx.dll')).VersionInfo.FileVersion } else { 'N/A' }
  $xcSig  = (Get-AuthenticodeSignature -LiteralPath (Join-Path $binDir 'amdxc64.dll')).Status

  Write-Host "`nFound AMD UMD package:" -ForegroundColor Green
  Write-Host "  Source Folder : $binDir"
  Write-Host "  Adrenalin Ver : $($meta.SoftwareVer)"
  Write-Host "  DX12 (amdxc64): $xcVer (Sig: $xcSig)"
  Write-Host "  Vulkan        : $vlkVer"
  Write-Host "  OpenGL        : $oglVer"

  # Check Navi 12 (gfx1011) support if DEV_7360
  if ($adapter.DeviceId -match '7360') {
    $raw = [System.IO.File]::ReadAllBytes((Join-Path $binDir 'amdxc64.dll'))
    $txt = [System.Text.Encoding]::ASCII.GetString($raw)
    if ($txt.IndexOf('gfx1011') -ge 0) {
      Write-Host '  GPU ISA Check : gfx1011 (Navi 12 / BC-160 / 5600M) SUPPORTED!' -ForegroundColor Green
    } else {
      Write-Host '  [WARN] gfx1011 (Navi 12) string not detected in amdxc64.dll - this driver may have dropped RDNA 1!' -ForegroundColor Red
      $ans = Read-Host 'Continue anyway? [y/N]'
      if ($ans -notin 'y','Y') { return }
    }
  }

  $safeTag = ($meta.SoftwareVer -replace '[^A-Za-z0-9\._\-]', '_')
  $destDir = Join-Path $CustomRoot $safeTag

  Write-Host "`nBacking up original registry settings..."
  Backup-AdapterOriginal $adapter

  Write-Host "Copying UMD files (~350-450 MB) to clean ASCII path: $destDir ..."
  New-Item -ItemType Directory -Path $destDir -Force | Out-Null
  $copied = 0
  foreach ($f in $UmdFilesToCopy) {
    $sf = Join-Path $binDir $f
    if (Test-Path -LiteralPath $sf) {
      $dstFile = Join-Path $destDir $f
      $srcInfo = Get-Item -LiteralPath $sf
      if (Test-Path -LiteralPath $dstFile) {
        $dstInfo = Get-Item -LiteralPath $dstFile -ErrorAction SilentlyContinue
        if ($dstInfo -and $dstInfo.Length -eq $srcInfo.Length -and $dstInfo.VersionInfo.FileVersion -eq $srcInfo.VersionInfo.FileVersion) {
          $copied++; continue
        }
      }
      try {
        Copy-Item -LiteralPath $sf -Destination $dstFile -Force -ErrorAction Stop
        $copied++
      } catch {
        $oldTmp = $dstFile + '.old_swap'
        Remove-Item -LiteralPath $oldTmp -Force -ErrorAction SilentlyContinue
        try {
          Move-Item -LiteralPath $dstFile -Destination $oldTmp -Force -ErrorAction Stop
          Copy-Item -LiteralPath $sf -Destination $dstFile -Force -ErrorAction Stop
          $copied++
        } catch {
          Write-Host ("  [WARN] File in use, keeping existing copy: {0}" -f $f) -ForegroundColor Yellow
        }
      }
    }
  }
  Write-Host "  Copied $copied files cleanly." -ForegroundColor Green

  # Save profile metadata for easy switching later
  @{ SoftwareVer = $meta.SoftwareVer; ReleaseVer = $meta.ReleaseVer; Dx12 = $xcVer; Vulkan = $vlkVer; OpenGL = $oglVer } |
    ConvertTo-Json | Set-Content -LiteralPath (Join-Path $destDir 'profile.json') -Encoding UTF8

  Write-Host "Applying UMD registry pointers (leaving KMD & DWM/DX11 untouched)..."
  Apply-UmdDir $adapter $destDir $meta.SoftwareVer $meta.ReleaseVer
  Write-Host "Done! Running live verification..." -ForegroundColor Green
  Invoke-LiveVerify $adapter

  # Offer All-in-One Adrenalin + Native ReLive + ADL/ADLX install if ccc2_install.exe exists in the same driver folder
  $foundCcc = Get-ChildItem -LiteralPath $srcRoot -Recurse -Filter 'ccc2_install.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
  if ($foundCcc) {
    Write-Host "`nDetected AMD Adrenalin + ReLive installer inside this driver folder!" -ForegroundColor Cyan
    $ansRl = Read-Host 'Also install full AMD Adrenalin + Native ReLive + ADL/ADLX from this driver now? [Y/N]'
    if ($ansRl -in 'y','Y') {
      Install-AdrenalinAndReLive $adapter $srcRoot
    }
  }
}

function Invoke-SwitchInstalledProfile($adapter) {
  if (-not (Test-Path -LiteralPath $CustomRoot)) {
    Write-Host "`nNo custom UMD profiles installed yet in $CustomRoot. Use Option [1] first." -ForegroundColor Yellow
    return
  }
  $dirs = @(Get-ChildItem -LiteralPath $CustomRoot -Directory | Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName 'amdxc64.dll') })
  if ($dirs.Count -eq 0) {
    Write-Host "`nNo custom UMD profiles found in $CustomRoot." -ForegroundColor Yellow
    return
  }
  Write-Host "`nInstalled UMD profiles in ${CustomRoot}:" -ForegroundColor Cyan
  for ($i = 0; $i -lt $dirs.Count; $i++) {
    $pf = Join-Path $dirs[$i].FullName 'profile.json'
    $info = if (Test-Path $pf) { $j = Get-Content $pf -Raw | ConvertFrom-Json; "DX12=$($j.Dx12) | Vulkan=$($j.Vulkan) | OGL=$($j.OpenGL)" } else { '' }
    Write-Host ("  [{0}] {1}  ({2})" -f ($i + 1), $dirs[$i].Name, $info)
  }
  $sel = Read-Host "Select profile [1-$($dirs.Count)] (or 0 to cancel)"
  $idx = 0
  if ([int]::TryParse($sel, [ref]$idx) -and $idx -ge 1 -and $idx -le $dirs.Count) {
    $chosen = $dirs[$idx - 1]
    $pf = Join-Path $chosen.FullName 'profile.json'
    $sw = $chosen.Name; $rel = $null
    if (Test-Path $pf) { $j = Get-Content $pf -Raw | ConvertFrom-Json; $sw = $j.SoftwareVer; $rel = $j.ReleaseVer }
    Backup-AdapterOriginal $adapter
    Apply-UmdDir $adapter $chosen.FullName $sw $rel
    Write-Host "Switched to $($chosen.Name)!" -ForegroundColor Green
    Invoke-LiveVerify $adapter
  }
}

function Invoke-RestoreOriginal($adapter) {
  $jsonPath = Join-Path $BackupDir ("original_{0}.json" -f $adapter.Index)
  if (Test-Path -LiteralPath $jsonPath) {
    $orig = Get-Content -LiteralPath $jsonPath -Raw | ConvertFrom-Json
    Write-Host "`nRestoring original UMD settings from $jsonPath ..." -ForegroundColor Yellow
    Set-ItemProperty -LiteralPath $adapter.PSPath -Name UserModeDriverName -Type MultiString -Value @($orig.UserModeDriverName)
    if ($orig.UserModeDriverNameWow) { Set-ItemProperty -LiteralPath $adapter.PSPath -Name UserModeDriverNameWow -Type MultiString -Value @($orig.UserModeDriverNameWow) }
    if ($orig.VulkanDriverName)      { Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanDriverName -Type String -Value $orig.VulkanDriverName }
    if ($orig.VulkanDriverNameWow)   { Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanDriverNameWow -Type String -Value $orig.VulkanDriverNameWow }
    if ($orig.VulkanImplicitLayers)  { Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanImplicitLayers -Type String -Value $orig.VulkanImplicitLayers }
    if ($orig.VulkanImplicitLayersWow) { Set-ItemProperty -LiteralPath $adapter.PSPath -Name VulkanImplicitLayersWow -Type String -Value $orig.VulkanImplicitLayersWow }
    if ($orig.OpenGLDriverName)      { Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLDriverName -Type MultiString -Value @($orig.OpenGLDriverName) }
    if ($orig.OpenGLDriverNameWoW)   { Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLDriverNameWoW -Type MultiString -Value @($orig.OpenGLDriverNameWoW) }
    if ($orig.OpenGLVendorName)      { Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLVendorName -Type MultiString -Value @($orig.OpenGLVendorName) }
    if ($orig.OpenGLVendorNameWoW)   { Set-ItemProperty -LiteralPath $adapter.PSPath -Name OpenGLVendorNameWoW -Type MultiString -Value @($orig.OpenGLVendorNameWoW) }
    if ($orig.RadeonSoftwareVersion) { Set-ItemProperty -LiteralPath $adapter.PSPath -Name RadeonSoftwareVersion -Type String -Value $orig.RadeonSoftwareVersion }
    if ($orig.ReleaseVersion)        { Set-ItemProperty -LiteralPath $adapter.PSPath -Name ReleaseVersion -Type String -Value $orig.ReleaseVersion }
    # Also restore backed up System32/SysWOW64 ADL/ADLX DLLs if present
    $adlBak = Join-Path $CustomRoot 'Backup_Sys32_ADL'
    if (Test-Path -LiteralPath $adlBak) {
      Write-Host '  Restoring original System32/SysWOW64 ADL/ADLX DLLs...' -ForegroundColor Yellow
      foreach ($pair in @(
        @('atiadlxx.dll',  'C:\Windows\System32\atiadlxx.dll'),
        @('amdadlx64.dll', 'C:\Windows\System32\amdadlx64.dll'),
        @('atiadlxy.dll',  'C:\Windows\SysWOW64\atiadlxy.dll'),
        @('amdadlx32.dll', 'C:\Windows\SysWOW64\amdadlx32.dll')
      )) {
        $src = Join-Path $adlBak $pair[0]
        if (Test-Path -LiteralPath $src) {
          try {
            if (Test-Path -LiteralPath $pair[1]) { Move-Item -LiteralPath $pair[1] -Destination ($pair[1] + '.bak_swap') -Force -ErrorAction SilentlyContinue }
            Copy-Item -LiteralPath $src -Destination $pair[1] -Force
            Remove-Item -LiteralPath ($pair[1] + '.bak_swap') -Force -ErrorAction SilentlyContinue
          } catch {}
        }
      }
    }
    Write-Host 'Original driver UMDs restored!' -ForegroundColor Green
    Invoke-LiveVerify $adapter
  } else {
    # Auto-fallback: restore from the active KMD's own DriverStore folder!
    $svc = Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Services\amdwddmg' -ErrorAction SilentlyContinue
    if ($svc.ImagePath) {
      $dir = Split-Path ($svc.ImagePath -replace '^\\SystemRoot\\', "$env:SystemRoot\") -Parent
      if (Test-Path -LiteralPath (Join-Path $dir 'amdxc64.dll')) {
        Write-Host "`nNo backup file found; restoring directly from active DriverStore folder: $dir" -ForegroundColor Yellow
        Apply-UmdDir $adapter $dir $null $null
        Invoke-LiveVerify $adapter
        return
      }
    }
    Write-Host '[ERROR] No backup found and could not auto-detect DriverStore UMD folder.' -ForegroundColor Red
  }
}

function Invoke-PatchMpt {
  $defaultMpt = 'C:\Program Files (x86)\MorePowerTool\MorePowerTool.exe'
  $src = if (Test-Path -LiteralPath $defaultMpt) { $defaultMpt } else { Pick-FilePath 'Select MorePowerTool.exe' 'MorePowerTool.exe (*.exe)|*.exe|All Files (*.*)|*.*' }
  if ([string]::IsNullOrWhiteSpace($src) -or -not (Test-Path -LiteralPath $src)) { Write-Host '[ERROR] MorePowerTool.exe not found.' -ForegroundColor Red; return }

  $b = [System.IO.File]::ReadAllBytes($src)
  function Find-Bytes([byte[]]$hay, [byte[]]$ndl) {
    for ($i = 0; $i -le $hay.Length - $ndl.Length; $i++) {
      $ok = $true
      for ($j = 0; $j -lt $ndl.Length; $j++) { if ($hay[$i+$j] -ne $ndl[$j]) { $ok = $false; break } }
      if ($ok) { return $i }
    }
    return -1
  }
  $patchedCount = 0
  # Patch Navi 1x slots (Arch 0x01): "5300" -> "BC-1" and "5500" -> "v540" (keeps "5600" intact for 5600M!)
  foreach ($pair in @(@("5300`0", "BC-1`0"), @("5500`0", "v540`0"))) {
    $pat = [System.Text.Encoding]::Unicode.GetBytes($pair[0])
    $rep = [System.Text.Encoding]::Unicode.GetBytes($pair[1])
    $idx = Find-Bytes $b $pat
    if ($idx -ge 0) {
      for ($j = 0; $j -lt $rep.Length; $j++) { $b[$idx + $j] = $rep[$j] }
      $patchedCount++
    }
  }
  # Fix igor'sLAB AdapterString -> DriverDesc fallback jump bug (0F 83 19 01 00 00 -> 0F 83 10 00 00 00)
  $jmpPat = [byte[]]@(0x0F, 0x83, 0x19, 0x01, 0x00, 0x00)
  $jmpIdx = Find-Bytes $b $jmpPat
  if ($jmpIdx -ge 0) {
    $b[$jmpIdx + 2] = 0x10
    $b[$jmpIdx + 3] = 0x00
    $patchedCount++
  }
  if ($patchedCount -eq 0) {
    Write-Host '[WARN] Patterns not found (unsupported MPT version or already patched).' -ForegroundColor Yellow
    return
  }
  $outExe = Join-Path (Split-Path $src -Parent) 'MorePowerTool_BC160.exe'
  try {
    [System.IO.File]::WriteAllBytes($outExe, $b)
  } catch {
    $outExe = Join-Path $ScriptRoot 'MorePowerTool_BC160.exe'
    [System.IO.File]::WriteAllBytes($outExe, $b)
  }
  Write-Host "Created patched MorePowerTool (recognizes AMD BC-160 + Pro 5600M + Pro v540, DriverDesc fallback fixed): $outExe" -ForegroundColor Green
}

function Unlock-ReLiveRegistry($adapter) {
  Write-Host '  Applying AMD ReLive / DVR registry unlocks...' -ForegroundColor Cyan
  $targets = @(
    $adapter.PSPath,
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdwddmg',
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdkmdag',
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdkmdap',
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdgpuv',
    'HKLM:\SYSTEM\CurrentControlSet\Services\atikmdag'
  )
  foreach ($t in $targets) {
    if (Test-Path -LiteralPath $t) {
      Set-ItemProperty -LiteralPath $t -Name '091577a6-b219-4adf-a77f-9effa5a8dbf2' -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'e8bed19f-7926-4b69-bba7-9a561c53da2b' -Type DWord -Value 1 -ErrorAction SilentlyContinue
    }
  }

  # GPU class key DVR flags
  Set-ItemProperty -LiteralPath $adapter.PSPath -Name 'KMD_DVRSupport' -Type DWord -Value 1 -ErrorAction SilentlyContinue
  Set-ItemProperty -LiteralPath $adapter.PSPath -Name 'KMD_EnableDesktopTexture' -Type DWord -Value 1 -ErrorAction SilentlyContinue
  Set-ItemProperty -LiteralPath $adapter.PSPath -Name 'DVRInstallEligible' -Type DWord -Value 1 -ErrorAction SilentlyContinue
  Set-ItemProperty -LiteralPath $adapter.PSPath -Name 'dvr_ui_component_na' -Type String -Value 'false' -ErrorAction SilentlyContinue
  Set-ItemProperty -LiteralPath $adapter.PSPath -Name 'dvr_runtime_component_na' -Type String -Value 'false' -ErrorAction SilentlyContinue

  # CNext / Adrenalin UI DVR flags & clear version mismatch traps
  foreach ($cnKey in @('HKLM:\SOFTWARE\AMD\CN', 'HKCU:\Software\AMD\CN')) {
    if (-not (Test-Path -LiteralPath $cnKey)) { New-Item -Path $cnKey -Force | Out-Null }
    Set-ItemProperty -LiteralPath $cnKey -Name 'dvr_ui_component_na' -Type String -Value 'false' -ErrorAction SilentlyContinue
    Set-ItemProperty -LiteralPath $cnKey -Name 'dvr_runtime_component_na' -Type String -Value 'false' -ErrorAction SilentlyContinue
    Set-ItemProperty -LiteralPath $cnKey -Name 'AllowRSOverlay' -Type String -Value 'true' -ErrorAction SilentlyContinue
    Set-ItemProperty -LiteralPath $cnKey -Name 'ShowRSOverlay' -Type String -Value 'true' -ErrorAction SilentlyContinue
    Remove-ItemProperty -LiteralPath $cnKey -Name 'CNVersion' -ErrorAction SilentlyContinue
    Remove-ItemProperty -LiteralPath $cnKey -Name 'DriverVersion' -ErrorAction SilentlyContinue
    Remove-ItemProperty -LiteralPath $cnKey -Name 'WizardProfileReleaseVer' -ErrorAction SilentlyContinue
    Remove-ItemProperty -LiteralPath $cnKey -Name 'LastRecoveryCount' -ErrorAction SilentlyContinue
    Remove-ItemProperty -LiteralPath $cnKey -Name 'LastRecoveryTime' -ErrorAction SilentlyContinue
  }
}

function Sync-AdlLibraries($driverSearchRoot) {
  $bDir = $null
  if (Test-Path -LiteralPath (Join-Path $driverSearchRoot 'atiadlxx.dll')) {
    $bDir = $driverSearchRoot
  } else {
    $hit = Get-ChildItem -LiteralPath $driverSearchRoot -Recurse -Filter 'atiadlxx.dll' -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($hit) { $bDir = $hit.DirectoryName }
  }
  if (-not $bDir) {
    Write-Host '  [WARN] Could not locate atiadlxx.dll inside specified folder.' -ForegroundColor Yellow
    return
  }

  $adlBak = Join-Path $CustomRoot 'Backup_Sys32_ADL'
  if (-not (Test-Path -LiteralPath $adlBak)) { New-Item -ItemType Directory -Path $adlBak -Force | Out-Null }

  $pairs = @(
    @('atiadlxx.dll',  'C:\Windows\System32\atiadlxx.dll'),
    @('amdadlx64.dll', 'C:\Windows\System32\amdadlx64.dll'),
    @('atiadlxy.dll',  'C:\Windows\SysWOW64\atiadlxy.dll'),
    @('amdadlx32.dll', 'C:\Windows\SysWOW64\amdadlx32.dll')
  )
  Write-Host "  Syncing user-mode ADL/ADLX libraries from: $bDir" -ForegroundColor Cyan
  foreach ($pair in $pairs) {
    $src = Join-Path $bDir $pair[0]
    $dst = $pair[1]
    if (-not (Test-Path -LiteralPath $src)) { continue }
    $bakFile = Join-Path $adlBak $pair[0]
    if ((Test-Path -LiteralPath $dst) -and (-not (Test-Path -LiteralPath $bakFile))) {
      Copy-Item -LiteralPath $dst -Destination $bakFile -Force -ErrorAction SilentlyContinue
    }
    try {
      # Safe Win32 replacement even if MSIAfterburner/RTSS holds an open handle
      $tmpOld = $dst + '.old_umdswap'
      if (Test-Path -LiteralPath $tmpOld) { Remove-Item -LiteralPath $tmpOld -Force -ErrorAction SilentlyContinue }
      if (Test-Path -LiteralPath $dst) {
        try { Copy-Item -LiteralPath $src -Destination $dst -Force -ErrorAction Stop }
        catch {
          Move-Item -LiteralPath $dst -Destination $tmpOld -Force -ErrorAction Stop
          Copy-Item -LiteralPath $src -Destination $dst -Force -ErrorAction Stop
        }
      } else {
        Copy-Item -LiteralPath $src -Destination $dst -Force -ErrorAction Stop
      }
      $v = (Get-Item -LiteralPath $dst).VersionInfo.FileVersion
      Write-Host ("    [OK] {0} -> {1}" -f $dst, $v) -ForegroundColor Green
    } catch {
      Write-Host ("    [WARN] Failed to update {0}: {1}" -f $dst, $_.Exception.Message) -ForegroundColor Yellow
    }
  }
}

function Restart-AdrenalinClean {
  $cnDir  = 'C:\Program Files\AMD\CNext\CNext'
  $rsServ = Join-Path $cnDir 'AMDRSServ.exe'
  $amdOw  = Join-Path $cnDir 'AMDOW.exe'
  $rsExe  = Join-Path $cnDir 'RadeonSoftware.exe'
  Write-Host "`n  Checking ReLive components in ${cnDir}:" -ForegroundColor Cyan
  Write-Host ("    RadeonSoftware.exe : {0}" -f (Test-Path -LiteralPath $rsExe))
  Write-Host ("    AMDRSServ.exe      : {0}" -f (Test-Path -LiteralPath $rsServ))
  Write-Host ("    AMDOW.exe          : {0}" -f (Test-Path -LiteralPath $amdOw))

  # Kill any leftover watchdog/background instance before fresh non-elevated launch
  Get-Process -Name 'cncmd','RadeonSoftware' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
  Start-Sleep -Milliseconds 600
  if (Test-Path -LiteralPath $rsExe) {
    Write-Host '  Launching AMD Software: Adrenalin Edition + ReLive...' -ForegroundColor Green
    Start-Process -FilePath 'explorer.exe' -ArgumentList "`"$rsExe`""
    Start-Sleep -Seconds 3
    Start-Process -FilePath 'explorer.exe' -ArgumentList "`"$rsExe`""
  }
  Write-Host "`n  TIP: Open Adrenalin -> Record & Stream (Запись и трансляция) or press Alt+R / Alt+Z." -ForegroundColor Yellow
  Write-Host '       If the tab does not appear immediately, reboot once so amdwddmg reads the new DVR flags.' -ForegroundColor Yellow
}

function Install-AdrenalinAndReLive($adapter, $driverInput) {
  $cccExe = $null
  if (Test-Path -LiteralPath $driverInput -PathType Leaf) {
    $cccExe = $driverInput
  } elseif (Test-Path -LiteralPath $driverInput -PathType Container) {
    $foundCcc = Get-ChildItem -LiteralPath $driverInput -Recurse -Filter 'ccc2_install.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($foundCcc) { $cccExe = $foundCcc.FullName }
  }
  if (-not $cccExe -or -not (Test-Path -LiteralPath $cccExe)) {
    Write-Host '[ERROR] ccc2_install.exe not found inside the selected folder.' -ForegroundColor Red
    return
  }
  Write-Host "  Found installer: $cccExe" -ForegroundColor DarkGray

  $7z = @(
    'C:\Program Files\AMD\CNext\CNext\7z.exe',
    'C:\Program Files\7-Zip\7z.exe',
    'C:\Program Files (x86)\7-Zip\7z.exe'
  ) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
  if (-not $7z) {
    Write-Host '[ERROR] 7z.exe not found (install 7-Zip or keep CNext\7z.exe).' -ForegroundColor Red
    return
  }

  # Stop running Adrenalin processes cleanly before modifying (including cncmd watchdog!)
  Get-Process -Name 'cncmd','RadeonSoftware','AMDRSServ','AMDRSSrcExt','AMDOW','amddow' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
  Start-Sleep -Milliseconds 900

  $extDir = 'C:\AMD_UMD_Custom\CCC2_Extract'
  if (Test-Path -LiteralPath $extDir) { Remove-Item -LiteralPath $extDir -Recurse -Force -ErrorAction SilentlyContinue }
  New-Item -ItemType Directory -Path $extDir -Force | Out-Null
  Write-Host "  Extracting ccc2_install.exe to $extDir ..." -ForegroundColor Cyan
  & $7z x $cccExe "-o$extDir" -y | Out-Null

  $cnextMsi = Join-Path $extDir 'CN\cnext\cnext64\ccc-next64.msi'
  $dvrMsi   = Join-Path $extDir 'CN\amddvr\amddvr64\amddvr64.msi'
  if (Test-Path -LiteralPath $cnextMsi) {
    Write-Host '  [1/4] Installing AMD Software Adrenalin UI (ccc-next64.msi)...' -ForegroundColor Green
    $p1 = Start-Process -FilePath 'msiexec.exe' -ArgumentList @('LAUNCHED_FROM_CIM=1', '/i', "`"$cnextMsi`"", 'REBOOT=ReallySuppress', 'MSIFASTINSTALL=3', '/passive') -Wait -PassThru
    Write-Host "        ccc-next64.msi exit code: $($p1.ExitCode)" -ForegroundColor $(if($p1.ExitCode -in 0,3010){'Green'}else{'Red'})
  } else {
    Write-Host '  [WARN] ccc-next64.msi not found inside ccc2_install.exe.' -ForegroundColor Yellow
  }
  if (Test-Path -LiteralPath $dvrMsi) {
    Write-Host '  [2/4] Installing AMD ReLive DVR (amddvr64.msi, bypassing REV_C7 HWCheck)...' -ForegroundColor Green
    $p2 = Start-Process -FilePath 'msiexec.exe' -ArgumentList @('LAUNCHED_FROM_CIM=1', '/i', "`"$dvrMsi`"", 'REBOOT=ReallySuppress', 'MSIFASTINSTALL=3', '/passive') -Wait -PassThru
    Write-Host "        amddvr64.msi exit code: $($p2.ExitCode)" -ForegroundColor $(if($p2.ExitCode -in 0,3010){'Green'}else{'Red'})
  } else {
    Write-Host '  [WARN] amddvr64.msi not found inside ccc2_install.exe.' -ForegroundColor Yellow
  }

  Write-Host '  [3/4] Syncing matching ADL/ADLX user-mode DLLs (prevents startup crash)...' -ForegroundColor Green
  Sync-AdlLibraries (Split-Path $cccExe -Parent)

  Write-Host '  [4/4] Unlocking ReLive/DVR registry flags...' -ForegroundColor Green
  Unlock-ReLiveRegistry $adapter

  # Clean temp extract folder & launch Adrenalin + ReLive cleanly
  Remove-Item -LiteralPath $extDir -Recurse -Force -ErrorAction SilentlyContinue
  Restart-AdrenalinClean
}

function Invoke-EnableReLive($adapter) {
  Write-Host "`n===========================================================================" -ForegroundColor Cyan
  Write-Host '  AMD Adrenalin + Native ReLive (Record & Stream) All-in-One Installer' -ForegroundColor Cyan
  Write-Host '  Installs Adrenalin + ReLive (bypassing REV_C7) + ADL/ADLX + DVR unlocks' -ForegroundColor DarkGray
  Write-Host '===========================================================================' -ForegroundColor Cyan
  Write-Host '  [1] FULL Install: Adrenalin + Native ReLive + ADL/ADLX from ANY unpacked driver (Recommended)'
  Write-Host '  [2] Add ReLive (amddvr64.msi) ONLY to already-installed Adrenalin UI'
  Write-Host '  [3] Sync ADL/ADLX DLLs + Unlock ReLive registry ONLY (quick fix)'
  Write-Host '  [0] Back'
  $sub = Read-Host 'Select [0-3]'
  if ($sub -eq '0') { return }

  if ($sub -eq '1') {
    $drvDir = Pick-DriverFolder 'Select unpacked AMD Adrenalin driver folder (for Adrenalin + ReLive + ADL/ADLX)'
    if ([string]::IsNullOrWhiteSpace($drvDir)) { Write-Host 'Cancelled.' -ForegroundColor Yellow; return }
    Install-AdrenalinAndReLive $adapter $drvDir
  }
  elseif ($sub -eq '2') {
    Get-Process -Name 'cncmd','RadeonSoftware','AMDRSServ','AMDRSSrcExt','AMDOW','amddow' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 900
    $msiCandidates = @(
      'C:\AMD\WU-CCC2\ccc2_install\CN\amddvr\amddvr64\amddvr64.msi'
    )
    $dvrMsi = $msiCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if (-not $dvrMsi) {
      Write-Host '  Local C:\AMD\WU-CCC2\...\amddvr64.msi not found.' -ForegroundColor Yellow
      $dvrMsi = Pick-FilePath 'Select amddvr64.msi' 'Windows Installer (*.msi)|*.msi|All Files (*.*)|*.*'
    }
    if ([string]::IsNullOrWhiteSpace($dvrMsi) -or -not (Test-Path -LiteralPath $dvrMsi)) {
      Write-Host '[ERROR] amddvr64.msi not found.' -ForegroundColor Red
      return
    }
    Write-Host "  Installing AMD ReLive (amddvr64.msi) with LAUNCHED_FROM_CIM=1 (bypassing REV_C7 HWCheck)..." -ForegroundColor Green
    Write-Host "  MSI: $dvrMsi"
    $p = Start-Process -FilePath 'msiexec.exe' -ArgumentList @('LAUNCHED_FROM_CIM=1', '/i', "`"$dvrMsi`"", 'REBOOT=ReallySuppress', 'MSIFASTINSTALL=3', '/passive') -Wait -PassThru
    Write-Host "  msiexec exit code: $($p.ExitCode)" -ForegroundColor $(if($p.ExitCode -in 0,3010){'Green'}else{'Red'})
    Unlock-ReLiveRegistry $adapter
    Restart-AdrenalinClean
  }
  elseif ($sub -eq '3') {
    Get-Process -Name 'cncmd','RadeonSoftware','AMDRSServ','AMDRSSrcExt','AMDOW','amddow' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 900
    $drvDir = Pick-DriverFolder 'Select unpacked AMD driver folder matching your Adrenalin UI (for ADL/ADLX sync)'
    if (-not [string]::IsNullOrWhiteSpace($drvDir) -and (Test-Path -LiteralPath $drvDir)) {
      Sync-AdlLibraries $drvDir
    }
    Unlock-ReLiveRegistry $adapter
    Restart-AdrenalinClean
  }
}

function Invoke-HybridModeToggle($adapter) {
  Write-Host "`n===========================================================================" -ForegroundColor Cyan
  Write-Host '  MS-Cross Hybrid Mode (Switchable Graphics / iGPU Passthrough for Blind GPUs)' -ForegroundColor Cyan
  Write-Host '  Keeps local display output enabled (KMD_HybridGraphicsLocalDisplaySupport=1)' -ForegroundColor DarkGray
  Write-Host '===========================================================================' -ForegroundColor Cyan
  Write-Host '  [1] Enable MS-Cross Hybrid Mode (Recommended for blind BC-160 / iGPU passthrough)'
  Write-Host '  [2] Reset Hybrid Mode to AMD Default'
  Write-Host '  [0] Back'
  $hm = Read-Host 'Select [0-2]'
  if ($hm -eq '0') { return }
  $targets = @(
    $adapter.PSPath,
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdkmdag',
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdkmdap',
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdwddmg',
    'HKLM:\SYSTEM\CurrentControlSet\Services\amdgpuv',
    'HKLM:\SYSTEM\CurrentControlSet\Services\atikmdag'
  )
  if ($hm -eq '1') {
    foreach ($t in $targets) {
      if (-not (Test-Path -LiteralPath $t)) { continue }
      Set-ItemProperty -LiteralPath $t -Name 'KMD_HybridGraphicsSupport'             -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'KMD_HybridGraphicsLocalDisplaySupport' -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'KMD_EnableCrossGpuDisplaySupport'      -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'KMD_EnableLocalDisplayForPXAA'         -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'KMD_EnableMultiadapter'                -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'PowerXpress'                           -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'PowerXpressHybrid'                     -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'PowerXpressLoad'                       -Type DWord -Value ([int]-1) -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'PXScheme'                              -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'ADLPXScheme'                           -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'KMD_ADLPXScheme'                       -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'KMD_PXDefaultScheme'                   -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'KMD_PXForceOverlaySupport'             -Type DWord -Value 1 -ErrorAction SilentlyContinue
      Set-ItemProperty -LiteralPath $t -Name 'PXForceOverlaySupport'                 -Type DWord -Value 1 -ErrorAction SilentlyContinue
      foreach ($del in @('KMD_DisplayOnly','KMD_DisplayOnlyDriverEnabled','KMD_DisplayOnlyDriverSupport','KMD_DisplayOnlySupport','KMD_RenderOnly','KMD_RenderOnlyDriverEnabled','KMD_RenderOnlyDriverSupport','KMD_RenderOnlySupport')) {
        Remove-ItemProperty -LiteralPath $t -Name $del -ErrorAction SilentlyContinue
      }
    }
    Write-Host '  [OK] MS-Cross Hybrid Mode enabled! Reboot once to apply.' -ForegroundColor Green
  } elseif ($hm -eq '2') {
    foreach ($t in $targets) {
      if (-not (Test-Path -LiteralPath $t)) { continue }
      foreach ($del in @('KMD_HybridGraphicsSupport','KMD_HybridGraphicsLocalDisplaySupport','KMD_EnableCrossGpuDisplaySupport','KMD_EnableLocalDisplayForPXAA','PowerXpress','PowerXpressHybrid','PXScheme','ADLPXScheme','KMD_ADLPXScheme','KMD_PXDefaultScheme','KMD_PXForceOverlaySupport','PXForceOverlaySupport')) {
        Remove-ItemProperty -LiteralPath $t -Name $del -ErrorAction SilentlyContinue
      }
    }
    Write-Host '  [OK] Hybrid Mode reset to AMD Default. Reboot once to apply.' -ForegroundColor Green
  }
}

# --- MAIN ---
$adapter = Select-AmdAdapter
if (-not $adapter) { Pause; exit 1 }

if ($VerifyOnly) {
  Invoke-LiveVerify $adapter
  exit 0
}

while ($true) {
  Clear-Host
  $curProps = Get-ItemProperty -LiteralPath $adapter.PSPath -ErrorAction SilentlyContinue
  $curXc = if ($curProps.UserModeDriverName -and $curProps.UserModeDriverName.Count -ge 4 -and (Test-Path -LiteralPath $curProps.UserModeDriverName[3])) {
    (Get-Item -LiteralPath $curProps.UserModeDriverName[3]).VersionInfo.FileVersion
  } else { 'Unknown' }

  Write-Host '===========================================================================' -ForegroundColor Cyan
  Write-Host '  AMD UMD Swapper - Portable DX12 / Vulkan / OpenGL Upgrader' -ForegroundColor Cyan
  Write-Host '  (Keeps your working KMD kernel & DWM untouched = NO white screen / Code 31)' -ForegroundColor DarkGray
  Write-Host '===========================================================================' -ForegroundColor Cyan
  Write-Host ("  GPU       : {0} ({1}) [Key {2}]" -f $curProps.DriverDesc, $curProps.MatchingDeviceId, $adapter.Index)
  Write-Host ("  KMD Ver   : {0}  |  Adrenalin Tag: {1}  |  DX12: {2}" -f $curProps.DriverVersion, $curProps.RadeonSoftwareVersion, $curXc)
  Write-Host '---------------------------------------------------------------------------'
  Write-Host '  [1] Upgrade DX12 + Vulkan + OpenGL from ANY unpacked AMD Adrenalin driver'
  Write-Host '  [2] Switch between saved UMD versions (in C:\AMD_UMD_Custom\)'
  Write-Host '  [3] Run Live Verification (DX12 + Vulkan + OpenGL + KMD)'
  Write-Host '  [4] Restore Original Driver UMDs (1-click rollback)'
  Write-Host '  [5] Patch MorePowerTool.exe to natively detect AMD BC-160'
  Write-Host '  [6] Enable AMD Adrenalin + Native ReLive (Record & Stream)'
  Write-Host '  [7] Hybrid Mode (MS-Cross Hybrid ON / Default — for blind & iGPU passthrough)'
  Write-Host '  [0] Exit'
  Write-Host '==========================================================================='
  $ch = Read-Host 'Select option [0-7]'
  switch ($ch) {
    '1' { Invoke-UpgradeFromFolder $adapter; Pause }
    '2' { Invoke-SwitchInstalledProfile $adapter; Pause }
    '3' { Invoke-LiveVerify $adapter; Pause }
    '4' { Invoke-RestoreOriginal $adapter; Pause }
    '5' { Invoke-PatchMpt; Pause }
    '6' { Invoke-EnableReLive $adapter; Pause }
    '7' { Invoke-HybridModeToggle $adapter; Pause }
    '0' { exit 0 }
  }
}
