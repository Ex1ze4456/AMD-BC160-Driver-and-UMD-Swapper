# AMD BC-160 Driver & UMD Swapper (Navi 12 / Radeon Pro 5600M)

> **1-Click All-in-One Driver for AMD BC-160 (Windows 10/11 + Linux): WHQL KMD `22.10` (`30.0.x`), Modern DirectX 12 SM 6.8, Vulkan 1.4.315, OpenGL 4.6, Native FSR 4.0.2 RDNA1 (~1.83 ms, No OptiScaler!), Native Anti-Lag 2, FSR Frame Generation, Adrenalin 26.11.2 + Native ReLive — with Secure Boot ON and NO Test Signing.**

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)

[🇷🇺 Русский](#-русский) | [🇬🇧 English](#-english) | [🐧 Linux (DCN + VCN)](#-linux-разблокировка-dcn-и-vcn) | [📢 Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat)

---

## 🇷🇺 Русский

### ⚡ Выберите готовый 1-клик All-in-One драйвер (`v1.2.0`)
Не нужно вручную скачивать R.ID, распаковывать Adrenalin и собирать драйвер по кускам — выберите подходящий готовый пакет:

| Пакет | Что внутри | Кому подходит | Ссылка |
|---|---|---|---|
| **🚀 All-in-One + Native FSR 4 RDNA1** *(Рекомендуется)* | KMD `2210 WHQL` + DX12/Vlk/OGL `26.11.2` + Adrenalin & ReLive + **встроенный нативный `FSR 4.0.2 RDNA1` (~1.83 мс, БЕЗ OptiScaler!) + Anti-Lag 2 + FSR FrameGen** + **переключатель в трее (`BC160_FSR4_Tray.exe`: 🟢 FSR 4 / 🔴 Античит)** | Для **сингл-игр и универсального ПК** (переключение в чистый сток для античитов в 1 клик прямо из трея!) | 👉 **[Скачать BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z)** |
| **🛡️ All-in-One Standard (Anti-Cheat Clean)** | KMD `2210 WHQL` + DX12/Vlk/OGL `26.11.2` + Adrenalin & ReLive + MS-Cross Hybrid + MPT Patcher. **100% оригинальные подписанные DLL AMD без патчей FSR 4.** | Для тех, кто играет **преимущественно в онлайн с жёсткими античитами** (PUBG, Fortnite DX12, Valorant, FACEIT, Apex, CoD) и не хочет возиться с переключателем | 👉 **[Скачать BC160-AllInOne-26.11.2-KMD2210.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210.7z)** |
| **🧰 AMD UMD Swapper (Портативный скрипт)** | Лёгкий скрипт (~24 КБ), чтобы **самостоятельно подставлять любые будущие версии** драйверов AMD поверх вашего ядра `2210` | Для продвинутых пользователей | 👉 **[Скачать AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/AMD-UMD-Swapper-v1.2.zip)** |

> [!IMPORTANT]
> **Настоятельная рекомендация перед установкой!** Если до этого стояли другие драйверы AMD — **полностью удалите их через утилиту DDU (Display Driver Uninstaller)** и перезагрузите ПК. Это исключит конфликты и позволит чисто поставить стабильное **WHQL-ядро `2210`** (работает с **Secure Boot ON**!).

### ✨ Что нового в `v1.2.0`
- **🚀 Нативный `FSR 4.0.2 RDNA1` (~1.83 мс в 1080p Quality) БЕЗ OptiScaler!** *(в пакете `FSR4-RDNA1`)*
  - Оптимизированный под **RDNA 1 / Navi 12 (`gfx1011`, нативный `DP4a v_dot4_i32_i8`, `cs_6_6`)** порт FSR 4.0.2 INT8 встроен прямо в драйверный мост `amdxcffx64.dll` (~в 2 раза быстрее тяжёлого стокового `4.1.2 Navi2`!).
  - В DX12-играх с FSR 3.1 / FSR 4 (Ghost of Tsushima, Cyberpunk 2077, Spider-Man, Horizon, TLOU и др.) прямо в меню игры автоматически появляется **`FSR 4.0.2 RDNA1 *`**, нативный **AMD Radeon Anti-Lag 2** и **Генерация кадров FSR** — **без копирования OptiScaler в каждую игру**!
- **🟢/🔴 Удобный переключатель в системном трее (`BC160_FSR4_Tray.exe`, 18 КБ):**
  - **🟢 Зелёная иконка (`F4`)** — включён **FSR 4.0.2 RDNA1 (~1.83 мс)** *(или стоковый `FSR 4.1.2 INT8 Full`)* для сингл-игр.
  - **🔴 Красная иконка (`AC`)** — **100% оригинальные подписанные AMD DLL** (`Valid` подпись + оригинал в `DriverStore`) для онлайн-игр с жёсткими античитами (**PUBG, Fortnite DX12, EAC, BattlEye, Vanguard, FACEIT**).
  - **ПКМ по иконке** — выбор режима + галочка автозапуска с Windows (через Планировщик задач, **без окна UAC**!). **Двойной клик ЛКМ** — мгновенное переключение туда-обратно!
- **🧩 Идеальная поддержка связок `AMD Ryzen APU (5600G / 5700G / 4600G / 7000) + BC-160`:**
  - Раздельные WHQL-подписанные INF на одном ядре `2210`: на **BC-160** всегда ставится игровой профиль **`AMD Radeon Pro 5600M`** (`u0412789.inf`, `DisableWorkstation=1`, рабочий **MSI Afterburner** и **MorePowerTool**), а на встройку Ryzen — отдельный **`u0412789_flexapu_2210.inf`**.
  - Автоматически отключается `ULPS` на слепой BC-160 (исправляет нули/заблокированные ползунки в MSI Afterburner в гибридных связках).
  - Обновлённый патчер `MorePowerTool` (`[6]`): ловит **`AMD BC-160` + `Pro 5600M` + `Pro v540`** + фикс бага `AdapterString → DriverDesc`.
- **🐧 Автоматический Linux-анлокер DCN + VCN:** [`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py) (см. ниже).

### 📢 Соцсети и обновления
- **Telegram-канал автора:** [@Ex1zeQuat](https://t.me/Ex1zeQuat) — следите за новыми версиями, тестами на **AMD BC-160** и гайдами!

---

### 📋 Пошаговая инструкция — All-in-One драйвер (3 шага)
1. *(Рекомендуется)* Удалите старые драйверы AMD через **DDU** и перезагрузите ПК.
2. Распакуйте скачанный `.7z` архив в любую папку и запустите **`Install_BC160.bat`** (сам запросит права Администратора).
3. Нажмите **`[1]`** и `Enter`:
   - Установщик сам поставит публичные сертификаты R.ID и стабильное WHQL-ядро `2210` (`Pro 5600M` на BC-160 + `FlexAPU` на встройку Ryzen при наличии);
   - Включит **MS-Cross Hybrid Mode** (для «слепых» карт и вывода через встройку, сохраняя прямой видеовыход) и отключит **ULPS**;
   - Подключит **DX12 (SM 6.8) + Vulkan 1.4.315 + OpenGL 4.6** из `26.11.2`;
   - *(В версии `FSR4-RDNA1`)* активирует нативный **FSR 4.0.2 RDNA1 (`~1.83 мс`)** и установит/запустит иконку-переключатель в трее **`BC160_FSR4_Tray.exe`**;
   - Установит **AMD Software: Adrenalin Edition 26.11.2 + нативный ReLive** (в обход `REV_C7`) + синхронизирует `ADL/ADLX` и прогонит живую проверку.
4. Перезагрузите ПК один раз и сбросьте кэш шейдеров в Adrenalin (*Игры → Видеокарта → Сбросить кэш шейдеров*).

#### Как пользоваться переключателем FSR 4 / Античиты (версия `FSR4-RDNA1`)
- Заходите в **сингл-игру** с FSR 3.1 / FSR 4 (Ghost of Tsushima, Cyberpunk 2077, Spider-Man и т.д.) → убедитесь, что в трее горит **🟢 зелёная иконка `F4`** → в настройках игры просто выберите **FSR 4.0.2 RDNA1*** (или **FSR 3.1**) — всё работает нативно без OptiScaler!
- Идёте в **онлайн с жёстким античитом** (PUBG, Fortnite DX12, Valorant, Apex, EAC, BattlEye) → кликните **ПКМ по иконке в трее** → выберите **`Stock Signed AMD`** (или двойной клик ЛКМ, иконка станет **🔴 красной `AC`**). Перезагрузка ПК не нужна — просто запускайте игру!
- Также в корне папки есть консольный дублёр **`Toggle_FSR4.bat`** и пункт **`[8]`** в установщике.

---

### Зачем это нужно и что меняется
На **AMD BC-160** (с распаянным видеовыходом) и **AMD Radeon Pro 5600M** (**Navi 12 / `DEV_7360`**, 8 ГБ HBM2) все ядра драйвера AMD новее ветки `22.10` (`31.0.x` / `32.0.x`) вызывают **белый экран с курсором**. При этом старое ядро `22.10` оставляет устаревшие DX12/Vulkan/OpenGL 2022–2023 года и не ставит ReLive (`REV_C7` отсутствует в `amddvr64.json`).

> **Подходит и для «слепых» карт (без видеовыхода)!** Утилита и All-in-One драйвер включают **MS-Cross Hybrid Mode** и отлично работают с выводом через встройку Intel / AMD Ryzen APU.

| Компонент | Что делает драйвер | Результат |
|---|---|---|
| **Ядро (`amdkmdag.sys`)** | Стабильное WHQL `2210` (`30.0.21030.1003`) | 0 белых экранов, 0 Код 31, **Secure Boot ON** |
| **DX11 / DWM (`amdxx64.dll`)** | Оригинальное от `2210` | Рабочий стол Windows 10/11 100% стабилен |
| **DirectX 12 (`amdxc64/32`)** | Обновляется до `26.11.2` (`8.18.10.0500`) | **Shader Model 6.8**, **Enhanced Barriers**, **Native Anti-Lag 2** |
| **Native FSR 4 (`FSR4-RDNA1`)** | Драйверный мост + порт RDNA 1 `4.0.2` (`~1.83 мс`) + трей-свитчер | **FSR 4.0.2 RDNA1*** прямо в меню игр без OptiScaler + 1-клик откат для античитов |
| **Vulkan (`amdvlk64/32`)** | Обновляется до `26.11.2` | **Vulkan 1.4.315** (`2.0.353`) |
| **OpenGL (`atio6axx/atig6pxx`)** | Обновляется парой через ASCII-путь `C:\AMD_UMD_Custom\` | Полный **OpenGL 4.6** без багов кириллицы |
| **Adrenalin + Native ReLive** | `ccc-next64.msi` + `amddvr64.msi` (`LAUNCHED_FROM_CIM=1`) + `ADL/ADLX` | Современный Adrenalin `26.11.2` + нативная запись VCN 2.0 |

*(Примечание: в окне Adrenalin → «Сведения о ПО и драйвере» могут отображаться косметические цифры Vulkan/OpenGL от базовых файлов в `DriverStore`, но реальные игры и GPU-Z гарантированно используют свежий стек `26.11.2` из `C:\AMD_UMD_Custom\26.11.2\`.)*

### Инструкция для портативного `AMD-UMD-Swapper` (свой любой будущий драйвер)
1. Скачайте последний официальный драйвер AMD Adrenalin (например, для **RX 5700 XT**) и **распакуйте `.exe` через 7-Zip** в любую папку (*сам установщик не запускайте!*).
2. Запустите **`AMD_UMD_Swapper.bat`** → выберите **`[1]`** → нажмите **`Enter`** и укажите распакованную папку.
3. После проверки согласитесь (`Y`) на установку свежего **Adrenalin + ReLive + ADL/ADLX** (или пункт **`[6]` → `[1]`**).
4. Пункт **`[4]`** — полный откат в 1 клик; пункт **`[5]`** — патчер `MorePowerTool.exe`; пункт **`[7]`** — MS-Cross Hybrid.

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
**Используйте на свой страх и риск.** Все бинарные компоненты драйверов AMD принадлежат Advanced Micro Devices, Inc. В версии `FSR4-RDNA1` перед запуском онлайн-игр с ядерными античитами (EAC, BattlEye, Vanguard, FACEIT, Ricochet) переключайте иконку в трее в режим **🔴 `Stock Signed AMD`**.

---

## 🇬🇧 English

### ⚡ Choose Your Ready-to-Use 1-Click All-in-One Driver (`v1.2.0`)
No need to download R.ID and official AMD packages separately — pick the edition that fits your setup:

| Edition | What's Included | Best For | Download |
|---|---|---|---|
| **🚀 All-in-One + Native FSR 4 RDNA1** *(Recommended)* | KMD `2210 WHQL` + DX12/Vlk/OGL `26.11.2` + Adrenalin & ReLive + **built-in Native `FSR 4.0.2 RDNA1` (~1.83 ms, NO OptiScaler!) + Native Anti-Lag 2 + FSR FrameGen** + **System Tray Switcher (`BC160_FSR4_Tray.exe`: 🟢 FSR 4 / 🔴 Anti-Cheat)** | **Singleplayer & all-around gaming** (1-click instant switch to 100% signed AMD stock right from your tray for online games!) | 👉 **[Download BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z)** |
| **🛡️ All-in-One Standard (Anti-Cheat Clean)** | KMD `2210 WHQL` + DX12/Vlk/OGL `26.11.2` + Adrenalin & ReLive + MS-Cross Hybrid + MPT Patcher. **100% unmodified AMD-signed DLLs (no FSR 4 patches).** | Users playing **mostly competitive online games with strict anti-cheats** (PUBG, Fortnite DX12, Valorant, FACEIT, Apex, CoD) | 👉 **[Download BC160-AllInOne-26.11.2-KMD2210.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210.7z)** |
| **🧰 AMD UMD Swapper (Portable Script)** | Lightweight script (~24 KB) to **swap in any future AMD Adrenalin UMD** yourself on top of your working `2210` kernel | Advanced users | 👉 **[Download AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/AMD-UMD-Swapper-v1.2.zip)** |

> [!IMPORTANT]
> **Strongly recommended before installing!** If you previously had any other AMD drivers installed, **cleanly remove them first using DDU (Display Driver Uninstaller)** and reboot. Both packages work with **Secure Boot ON** (no Test Signing required).

### ✨ What's New in `v1.2.0`
- **🚀 Native `FSR 4.0.2 RDNA1` (~1.83 ms @ 1080p Quality) WITHOUT OptiScaler!** *(in `FSR4-RDNA1` edition)*
  - Custom RDNA 1 (`gfx1011`, native `DP4a v_dot4_i32_i8`, `cs_6_6`) optimized FSR 4.0.2 INT8 upscaler integrated directly via a lightweight `amdxcffx64.dll` driver bridge (~2× faster than stock `4.1.2 Navi2`!).
  - In DX12 games with native FSR 3.1 / FSR 4 (Ghost of Tsushima, Cyberpunk 2077, Spider-Man, Horizon, TLOU, etc.), **`FSR 4.0.2 RDNA1 *`**, **Native AMD Radeon Anti-Lag 2**, and **FSR Frame Generation** appear right in the in-game menu — no per-game OptiScaler files needed!
- **🟢/🔴 Lightweight System Tray Switcher (`BC160_FSR4_Tray.exe`, 18 KB):**
  - **🟢 Green (`F4`)** — Native **FSR 4.0.2 RDNA1 (~1.83 ms)** *(or stock `FSR 4.1.2 INT8 Full`)* active for singleplayer games.
  - **🔴 Red (`AC`)** — **100% Stock Signed AMD DLLs** (`Valid` signature + stock `DriverStore`) for anti-cheat online games (**PUBG, Fortnite DX12, EAC, BattlEye, Vanguard, FACEIT**).
  - **Right-click** to pick mode or toggle UAC-free Windows autostart; **double-click** to toggle instantly without rebooting!
- **🧩 Seamless `AMD Ryzen APU (5600G / 5700G / 4600G / 7000) + BC-160` Support:**
  - Uses separate WHQL-signed INFs sharing KMD `2210`: **`u0412789.inf`** binds BC-160 as gaming **`AMD Radeon Pro 5600M`** (`DisableWorkstation=1`, unlocking MSI Afterburner & MorePowerTool), while **`u0412789_flexapu_2210.inf`** cleanly drives your Ryzen iGPU.
  - Auto-disables `ULPS` on BC-160 so MSI Afterburner sliders never lock out in hybrid setups; upgraded `MorePowerTool` patcher detects **`BC-160` + `Pro 5600M` + `Pro v540`** with `AdapterString → DriverDesc` fallback fix.
- **🐧 Automated Linux DCN + VCN Unlocker:** [`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py).

### 📢 Socials & Updates
- **Author's Telegram Channel:** [@Ex1zeQuat](https://t.me/Ex1zeQuat) — follow for releases, **AMD BC-160** benchmarks, and guides!

### 📋 Quick Start — All-in-One Driver (3 Steps)
1. *(Recommended)* Run **DDU** to remove old AMD drivers and reboot.
2. Extract the `.7z` archive and run **`Install_BC160.bat`** → press **`[1]`**.
3. Reboot once after installation and reset Shader Cache in Adrenalin (*Gaming → Graphics → Reset Shader Cache*).
4. *(FSR4-RDNA1 edition)* Use the **🟢/🔴 tray icon (`BC160_FSR4_Tray.exe`)** or **`Toggle_FSR4.bat`** to switch to **🔴 `Stock Signed AMD`** before launching DX12 multiplayer games with strict anti-cheats (no reboot required!).

### 🐧 Linux: DCN (Display) & VCN (Video) Unlocker
On Linux, the `amdgpu` kernel driver reads the stock **IP Discovery** table from VRAM, where **AMD BC-160** marks **DCN (`hw_id=271`, display engine)** and **VCN (`hw_id=12`, hardware video decode/encode)** as harvested/disabled.

The standalone script **[`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py)** automates the entire unlock in a single command (VRAM dump + backup, `IP_DISCOVERY` & compacted `HARVEST_INFO` patch + checksums → `/lib/firmware/amdgpu/ip_discovery.bin`, `initramfs` embedding for `mkinitcpio`/`initramfs-tools`/`dracut`, and `amdgpu.discovery=2` bootloader setup for GRUB2/systemd-boot/grubby/kernelstub/Limine/rpm-ostree):

```bash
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
Use at your own risk. All AMD driver binaries remain property of Advanced Micro Devices, Inc. In the `FSR4-RDNA1` edition, always switch the tray icon to **🔴 `Stock Signed AMD`** before launching multiplayer games with kernel anti-cheats (EAC, BattlEye, Vanguard, FACEIT, Ricochet).

### License
[MIT License](LICENSE)
