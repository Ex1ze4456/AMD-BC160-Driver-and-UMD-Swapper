# AMD UMD Swapper (BC-160 / Radeon Pro 5600M / Navi 12)

> **Modern DirectX 12, Vulkan 1.4, and OpenGL 4.6 on top of your working AMD kernel (`22.10` / `30.0.x`) — without white screens, Code 31, or Test Signing.**

[🇷🇺 Русский](#-русский) | [🇬🇧 English](#-english)

---

## 🇷🇺 Русский

### Зачем это нужно?
На видеокартах **AMD BC-160** (с распаянным видеовыходом) и **AMD Radeon Pro 5600M** (**Navi 12 / `DEV_7360`**, HBM2) все официальные и модифицированные ядра драйвера AMD новее ветки `22.10` (то есть `31.0.x` / `32.0.x`, WDDM 3.1/3.2) вызывают **белый экран с курсором** при выводе изображения.

Из-за этого приходится сидеть на стабильном WHQL-ядре **22.10 (`30.0.21030.1003`)** (например, из R.ID / Amernime). Проблема в том, что вместе со старым ядром ставятся устаревшие user-mode библиотеки **DX12 (`amdxc64.dll`)**, **Vulkan (`amdvlk64.dll`)** и **OpenGL (`atio6axx.dll`)** образца 2022–2023 года — из-за чего:
- вылетают современные игры (новые **Resident Evil**, **Forza**, **TLOU Part II** и др.);
- теряется заметная часть FPS из-за старого компилятора шейдеров.

**AMD UMD Swapper** решает эту проблему: берёт **только user-mode графику (DX12 + Vulkan + OpenGL)** из **любого свежего официального драйвера AMD Adrenalin** (например, для RX 5700 XT) и аккуратно подключает её поверх вашего уже работающего ядра.

### Что даёт и почему это безопасно
| Компонент | Что делает утилита | Результат |
|---|---|---|
| **Ядро (`amdkmdag.sys`)** | **Не трогается** | Никакого белого экрана и ошибки **Код 31** |
| **DX11 / DWM (`amdxx64.dll`)** | **Не трогается** | Рабочий стол Windows 10/11 остаётся 100% стабильным |
| **DirectX 12 (`amdxc64/32.dll` + `amdxcffx64.dll`)** | Обновляется из свежего Adrenalin | Актуальный компилятор шейдеров, **Shader Model 6.8**, **Enhanced Barriers**, заметный прирост FPS |
| **Vulkan (`amdvlk64/32.dll`)** | Обновляется из свежего Adrenalin | **Vulkan 1.4.x** (например `1.4.315` в Adrenalin `26.11.2`) |
| **OpenGL (`atio6axx/atig6pxx`)** | Обновляется парой через ASCII-путь `C:\AMD_UMD_Custom\` | Полный **OpenGL 4.6** без багов с кириллицей в пути |
| **Test Signing / Secure Boot** | **Не требуется** | Все DLL имеют оригинальную цифровую подпись AMD, античиты и Secure Boot работают штатно |

### Основные возможности
- Автопоиск видеокарты AMD в реестре (поддержка нескольких GPU).
- Автопоиск нужных DLL внутри любой распакованной папки драйвера AMD + проверка поддержки архитектуры `gfx1011` (Navi 12).
- Автоматическое копирование только нужных библиотек (~350–450 МБ вместо 2.6 ГБ) в `C:\AMD_UMD_Custom\<версия>\` — исходный распакованный драйвер потом можно удалить.
- Автоматический бэкап исходного состояния реестра в `Backup\` и **откат в 1 клик**.
- Мгновенное переключение между несколькими сохранёнными версиями UMD без переустановки драйвера.
- Встроенный **живой тест** `DirectX 12` (`D3D12CreateDevice`, `ShaderModel`, `EnhancedBarriers`, `CreateCommandQueue`), `Vulkan` (`vulkaninfo`) и `OpenGL` (`wglCreateContext`).
- **Бонус:** встроенный патчер **`MorePowerTool.exe` → `MorePowerTool_BC160.exe`** (пункт `[5]`), чтобы MorePowerTool нативно видел `AMD BC-160` в выпадающем списке без ручных `.reg` файлов.

### Установка (3 шага)
1. Убедитесь, что у вас уже установлен рабочий базовый драйвер с картинкой (например, R.ID с ядром `2210` / `30.0.21030.1003`).
2. Скачайте **свежий официальный драйвер AMD Adrenalin** (например, для **RX 5700 XT** — та же архитектура RDNA 1) и **распакуйте `.exe` архиватором 7-Zip** в любую папку (*устанавливать его не нужно!*).
3. Запустите **`AMD_UMD_Swapper.bat`** (сам запросит права Администратора):
   - Выберите **`[1]`** и укажите распакованную папку драйвера (или просто нажмите `Enter`, чтобы выбрать в окне Проводника).
   - Дождитесь копирования и проверьте результат встроенного теста — должно показать `ALL CHECKS PASSED (DX12 + Vulkan + OpenGL OK)!`.
   - *Рекомендуется:* перед запуском игр сбросить кэш шейдеров в AMD Adrenalin (*Игры → Видеокарта → Сбросить кэш шейдеров*).

### Меню утилиты
- `[1]` — Обновить DX12 + Vulkan + OpenGL из любой распакованной папки драйвера AMD
- `[2]` — Переключиться между сохранёнными версиями UMD в `C:\AMD_UMD_Custom\`
- `[3]` — Запустить живую проверку KMD + DX12 + Vulkan + OpenGL
- `[4]` — Вернуть исходные библиотеки драйвера (откат в 1 клик)
- `[5]` — Пропатчить `MorePowerTool.exe` для нативного определения `AMD BC-160`

---

## 🇬🇧 English

### Why does this exist?
On **AMD BC-160** (with soldered video output) and **AMD Radeon Pro 5600M** (**Navi 12 / `DEV_7360`**, HBM2), every AMD kernel-mode display driver newer than branch `22.10` (`31.0.x` / `32.0.x`, WDDM 3.1/3.2) triggers a **solid white screen with a movable cursor** on primary display scanout.

Users are forced to stay on the stable WHQL **22.10 (`30.0.21030.1003`)** kernel (e.g., via R.ID / Amernime). However, pairing that kernel with legacy packages leaves you stuck on outdated 2022–2023 **DX12 (`amdxc64.dll`)**, **Vulkan (`amdvlk64.dll`)**, and **OpenGL (`atio6axx.dll`)** user-mode libraries, causing:
- Crashes in modern titles (recent **Resident Evil**, **Forza**, **TLOU Part II**, etc.);
- Significantly lower gaming performance due to an outdated shader compiler.

**AMD UMD Swapper** extracts **only the user-mode graphics stack (DX12 + Vulkan + OpenGL)** from **any unpacked official AMD Adrenalin driver** (such as RX 5700 XT) and binds it cleanly on top of your already-working kernel.

### How it works & why it's safe
| Component | Action | Result |
|---|---|---|
| **Kernel (`amdkmdag.sys`)** | **Untouched** | Zero risk of white screen or **Code 31** |
| **DX11 / DWM (`amdxx64.dll`)** | **Untouched** | Windows 10/11 desktop composition stays 100% stable |
| **DirectX 12 (`amdxc64/32.dll` + `amdxcffx64.dll`)** | Upgraded from latest Adrenalin | Modern shader compiler, **Shader Model 6.8**, **Enhanced Barriers**, higher FPS |
| **Vulkan (`amdvlk64/32.dll`)** | Upgraded from latest Adrenalin | **Vulkan 1.4.x** (e.g. `1.4.315` from Adrenalin `26.11.2`) |
| **OpenGL (`atio6axx/atig6pxx`)** | Upgraded as a matched pair in ASCII path `C:\AMD_UMD_Custom\` | Full **OpenGL 4.6** without non-ASCII path loader bugs |
| **Test Signing / Secure Boot** | **Not required** | All DLLs retain original AMD Authenticode signatures; Secure Boot & anti-cheats stay happy |

### Features
- Automatic AMD GPU detection in Windows Registry (with multi-GPU selector).
- Automatic discovery of UMD binaries inside any extracted AMD Adrenalin directory + `gfx1011` (Navi 12) ISA presence check.
- Copies only the required UMD files (~350–450 MB instead of 2.6 GB) to `C:\AMD_UMD_Custom\<version>\` — you can safely delete the extracted installer afterward.
- Automatic first-run backup to `Backup\` and **1-click rollback**.
- Instant switching between multiple saved UMD profiles without reinstalling drivers.
- Built-in **live verification** for `DirectX 12` (`D3D12CreateDevice`, `ShaderModel`, `EnhancedBarriers`, `CreateCommandQueue`), `Vulkan` (`vulkaninfo`), and `OpenGL` (`wglCreateContext`).
- **Bonus:** Built-in **`MorePowerTool.exe` → `MorePowerTool_BC160.exe` patcher** (Option `[5]`) so MorePowerTool natively lists `AMD BC-160` without manual `.reg` hacks.

### Quick Start (3 Steps)
1. Have a working base display driver installed (e.g., R.ID with `2210` / `30.0.21030.1003` kernel).
2. Download the **latest official AMD Adrenalin driver** (e.g., for **RX 5700 XT**, same RDNA 1 generation) and **extract the `.exe` using 7-Zip** into any folder (*do not run the AMD installer!*).
3. Run **`AMD_UMD_Swapper.bat`** (auto-elevates as Administrator):
   - Choose **`[1]`** and point it to the extracted driver folder (or press `Enter` to browse via File Explorer).
   - Verify the built-in live check reports `ALL CHECKS PASSED (DX12 + Vulkan + OpenGL OK)!`.
   - *Recommended:* Reset your AMD Shader Cache before launching games so shaders recompile with the new DX12/Vulkan compiler.

### Requirements
- Windows 10 / Windows 11 (64-bit)
- Any already-installed working AMD display driver (WDDM 3.0+ recommended)
- No third-party dependencies (pure PowerShell + Windows native APIs)

### Disclaimer
Use at your own risk. This tool modifies display adapter user-mode registry pointers (`UserModeDriverName`, `VulkanDriverName`, `OpenGLDriverName`, `OpenGLVendorName`) and backs up your original configuration before making any changes. All AMD driver binaries remain property of Advanced Micro Devices, Inc. and are **not** redistributed in this repository.

### License
[MIT License](LICENSE)
