<!-- v1.3.0-beta-banner -->
> [!NOTE]
> **Новая бета [`v1.3.0-beta`](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/tag/v1.3.0-beta) (Dual-KMD `2210` + `2319` для слепых карт на AM5):**
> - Единый архив с автоопределением AM5 iGPU (ставит `KMD 2319 WDDM 3.2 BETA` + `FlexAPU 2319` для слепых BC-160 и `KMD 2210` для Mini-DP / AM4 / Intel).
> - Принудительная привязка `AMD Radeon Pro 5600M` через SetupAPI (без `Pro v540` / `v520` и без правки INF).
> - Фикс пустой вкладки **Производительность → Настройка (Tuning)** в обычном Adrenalin `26.11.2` через локальный `CNext OD8 Bridge` (`System32` остаётся 100% подписанным AMD).
> - Разблокировка записи ReLive (`Edition=Adrenalin`), поддержка VR (`WVR64.msi`, `Khronos\Vulkan\Drivers`, снятие лимита 1080p), авто-лог + авто-диагностика на Рабочий стол, а в спец-сборке — нативный **FSR 4.0.2 RDNA1**.
<!-- /v1.3.0-beta-banner -->

# AMD BC-160 Driver & UMD Swapper

Готовые драйверы в 1 клик для **AMD BC-160** (и Radeon Pro 5600M) под Windows 10/11 и Linux. Работает со всеми современными играми (DX12, Vulkan 1.4, OpenGL 4.6), **Adrenalin 26.11.2 + запись ReLive**, **Secure Boot ON** и опциональным **FSR 4 без OptiScaler**.

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)

[Русский](#русский) | [English](#english) | [Linux](#linux-разблокировка-видеовыхода-и-кодеков) | [Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat)

---

## Русский

### Что скачать

1. **[BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z)** — **основная версия (выбирают почти все)**
   - Ставит весь драйвер целиком + **встроенный быстрый FSR 4** (в играх с FSR 3.1 / FSR 4 он сам появляется в меню настроек без OptiScaler), **Anti-Lag 2** и **генерацию кадров**.
   - Добавляет в трей (рядом с часами) удобный переключатель:
     - **Зелёная иконка** — FSR 4 включён (для одиночных игр).
     - **Красная иконка** — чистый оригинал AMD (для онлайн-игр с античитами: PUBG, Fortnite, Valorant, Apex и т.д.).
     - Переключается правой кнопкой мыши или двойным кликом за секунду, перезагружать ПК не нужно.

2. **[BC160-AllInOne-26.11.2-KMD2210.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/BC160-AllInOne-26.11.2-KMD2210.7z)** — **обычная версия (без FSR 4)**
   - Всё то же самое, но без патчей FSR 4 и переключателя. Удобно, если вы играете в основном в онлайн-игры с античитами и не хотите ничего переключать.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/AMD-UMD-Swapper-v1.2.zip)** — **отдельный скрипт** (~24 КБ)
   - Для тех, кто хочет самостоятельно подкидывать любые будущие версии драйверов AMD поверх уже установленного драйвера.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **готовый OptiScaler с быстрым FSR 4 для RDNA 1**
   - Для одиночных игр, в которых нет нативного FSR 3.1 / FSR 4, но есть DLSS, XeSS или FSR 2.
   - Уже преднастроен (`Fsr4ForceEnableInt8=1`) и содержит оптимизированную версию FSR 4 для BC-160 / RDNA 1: распакуйте в папку с `.exe` игры и запустите `setup_windows.bat`.

### Как установить

> [!IMPORTANT]
> Если раньше стояли другие драйверы AMD, сначала удалите их через **DDU (Display Driver Uninstaller)** и перезагрузите ПК.

1. Распакуйте скачанный архив в любую папку.
2. Запустите **`Install_BC160.bat`** (запросит права администратора) и выберите язык интерфейса (**Русский** или **English**).
3. Нажмите **`1`** и `Enter` — всё установится автоматически.
4. Перезагрузите ПК один раз и сбросьте кэш шейдеров в Adrenalin (*Игры → Видеокарта → Сбросить кэш шейдеров*).

