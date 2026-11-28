# AMD BC-160 Driver & UMD Swapper (Navi 12 / Radeon Pro 5600M)

> **Ready-to-use 1-Click All-in-One Driver & Portable UMD Swapper: Modern DirectX 12, Vulkan 1.4, OpenGL 4.6, MS-Cross Hybrid Mode, AND full AMD Software: Adrenalin Edition + Native ReLive on top of WHQL KMD `22.10` (`30.0.x`) — without white screens, Code 31, or Test Signing.**

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)

[🇷🇺 Русский](#-русский) | [🇬🇧 English](#-english) | [🐧 Linux (DCN + VCN)](#-linux-разблокировка-dcn-и-vcn) | [📢 Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat)

---

## 🇷🇺 Русский

### ⚡ Не хотите возиться вручную? Есть готовый 1-клик All-in-One драйвер!
Если вы не хотите отдельно скачивать R.ID, распаковывать официальный драйвер AMD и собирать всё руками — скачайте **готовый All-in-One пакет**, который **делает всё за вас в 1 клик**:
- 👉 **[Скачать BC160-AllInOne-26.11.2-KMD2210.7z (764 МБ)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.1.0/BC160-AllInOne-26.11.2-KMD2210.7z)**

> [!IMPORTANT]
> **Настоятельная рекомендация перед установкой драйвера!** Если до этого у вас уже стояли другие драйверы AMD — **полностью удалите их через утилиту DDU (Display Driver Uninstaller)** и перезагрузите ПК. Это исключит конфликты драйверов и позволит чисто установить наиболее стабильное **WHQL-ядро `2210` от R.ID**.

- **Как установить:** распакуйте архив → запустите **`Install_BC160.bat`** → нажмите **`[1]`**.
- **Что сделает сам:** поставит стабильное WHQL-ядро `2210` (если его ещё нет, например после DDU — работает с **Secure Boot ON**), обновит **DX12 (SM 6.8) + Vulkan 1.4.315 + OpenGL 4.6** до `26.11.2`, установит **AMD Software: Adrenalin Edition 26.11.2 + нативную запись ReLive** (в обход блокировки `REV_C7`), синхронизирует `ADL/ADLX` и проведёт живую проверку. Внутри также есть откат в 1 клик (`[5]`) и патчер `MorePowerTool` (`[6]`).

> Если вы хотите **сами подставлять любые будущие версии** драйверов AMD — скачайте лёгкий скрипт **[AMD-UMD-Swapper-v1.1.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.1.0/AMD-UMD-Swapper-v1.1.zip)** (~24 КБ) по инструкции ниже.

### 📢 Соцсети и обновления
- **Telegram-канал автора:** [@Ex1zeQuat](https://t.me/Ex1zeQuat) — следите за новыми версиями, тестами на **AMD BC-160** и гайдами!

### ✨ Что нового в v1.1.0
- **Полная поддержка AMD Software: Adrenalin Edition + нативная запись ReLive (Запись и трансляция)** — пункт **`[6]` → `[1]`** «всё-в-одном» (и автоматическое предложение сразу после пункта `[1]`):
  - Извлекает и ставит `ccc-next64.msi` + `amddvr64.msi` напрямую с флагом `LAUNCHED_FROM_CIM=1`, полностью обходя блокировку `REV_C7` в `amddvr64.json`.
  - Автоматически синхронизирует пользовательские библиотеки **`atiadlxx.dll` / `amdadlx64.dll`** (и 32-битные `atiadlxy` / `amdadlx32`) из выбранного драйвера — это устраняет тихий краш нового Adrenalin (`0xC0000005`) на старте и работает безопасно даже при запущенном MSI Afterburner / RTSS.
  - Разблокирует DVR/ReLive GUID в реестре (`091577a6-...`, `e8bed19f-...`), чистит битые ключи `CN` и чисто запускает Adrenalin + ReLive (`AMDRSServ` + `amdow`).
- **Нативный Проводник Windows 10/11 по нажатию `Enter`:** больше не нужно копировать и вставлять пути вручную — достаточно нажать `Enter`, и откроется современное окно Проводника (`IFileOpenDialog`) поверх консоли.
- **Полный откат в 1 клик (пункт `[4]`):** теперь восстанавливает не только исходные ветки реестра UMD, но и исходные `atiadlxx` / `amdadlx64` из автоматического бэкапа (`C:\AMD_UMD_Custom\Backup_Sys32_ADL\`).

### Зачем это нужно?
На видеокартах **AMD BC-160** (с распаянным видеовыходом) и **AMD Radeon Pro 5600M** (**Navi 12 / `DEV_7360`**, HBM2) все официальные и модифицированные ядра драйвера AMD новее ветки `22.10` (`31.0.x` / `32.0.x`, WDDM 3.1/3.2) вызывают **белый экран с курсором** при выводе изображения.

> **Подходит и для «слепых» карт (без видеовыхода)!** Утилита отлично работает и на обычных **BC-160 без распаянного видеовыхода** (вывод через встройку / вторую карту): замена DX12, Vulkan и OpenGL на свежий компилятор шейдеров точно так же **повышает FPS** и убирает вылеты в современных играх.

Из-за этого приходится сидеть на стабильном WHQL-ядре **22.10 (`30.0.21030.1003`)** (например, из R.ID / Amernime). Проблема в том, что со старым ядром ставятся устаревшие user-mode библиотеки **DX12 (`amdxc64.dll`)**, **Vulkan (`amdvlk64.dll`)**, **OpenGL (`atio6axx.dll`)** образца 2022–2023 года и не ставится **AMD ReLive** (ревизия `REV_C7` отсутствует в белом списке `amddvr64.json`) — из-за чего:
- вылетают современные игры (новые **Resident Evil**, **Forza**, **TLOU Part II** и др.);
- теряется заметная часть FPS из-за старого компилятора шейдеров;
- отсутствует современный **Adrenalin + нативная запись ReLive** с аппаратным кодированием VCN 2.0.

**AMD UMD Swapper** решает всё это: берёт **user-mode графику (DX12 + Vulkan + OpenGL)** и **свежий Adrenalin UI + ReLive + ADL/ADLX** из **любого свежего официального драйвера AMD Adrenalin** (например, для RX 5700 XT) и аккуратно подключает поверх вашего уже работающего ядра `2210`.

### Что меняется и почему это безопасно
| Компонент | Что делает утилита | Результат |
|---|---|---|
| **Ядро (`amdkmdag.sys`)** | **Не трогается** | Никакого белого экрана, BSOD и ошибки **Код 31** |
| **DX11 / DWM (`amdxx64.dll`)** | **Не трогается** | Рабочий стол Windows 10/11 остаётся 100% стабильным |
| **DirectX 12 (`amdxc64/32.dll` + `amdxcffx64.dll`)** | Обновляется из свежего Adrenalin | Актуальный компилятор шейдеров, **Shader Model 6.8**, **Enhanced Barriers**, заметный прирост FPS |
| **Vulkan (`amdvlk64/32.dll`)** | Обновляется из свежего Adrenalin | **Vulkan 1.4.x** (например `1.4.315` в Adrenalin `26.11.2`) |
| **OpenGL (`atio6axx/atig6pxx`)** | Обновляется парой через ASCII-путь `C:\AMD_UMD_Custom\` | Полный **OpenGL 4.6** без багов с кириллицей в пути |
| **AMD Adrenalin + Native ReLive** | Ставит `ccc-next64.msi` + `amddvr64.msi` (`LAUNCHED_FROM_CIM=1`), синхронизирует `atiadlxx`/`amdadlx64`, включает DVR GUID | Свежий **Adrenalin** с рабочей вкладкой **«Запись и трансляция»** (ReLive) |
| **Test Signing / Secure Boot** | **Не требуется** | Все DLL сохраняют оригинальную цифровую подпись AMD; Secure Boot, BitLocker и античиты работают штатно |

### Пошаговая инструкция (4 простых шага)
1. **Базовый драйвер:** убедитесь, что у вас уже установлен рабочий драйвер с изображением (например, R.ID с ядром `2210` / `30.0.21030.1003`).
2. **Свежий драйвер AMD:** скачайте последний официальный драйвер AMD Adrenalin (например, для **RX 5700 XT** — та же архитектура RDNA 1) и **распакуйте `.exe` архиватором 7-Zip** в любую папку (*сам установщик запускать НЕ нужно!*).
3. **Запуск утилиты:** скачайте и распакуйте `AMD-UMD-Swapper-v1.1.zip`, затем запустите **`AMD_UMD_Swapper.bat`** (сам запросит права Администратора):
   - Выберите **`[1]`** и просто нажмите **`Enter`** — откроется Проводник Windows, выберите распакованную папку свежего драйвера.
   - Утилита скопирует DX12 + Vulkan + OpenGL в `C:\AMD_UMD_Custom\<версия>\` и сразу прогонит живой тест — должно написать `ALL CHECKS PASSED (DX12 + Vulkan + OpenGL OK)!`.
   - Сразу после этого скрипт предложит установить из этой же папки **полный AMD Adrenalin + Native ReLive + ADL/ADLX** — нажмите **`Y`** (или сделайте это отдельно в любое время через **`[6]` → `[1]`**).
4. **Финальный штрих:**
   - Сбросьте кэш шейдеров в Adrenalin (*Игры → Видеокарта → Сбросить кэш шейдеров*), чтобы игры пересобрали шейдеры на новом компиляторе.
   - Если вкладка *«Запись и трансляция»* не появилась сразу — сделайте 1 перезагрузку ПК.
   - *Бонус:* пункт **`[5]`** патчит `MorePowerTool.exe` → `MorePowerTool_BC160.exe`, чтобы MorePowerTool нативно определял `AMD BC-160` без ручных `.reg` файлов.

### Меню утилиты
- `[1]` — Обновить DX12 + Vulkan + OpenGL из любой распакованной папки драйвера AMD *(+ быстрое предложение поставить Adrenalin + ReLive)*
- `[2]` — Переключиться между сохранёнными версиями UMD в `C:\AMD_UMD_Custom\`
- `[3]` — Запустить живую проверку KMD + DX12 + Vulkan + OpenGL
- `[4]` — Вернуть исходные библиотеки драйвера и исходные `ADL/ADLX` (полный откат в 1 клик)
- `[5]` — Пропатчить `MorePowerTool.exe` для нативного определения `AMD BC-160`
- `[6]` — Установить / включить **AMD Adrenalin + Native ReLive (Запись и трансляция)** + синхронизацию `ADL/ADLX`

### 🐧 Linux: Разблокировка DCN и VCN
На Linux драйвер `amdgpu` читает заводскую таблицу **IP Discovery** из VRAM, где на **AMD BC-160** аппаратно помечены как отключённые (`harvest`) два блока: **DCN (`hw_id=271`, видеовыход)** и **VCN (`hw_id=12`, аппаратное декодирование/кодирование видео)**.

Скрипт **[`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py)** автоматически делает всё за 1 запуск:
- дампит IP Discovery из VRAM BC-160 (с бэкапом оригинала в `/var/backups/bc160/`);
- разблокирует **DCN (`271`)** и **VCN (`12`)** в таблицах `IP_DISCOVERY` и `HARVEST_INFO` (с уплотнением списка и пересчётом всех контрольных сумм) → `/lib/firmware/amdgpu/ip_discovery.bin`;
- вшивает `ip_discovery.bin` в **initramfs** (`mkinitcpio` / `initramfs-tools` / `dracut`);
- добавляет параметр ядра **`amdgpu.discovery=2`** в загрузчик (**GRUB2**, **systemd-boot**, **Fedora `grubby`**, **Pop!_OS `kernelstub`**, **Limine**, **rpm-ostree**).

```bash
# Скачать и применить (в 1 команду):
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot

# Проверка после перезагрузки:
sudo python3 bc160_linux_unlock.py --status
vainfo

# Полный откат:
sudo python3 bc160_linux_unlock.py --uninstall
```

### Отказ от ответственности
**Используйте на свой страх и риск.** Утилита изменяет user-mode пути драйвера видеокарты в реестре (`UserModeDriverName`, `VulkanDriverName`, `OpenGLDriverName`, `OpenGLVendorName`), опциональные флаги DVR/ReLive и пользовательские библиотеки `ADL/ADLX`, автоматически сохраняя резервную копию исходных настроек перед внесением изменений. Все бинарные файлы драйверов AMD являются собственностью Advanced Micro Devices, Inc. и **не** распространяются в этом репозитории.

---

## 🇬🇧 English

### ⚡ Want a Ready-to-Use 1-Click All-in-One Driver?
Don't want to download R.ID and official AMD drivers separately? Grab the **ready-made All-in-One package** that **does everything automatically in 1 click**:
- 👉 **[Download BC160-AllInOne-26.11.2-KMD2210.7z (764 MB)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.1.0/BC160-AllInOne-26.11.2-KMD2210.7z)**

> [!IMPORTANT]
> **Strongly recommended before installing!** If you previously had any other AMD drivers installed, **cleanly remove them first using DDU (Display Driver Uninstaller)** and reboot. A clean install prevents driver conflicts and ensures the most stable **WHQL `2210` kernel from R.ID** is used.

- **How to install:** extract the archive → run **`Install_BC160.bat`** → press **`[1]`**.
- **What it does automatically:** installs the stable WHQL `2210` base kernel if missing (works post-DDU with **Secure Boot ON**), upgrades **DX12 (SM 6.8) + Vulkan 1.4.315 + OpenGL 4.6** to `26.11.2`, installs **AMD Software: Adrenalin Edition 26.11.2 + Native ReLive** (bypassing `REV_C7`), syncs `ADL/ADLX`, and runs live verification. Includes 1-click rollback (`[5]`) and `MorePowerTool` patcher (`[6]`).

> Want to swap in **any future AMD driver version** yourself? Download the lightweight script **[AMD-UMD-Swapper-v1.1.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.1.0/AMD-UMD-Swapper-v1.1.zip)** (~24 KB) and follow the guide below.

### 📢 Socials & Updates
- **Author's Telegram Channel:** [@Ex1zeQuat](https://t.me/Ex1zeQuat) — follow for releases, **AMD BC-160** benchmarks, and guides!

### ✨ What's New in v1.1.0
- **Full AMD Software: Adrenalin Edition + Native ReLive (Record & Stream) Support** — All-in-One installer via Option **`[6]` → `[1]`** (also offered right after Option `[1]`):
  - Extracts and force-installs `ccc-next64.msi` + `amddvr64.msi` with `LAUNCHED_FROM_CIM=1`, bypassing AMD's `REV_C7` block in `amddvr64.json`.
  - Automatically syncs matching user-mode **`atiadlxx.dll` / `amdadlx64.dll`** (plus 32-bit `atiadlxy` / `amdadlx32`) from the driver package — fixing the silent `0xC0000005` startup crash on modern Adrenalin UIs, with safe locked-file handling for MSI Afterburner / RTSS.
  - Unlocks ReLive/DVR registry GUIDs (`091577a6-...`, `e8bed19f-...`), cleans corrupted `CN` keys, and cleanly launches Adrenalin + ReLive (`AMDRSServ` + `amdow`).
- **Native Windows 10/11 Explorer Folder Picker on `Enter`:** press `Enter` at any folder/file prompt to open the modern Windows Explorer dialog (`IFileOpenDialog`) right on top of the console (drag-and-drop and manual paste still work too).
- **Complete 1-Click Rollback (Option `[4]`):** now restores both original registry UMD paths and backed-up `atiadlxx` / `amdadlx64` DLLs (`C:\AMD_UMD_Custom\Backup_Sys32_ADL\`).

### Why does this exist?
On **AMD BC-160** (with soldered video output) and **AMD Radeon Pro 5600M** (**Navi 12 / `DEV_7360`**, HBM2), every AMD kernel-mode display driver newer than branch `22.10` (`31.0.x` / `32.0.x`, WDDM 3.1/3.2) triggers a **solid white screen with a movable cursor** on primary display scanout.

> **Also works on headless ("blind") cards without video outputs!** Owners of stock **BC-160 cards without a soldered display output** (rendering via iGPU / secondary GPU passthrough) benefit equally — upgrading DX12, Vulkan, and OpenGL to the latest shader compiler boosts gaming performance and fixes crashes in modern titles.

Users are forced to stay on the stable WHQL **22.10 (`30.0.21030.1003`)** kernel (e.g., via R.ID / Amernime). However, legacy packages leave you stuck on outdated 2022–2023 **DX12 (`amdxc64.dll`)**, **Vulkan (`amdvlk64.dll`)**, and **OpenGL (`atio6axx.dll`)** libraries, and AMD's installer silently skips **ReLive (`amddvr64.msi`)** because `REV_C7` is missing from `amddvr64.json`. This causes:
- Crashes in modern titles (recent **Resident Evil**, **Forza**, **TLOU Part II**, etc.);
- Lower gaming FPS due to an outdated shader compiler;
- Missing modern **Adrenalin UI + Native ReLive hardware recording** despite the GPU's VCN 2.0 encoder being fully functional.

**AMD UMD Swapper** extracts the **user-mode graphics stack (DX12 + Vulkan + OpenGL)** and **full modern Adrenalin UI + Native ReLive + ADL/ADLX** from **any unpacked official AMD Adrenalin driver** (such as RX 5700 XT) and binds them cleanly on top of your already-working `2210` kernel.

### How it works & why it's safe
| Component | Action | Result |
|---|---|---|
| **Kernel (`amdkmdag.sys`)** | **Untouched** | Zero risk of white screen, boot BSOD, or **Code 31** |
| **DX11 / DWM (`amdxx64.dll`)** | **Untouched** | Windows 10/11 desktop composition stays 100% stable |
| **DirectX 12 (`amdxc64/32.dll` + `amdxcffx64.dll`)** | Upgraded from latest Adrenalin | Modern shader compiler, **Shader Model 6.8**, **Enhanced Barriers**, higher FPS |
| **Vulkan (`amdvlk64/32.dll`)** | Upgraded from latest Adrenalin | **Vulkan 1.4.x** (e.g. `1.4.315` from Adrenalin `26.11.2`) |
| **OpenGL (`atio6axx/atig6pxx`)** | Upgraded as a matched pair in ASCII path `C:\AMD_UMD_Custom\` | Full **OpenGL 4.6** without non-ASCII path loader bugs |
| **AMD Adrenalin + Native ReLive** | Installs `ccc-next64.msi` + `amddvr64.msi` (`LAUNCHED_FROM_CIM=1`), syncs `atiadlxx`/`amdadlx64`, unlocks DVR GUIDs | Full modern **Adrenalin UI + Native ReLive (Record & Stream)** on KMD `2210` |
| **Test Signing / Secure Boot** | **Not required** | All DLLs retain original AMD Authenticode signatures; Secure Boot, BitLocker & anti-cheats stay happy |

### Quick Start (4 Simple Steps)
1. **Working Base Driver:** Have a working display driver installed (e.g., R.ID with `2210` / `30.0.21030.1003` kernel).
2. **Latest Official Driver:** Download the latest official AMD Adrenalin driver (e.g., for **RX 5700 XT**, same RDNA 1 generation) and **extract the `.exe` using 7-Zip** into any folder (*do not run the AMD installer!*).
3. **Run the Swapper:** Download & extract `AMD-UMD-Swapper-v1.1.zip`, then launch **`AMD_UMD_Swapper.bat`** (auto-elevates as Administrator):
   - Choose **`[1]`** and press **`Enter`** to browse and select the extracted driver folder in Windows File Explorer.
   - Confirm the built-in live check reports `ALL CHECKS PASSED (DX12 + Vulkan + OpenGL OK)!`.
   - Accept the follow-up prompt (**`Y`**) to also install **full AMD Adrenalin + Native ReLive + ADL/ADLX** from the same folder (or run Option **`[6]` → `[1]`** anytime).
4. **Final Touches:**
   - Reset your AMD Shader Cache (*Gaming → Graphics → Reset Shader Cache*) so games recompile shaders with the new compiler.
   - If *Record & Stream* doesn't appear immediately, reboot once.
   - *Bonus:* Option **`[5]`** patches `MorePowerTool.exe` → `MorePowerTool_BC160.exe` so MorePowerTool natively detects `AMD BC-160` without manual `.reg` hacks.

### Requirements
- Windows 10 / Windows 11 (64-bit)
- Any already-installed working AMD display driver (WDDM 3.0+ recommended)
- No third-party dependencies (pure PowerShell + Windows native APIs; uses built-in CNext `7z.exe` or 7-Zip to unpack `ccc2_install.exe`)

### 🐧 Linux: DCN (Display) & VCN (Video) Unlocker
On Linux, the `amdgpu` kernel driver reads the stock **IP Discovery** table from VRAM, where **AMD BC-160** marks **DCN (`hw_id=271`, display engine)** and **VCN (`hw_id=12`, hardware video decode/encode)** as harvested/disabled.

The standalone script **[`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py)** automates the entire unlock in a single command:
- dumps IP Discovery from BC-160 VRAM (backing up the original to `/var/backups/bc160/`);
- unlocks **DCN (`271`)** and **VCN (`12`)** in both `IP_DISCOVERY` and `HARVEST_INFO` (compacting remaining harvest entries and recalculating all checksums) → `/lib/firmware/amdgpu/ip_discovery.bin`;
- embeds `ip_discovery.bin` into your **initramfs** (`mkinitcpio` / `initramfs-tools` / `dracut`);
- adds **`amdgpu.discovery=2`** to your bootloader (**GRUB2**, **systemd-boot**, **Fedora `grubby`**, **Pop!_OS `kernelstub`**, **Limine**, **rpm-ostree**).

```bash
# Download & unlock in 1 step:
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot

# Verify after reboot:
sudo python3 bc160_linux_unlock.py --status
vainfo

# Full clean rollback:
sudo python3 bc160_linux_unlock.py --uninstall
```

### Disclaimer
Use at your own risk. This tool modifies display adapter user-mode registry pointers (`UserModeDriverName`, `VulkanDriverName`, `OpenGLDriverName`, `OpenGLVendorName`), optional DVR/ReLive flags, and user-mode ADL/ADLX libraries, automatically backing up your original configuration before making any changes. All AMD driver binaries remain property of Advanced Micro Devices, Inc. and are **not** redistributed in this repository.

### License
[MIT License](LICENSE)