### Как это работает (коротко)
- На BC-160 свежие драйверы AMD целиком не работают (дают белый экран), поэтому в сборке стабильная основа сочетается со свежей графикой от **Adrenalin 26.11.2** — новые игры не вылетают и выдают нормальный FPS.
- Подходит для карт **с распаянным видеовыходом** и **без видеовыхода («слепых»)**, в том числе в связке со встройкой **Intel**, картой **NVIDIA** (Kepler+), **AMD Ryzen AM4 Vega** (2000G–5000G), **Ryzen 6000 (`6800H`, `RX 680` и др.)**, а в **[`v1.3.0-beta`](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/tag/v1.3.0-beta)** — и со встройками **AMD AM5 `7000 / 8000G / 9000` и `7040 / 8040 / AI 300`** (ядро `KMD 2319 WDDM 3.2 BETA`).
- **Secure Boot** отключать не нужно.
- Работают **Adrenalin 26.11.2**, **запись ReLive**, **управление вентиляторами (Adrenalin / FanControl)**, **MSI Afterburner** и встроенный патчер **MorePowerTool** (пункт `[6]` в меню).
- **Встроенная диагностика ПК в `.txt`** (пункт `[9]` в FSR4-версии / `[8]` в обычной) — в один клик собирает версию Windows, драйверы KMD/UMD, PCIe/BAR, конфликты и логи Windows в текстовый отчёт, который удобно отправить в чат или нейросети при проблемах.
- В любой момент можно откатиться назад в 1 клик (пункт `[5]`).

### Совместимость встроек и «затычек» (для слепой BC-160 на Windows)

Если у вашей BC-160 **нет распаянного Mini-DP**, картинка выводится через встройку процессора или вторую видеокарту. Перед сборкой проверьте таблицу ниже:

| Встройка / вторая карта | Статус (Windows 10/11) | Комментарий |
|---|---|---|
| **Intel iGPU (4-е пок. Haswell+ / лучше 6-е пок. Skylake+)** | Отлично | HD 4600, HD 530, UHD 630/730/770, Iris Xe. Отдельный драйвер Intel — ноль конфликтов с AMD, DX11/DX12/Vulkan работают штатно. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | Отлично | **`GT 1030`** — лучший недорогой вариант (HDMI 2.0, WDDM 3.x). Также `GTX 650 / 750 / 750 Ti / 1050`, `GT 710` *(строго GK208 Kepler)*, `GT 730` *(строго GDDR5 Kepler)* на драйвере 470+. |
| **AMD Ryzen AM4 / Mobile Vega (2000G–5000G)** | Работает | `2200G / 3200G / 4600G / 5600G / 5700G` и др. Есть в ядре KMD 2210 — при установке нажмите **`Y`** на запрос `FlexAPU`. |
| **AMD Ryzen 6000 / 7020 (`Rembrandt` RDNA2 `6800H`, `RX 680` / `Mendocino`)** | Работает | `DEV_1681` / `164D` / `1506` полноценно есть в `amdkmdag_2210.sys` (DCN 3.1.5, SMU 13.0.1). При установке нажмите **`Y`** на запрос `FlexAPU`. |
| **AMD Ryzen AM5 `7000` (`Raphael` `164E`: `7600X / 7700 / 7950X`, `RX 660`)** | **BETA в `v1.3.0-beta` (`KMD 2319`)** | В **[`v1.3.0-beta`](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/tag/v1.3.0-beta)** установщик автоматически выбирает свежее ядро `amdkmdag_2319.sys` (`WDDM 3.2`, нативная поддержка `164E` / `DCN 3.1.5`) + `FlexAPU 2319` + `MS-Cross Hybrid` (**только для слепой BC-160**). В `v1.2.4` (`KMD 2210`) — нестабильно на Win 11. *Если у вас BC-160 с **Mini-DP** на AM5 — используйте `KMD 2210` и отключите встройку в BIOS (`KMD 2319` на Mini-DP даёт белый экран).* |
| **AMD AM5 `8000G / 9000` и `7040 / 8040 / AI 300` (`15BF/15C8/1900/13C0/150E`)** | **BETA в `v1.3.0-beta` (`KMD 2319`)** | В **[`v1.3.0-beta`](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/tag/v1.3.0-beta)** установщик автоматически ставит `amdkmdag_2319.sys` (`WDDM 3.2`, в бинарнике есть `15BF`/`15C8`/`1900`/`13C0`/`150E`, `DCN 3.1.4` / `3.5`) + `FlexAPU 2319` (**только для слепой BC-160**). В `v1.2.4` (`KMD 2210`) этих ID в ядре нет. *Для BC-160 с **Mini-DP** на AM5 используйте `KMD 2210` и отключите встройку в BIOS.* |
| **NVIDIA Fermi (драйвер 391.35)** | Не подходит | `GT 610 / 620 / 630 (Fermi) / GT 730 DDR3 (GF108) / GTX 400–500`. Нет нормального DX12/Vulkan passthrough — современные игры вылетают при запуске (работает только старый DX9/DX11). |
| **AMD TeraScale (`HD 5000 / HD 6000`)** | Не подходит | `HD 6570` и др. — старый драйвер без DX12/Vulkan и прямой конфликт системных файлов AMD с BC-160. |

*Подробное техническое описание лежит в `README.txt` внутри архива драйвера.*

### Linux: разблокировка видеовыхода и кодеков
На Linux у BC-160 по умолчанию заблокированы видеовыход (DCN) и аппаратное видео (VCN). Скрипт **[`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py)** автоматически разблокирует их, обновляет `initramfs` и прописывает запуск в загрузчик:

```bash
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot
```
Проверка после перезагрузки: `sudo python3 bc160_linux_unlock.py --status`. Полный откат: `--uninstall`.

### Контакты
- **Telegram-канал автора:** [@Ex1zeQuat](https://t.me/Ex1zeQuat) — обновления, тесты и гайды по BC-160.
- *Используйте на свой страх и риск. Все компоненты драйвера AMD принадлежат Advanced Micro Devices, Inc.*

---

## English

### Which file to download

1. **[BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z)** — **Main edition (recommended for most users)**
   - Full 1-click driver + **built-in fast FSR 4** (appears natively in games with FSR 3.1 / FSR 4 without OptiScaler), **Anti-Lag 2**, and **FSR Frame Generation**.
   - Adds a small tray icon next to the clock:
     - **Green icon** — FSR 4 ON (for singleplayer games).
     - **Red icon** — 100% stock signed AMD files (for multiplayer games with anti-cheats like PUBG, Fortnite, Valorant, Apex).
     - Right-click or double-click to switch instantly without rebooting.

2. **[BC160-AllInOne-26.11.2-KMD2210.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/BC160-AllInOne-26.11.2-KMD2210.7z)** — **Standard edition (no FSR 4)**
   - Same full driver with 100% unmodified AMD-signed files and no switcher. Best if you mostly play competitive multiplayer games with strict anti-cheats.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/AMD-UMD-Swapper-v1.2.zip)** — **Standalone script** (~24 KB)
   - For advanced users who want to manually swap in any future AMD driver release.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.4/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **Pre-configured OptiScaler with fast RDNA 1 FSR 4**
   - For singleplayer games without native FSR 3.1 / FSR 4 that support DLSS, XeSS, or FSR 2.
   - Pre-configured (`Fsr4ForceEnableInt8=1`) with the optimized BC-160 / RDNA 1 DLL: extract into the game's `.exe` folder and run `setup_windows.bat`.

### How to install

> [!IMPORTANT]
> If you previously had AMD drivers installed, remove them cleanly with **DDU (Display Driver Uninstaller)** and reboot first.

1. Extract the archive to any folder.
2. Run **`Install_BC160.bat`** (will request Administrator rights) and choose your UI language (**Russian** or **English**).
3. Press **`1`** and `Enter` — everything installs automatically.
4. Reboot once and reset Shader Cache in Adrenalin (*Gaming → Graphics → Reset Shader Cache*).

### Key features
- Works on both **display-modded** and **headless ("blind") BC-160** cards, including **Intel iGPU**, **NVIDIA Kepler+**, **AMD Ryzen AM4 Vega** (2000G–5000G), **Ryzen 6000 (`6800H`, `RX 680`, etc.)**, and — in **[`v1.3.0-beta`](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/tag/v1.3.0-beta)** — **AMD AM5 `7000 / 8000G / 9000` & `7040 / 8040 / AI 300`** hybrid setups (`KMD 2319 WDDM 3.2 BETA`).
- Works with **Secure Boot ON** (no Test Signing required).
- Includes **DX12, Vulkan 1.4, OpenGL 4.6, Adrenalin 26.11.2, Native ReLive recording, FanControl / Adrenalin fan tuning, MSI Afterburner support, MorePowerTool patcher (`[6]`)**, **RU/EN startup language selector (`[L]`)**, **built-in PC Diagnostics collector (`[9]` in FSR4 / `[8]` in Standard -> `.txt` for AI/support)**, and **1-click rollback (`[5]`)**.
- Full technical details are included in `README.txt` inside the driver archive.

### iGPU & Secondary GPU Compatibility (Headless BC-160 on Windows)

| Display iGPU / Secondary GPU | Windows 10/11 Status | Notes |
|---|---|---|
| **Intel iGPU (4th gen Haswell+ / ideal 6th gen Skylake+)** | Best | HD 4600, HD 530, UHD 630/730/770, Iris Xe. Separate Intel driver, zero AMD conflict, full DX11/DX12/Vulkan passthrough. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | Best | **`GT 1030`** is the top budget pick. Also `GTX 650 / 750 / 750 Ti / 1050`, `GT 710` *(GK208 Kepler only)*, `GT 730` *(GDDR5 Kepler only)* on driver 470+. |
| **AMD Ryzen AM4 / Mobile Vega (2000G–5000G)** | Supported | `2200G / 3200G / 4600G / 5600G / 5700G`, etc. Press **`Y`** on the `FlexAPU` prompt during install. |
| **AMD Ryzen 6000 / 7020 (`Rembrandt` RDNA2 `6800H`, `RX 680` / `Mendocino`)** | Supported | `DEV_1681` / `164D` / `1506` are natively present in `amdkmdag_2210.sys` (DCN 3.1.5, SMU 13.0.1). Press **`Y`** on the `FlexAPU` prompt. |
| **AMD Ryzen AM5 `7000` (`Raphael` `164E`: `7600X / 7700 / 7950X`, `RX 660`)** | **BETA in `v1.3.0-beta` (`KMD 2319`)** | **[`v1.3.0-beta`](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/tag/v1.3.0-beta)** auto-selects `amdkmdag_2319.sys` (`WDDM 3.2`, native `164E` / `DCN 3.1.5`) + `FlexAPU 2319` + `MS-Cross Hybrid` (**headless BC-160 only**). Unstable on Win 11 in `v1.2.4` (`KMD 2210`). *For **Mini-DP** BC-160 on AM5, use `KMD 2210` and disable iGPU in BIOS (`KMD 2319` causes a white screen on Mini-DP).* |
| **AMD AM5 `8000G / 9000` & `7040 / 8040 / AI 300` (`15BF/15C8/1900/13C0/150E`)** | **BETA in `v1.3.0-beta` (`KMD 2319`)** | **[`v1.3.0-beta`](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/tag/v1.3.0-beta)** auto-selects `amdkmdag_2319.sys` (`WDDM 3.2`, native `15BF`/`15C8`/`1900`/`13C0`/`150E` & `DCN 3.1.4` / `3.5`) + `FlexAPU 2319` (**headless BC-160 only**). Not present in `v1.2.4` (`KMD 2210`). *For **Mini-DP** BC-160 on AM5, use `KMD 2210` and disable iGPU in BIOS.* |
| **NVIDIA Fermi (legacy 391.35 driver)** | Incompatible | `GT 610 / 620 / 630 (Fermi) / GT 730 DDR3 (GF108) / GTX 400–500` lack modern DX12/Vulkan swapchain passthrough (modern games crash on launch). |
| **AMD TeraScale (`HD 5000 / HD 6000`)** | Incompatible | `HD 6570`, etc. — legacy WDDM 1.x driver, no DX12/Vulkan, conflicts with AMD system DLLs. |

### Linux: Unlock Display & Video Codec
Unlock disabled DCN (display) and VCN (hardware video) on Linux in one command (handles VRAM patch, initramfs, and bootloader automatically):

```bash
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot
```
Check status: `sudo python3 bc160_linux_unlock.py --status`. Full rollback: `--uninstall`.

### Links & License
- **Author's Telegram:** [@Ex1zeQuat](https://t.me/Ex1zeQuat)
- Use at your own risk. All AMD driver binaries belong to Advanced Micro Devices, Inc. [MIT License](LICENSE)
