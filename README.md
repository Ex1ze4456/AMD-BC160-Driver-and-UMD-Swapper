# AMD BC-160 Driver & UMD Swapper

Готовые драйверы в 1 клик для **AMD BC-160** (и Radeon Pro 5600M) под Windows 10/11 и Linux. Работает со всеми современными играми (DX12, Vulkan 1.4, OpenGL 4.6), **Adrenalin 26.11.2 + Tuning из коробки (без MorePowerTool) + запись ReLive + VR**, **Secure Boot ON** и опциональным **FSR 4.0.2 RDNA1 без OptiScaler**.

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)

[Русский](#русский) | [English](#english) | [Linux](#linux-разблокировка-видеовыхода-и-кодеков) | [Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat)

---

## Русский

### Что скачать (`v1.3.1` — Adrenalin 26.11.2 / Dual-KMD `2210` + `2319 AM5 BETA`)

1. **[BC160-AllInOne-26.11.2-DualKMD-2210-2319-FSR4-RDNA1-v1.3.1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/BC160-AllInOne-26.11.2-DualKMD-2210-2319-FSR4-RDNA1-v1.3.1.7z)** — **основная версия (выбирают почти все)**
   - Единый пакет с двумя подписанными ядрами WHQL (**KMD `2210`** для Mini-DP / AM4 / Intel / NVIDIA + **KMD `2319` WDDM 3.2 BETA** для «слепых» BC-160 на AM5).
   - Ползунки **Производительность → Настройка (Tuning)** в обычном Adrenalin `26.11.2` работают **сразу после установки без MorePowerTool** (встроен безопасный SPPT `1800 МГц / 750–1100 мВ / 190 Вт` + `CNext OD8 Bridge` + автоперезапуск карты).
   - Встроенный быстрый **FSR 4.0.2 RDNA1** (без OptiScaler), **Anti-Lag 2** и **генерация кадров** + иконка в трее:
     - **Зелёная иконка** — FSR 4 включён (для одиночных игр).
     - **Красная иконка** — чистый оригинал AMD (для онлайн-игр с античитами: PUBG, Fortnite, Valorant, Apex и т.д., переключение за секунду без перезагрузки).

2. **[BC160-AllInOne-26.11.2-DualKMD-2210-2319-v1.3.1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/BC160-AllInOne-26.11.2-DualKMD-2210-2319-v1.3.1.7z)** — **чистая античит-версия (без FSR 4)**
   - Всё то же самое (Dual-KMD, Tuning без MPT, ReLive, VR, авто-лог), но без патчей FSR 4 и переключателя. Удобно, если вы играете в основном в онлайн-игры с античитами.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/AMD-UMD-Swapper-v1.2.zip)** — **отдельный скрипт** (~24 КБ)
   - Для тех, кто хочет самостоятельно подкидывать будущие версии UMD AMD поверх уже установленного драйвера.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **готовый OptiScaler с быстрым FSR 4 для RDNA 1**
   - Для одиночных игр без нативного FSR 3.1 / FSR 4, но с DLSS, XeSS или FSR 2 (`Fsr4ForceEnableInt8=1`).

### Как установить

> [!CAUTION]
> **ОБЯЗАТЕЛЬНО ОТКЛЮЧИТЕ ИНТЕРНЕТ** (вытащите LAN-кабель / выключите Wi-Fi) **до удаления старых драйверов и на всё время установки!**
> Иначе Центр обновления Windows (Windows Update) в фоне подтянет свой драйвер AMD, перезапишет ядро KMD и сломает установку (Ошибка Код 31 / чёрный или белый экран). Включайте интернет обратно **только после полной установки и перезагрузки ПК**.

> [!IMPORTANT]
> - Если раньше стояли другие драйверы AMD, сначала удалите их через **DDU (Display Driver Uninstaller)** (при отключённом интернете!) и перезагрузите ПК.
> - **Поддержка встроек AM5 (`KMD 2319`) находится в статусе BETA** и предназначена **только для «слепых» BC-160** (монитор подключён в материнскую плату AM5). Если у вас BC-160 с **распаянным Mini-DP**, используйте стабильное ядро **KMD `2210`** (установщик сам определит, к какой видеокарте подключён монитор).

1. **Отключите интернет (LAN / Wi-Fi)** и распакуйте скачанный архив в любую папку.
2. Запустите **`Install_BC160.bat`** (запросит права администратора) и выберите язык интерфейса (**Русский** или **English**).
3. Нажмите **`1`** и `Enter` — установщик сам определит видеовыход монитора, подберёт ядро, привяжет профиль **`AMD Radeon Pro 5600M`**, разблокирует Tuning, поставит Adrenalin + ReLive + VR и сохранит авто-лог на Рабочий стол.
4. Перезагрузите ПК один раз, **только после этого включите интернет обратно** и сбросьте кэш шейдеров в Adrenalin (*Игры → Видеокарта → Сбросить кэш шейдеров*).

### Что нового в `v1.3.1`
- **Ползунки частот/вольтажа/кулеров работают сразу без MorePowerTool:** установщик автоматически записывает безопасный `PP_PhmSoftPowerPlayTable` (`1800 МГц`, `750–1100 мВ`, `190 Вт`, кулер `2500 RPM / 65°C`, автоперезапуск карты для мгновенной активации `GFXCLK_CURVE`; уже существующие кастомные профили MPT не перезаписываются) + локальный `CNext OD8 Bridge` в папке Adrenalin (`System32` остаётся 100% подписанным AMD).
- **Dual-KMD (`2210` + `2319 AM5 BETA`) + автоопределение видеовыхода монитора (`DEVPKEY_Device_Parent`):** скрипт проверяет, в какую видеокарту физически воткнут монитор (`BC-160 Mini-DP`, `AM5 iGPU`, `AMD APU`, `Intel iGPU`, `NVIDIA GPU`), чтобы случайно не поставить `KMD 2319` на Mini-DP.
- **Гарантированная привязка `AMD Radeon Pro 5600M`** через Windows SetupAPI (без серверных `Pro v540 / v520` и без нарушения подписи `u0412789.cat` / **Secure Boot ON**).
- **Обычный Adrenalin `26.11.2` (НЕ Pro) + запись ReLive + поддержка VR:** подписанный `WVR64.msi`, регистрация `Khronos\Vulkan\Drivers`, снят лимит `KMD_DalWirelessLimit1080p = 0`, проверка `LiquidVR` и `AMF`.
- **Авто-лог и авто-диагностика:** после установки на Рабочий стол сохраняются `BC160_FullInstall_*.log` и `BC160_Diagnostics_*.txt` — удобно сразу отправить в чат [`@Ex1zeQuat`](https://t.me/Ex1zeQuat) или нейросети при проблемах.
- В любой момент можно откатиться назад в 1 клик (пункт `[5]`) или пропатчить MorePowerTool для расширенного разгона (пункт `[6]`).

### Совместимость встроек и «затычек» (для слепой BC-160 на Windows)

Если у вашей BC-160 **нет распаянного Mini-DP**, картинка выводится через встройку процессора или вторую видеокарту. Перед сборкой проверьте таблицу ниже:

| Встройка / вторая карта | Статус (Windows 10/11) | Комментарий |
|---|---|---|
| **Intel iGPU (4-е пок. Haswell+ / лучше 6-е пок. Skylake+)** | Отлично | HD 4600, HD 530, UHD 630/730/770, Iris Xe. Отдельный драйвер Intel — ноль конфликтов с AMD, `KMD 2210` + Hybrid ON, DX11/DX12/Vulkan работают штатно. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | Отлично | **`GT 1030`** — лучший недорогой вариант (HDMI 2.0, WDDM 3.x). Также `GTX 650 / 750 / 750 Ti / 1050`, `GT 710` *(строго GK208 Kepler)*, `GT 730` *(строго GDDR5 Kepler)* на драйвере 470+. |
| **AMD Ryzen AM4 / Mobile Vega (2000G–5000G)** | Работает | `2200G / 3200G / 4600G / 5600G / 5700G` и др. Есть в ядре `KMD 2210` — при подключении монитора во встройку установщик сам предложит `FlexAPU 2210` (`Enter = Да`). |
| **AMD Ryzen 6000 / 7020 (`Rembrandt` RDNA2 `6800H`, `RX 680` / `Mendocino`)** | Работает | `DEV_1681` / `164D` / `1506` полноценно есть в `amdkmdag_2210.sys` (DCN 3.1.5, SMU 13.0.1). |
| **AMD Ryzen AM5 `7000` (`Raphael` `164E`: `7600X / 7700 / 7950X`, `RX 660`)** | **BETA (`KMD 2319`)** | В **`v1.3.1`** установщик автоматически выбирает ядро `amdkmdag_2319.sys` (`WDDM 3.2 BETA`, нативная поддержка `164E` / `DCN 3.1.5`) + `FlexAPU 2319` + `MS-Cross Hybrid` (**только для слепой BC-160**). *Если у вас BC-160 с **Mini-DP** на AM5 — используйте `KMD 2210` и отключите встройку в BIOS (`KMD 2319` на Mini-DP даёт белый экран).* |
| **AMD AM5 `8000G / 9000` и `7040 / 8040 / AI 300` (`15BF/15C8/1900/13C0/150E`)** | **BETA (`KMD 2319`)** | В **`v1.3.1`** установщик автоматически ставит `amdkmdag_2319.sys` (`WDDM 3.2 BETA`, в бинарнике есть `15BF`/`15C8`/`1900`/`13C0`/`150E`, `DCN 3.1.4` / `3.5`) + `FlexAPU 2319` (**только для слепой BC-160**). *Для BC-160 с **Mini-DP** на AM5 используйте `KMD 2210` и отключите встройку в BIOS.* |
| **NVIDIA Fermi (драйвер 391.35)** | Не подходит | `GT 610 / 620 / 630 (Fermi) / GT 730 DDR3 (GF108) / GTX 400–500`. Нет нормального DX12/Vulkan passthrough — современные игры вылетают при запуске. |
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

### Which file to download (`v1.3.1` — Adrenalin 26.11.2 / Dual-KMD `2210` + `2319 AM5 BETA`)

1. **[BC160-AllInOne-26.11.2-DualKMD-2210-2319-FSR4-RDNA1-v1.3.1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/BC160-AllInOne-26.11.2-DualKMD-2210-2319-FSR4-RDNA1-v1.3.1.7z)** — **Main edition (recommended for most users)**
   - Unified Dual-KMD WHQL package (**KMD `2210`** for Mini-DP / AM4 / Intel / NVIDIA + **KMD `2319` WDDM 3.2 BETA** for headless BC-160 on AM5).
   - **Adrenalin `26.11.2` Performance → Tuning sliders work immediately out of the box without MorePowerTool** (built-in safe SPPT `1800 MHz / 750–1100 mV / 190 W` + local `CNext OD8 Bridge` + automatic GPU restart).
   - Built-in fast **FSR 4.0.2 RDNA1** (no OptiScaler), **Anti-Lag 2**, and **FSR Frame Generation** + tray switcher:
     - **Green icon** — FSR 4 ON (singleplayer games).
     - **Red icon** — 100% stock signed AMD files (multiplayer games with anti-cheats like PUBG, Fortnite, Valorant, Apex; instant switch without reboot).

2. **[BC160-AllInOne-26.11.2-DualKMD-2210-2319-v1.3.1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/BC160-AllInOne-26.11.2-DualKMD-2210-2319-v1.3.1.7z)** — **Standard anti-cheat clean edition (no FSR 4)**
   - Same full driver (Dual-KMD, out-of-the-box Tuning, ReLive, VR, Auto-Log) with 100% unmodified AMD-signed DX12 files and no switcher.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/AMD-UMD-Swapper-v1.2.zip)** — **Standalone script** (~24 KB)
   - For advanced users who want to manually swap in future AMD UMD releases.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.1/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **Pre-configured OptiScaler with fast RDNA 1 FSR 4**
   - For singleplayer games without native FSR 3.1 / FSR 4 that support DLSS, XeSS, or FSR 2 (`Fsr4ForceEnableInt8=1`).

### How to install

> [!CAUTION]
> **MANDATORY: DISCONNECT FROM THE INTERNET** (unplug Ethernet / turn off Wi-Fi) **before running DDU and for the entire driver installation!**
> Otherwise Windows Update will silently download and overwrite the AMD driver mid-install, breaking the KMD kernel (Code 31 / black or white screen). Reconnect to the internet **only after installation is complete and you have rebooted**.

> [!IMPORTANT]
> - If you previously had AMD drivers installed, remove them cleanly with **DDU (Display Driver Uninstaller)** (while offline!) and reboot first.
> - **AM5 iGPU support (`KMD 2319`) is BETA** and intended **only for headless ("blind") BC-160** cards outputting via the AM5 motherboard. For **Mini-DP** BC-160 cards, use stable **KMD `2210`** (the installer automatically detects which GPU your monitor is plugged into via `DEVPKEY_Device_Parent`).

1. **Disconnect from the internet (Ethernet / Wi-Fi)** and extract the archive to any folder.
2. Run **`Install_BC160.bat`** (requests Administrator rights) and choose your UI language (**Russian** or **English**).
3. Press **`1`** and `Enter` — everything installs automatically and saves install & diagnostic logs to your Desktop.
4. Reboot once, **then reconnect to the internet**, and reset Shader Cache in Adrenalin (*Gaming → Graphics → Reset Shader Cache*).

### Key features (`v1.3.1`)
- **Out-of-the-box Tuning sliders without MorePowerTool:** writes a safe `PP_PhmSoftPowerPlayTable` (`1800 MHz`, `750–1100 mV`, `190 W`, `2500 RPM / 65°C` fan + automatic GPU restart to unlock `GFXCLK_CURVE` immediately; existing custom MPT tables are preserved) + local `CNext OD8 Bridge` while keeping `System32`/`SysWOW64` 100% AMD-signed.
- **Automatic Display Output Detection (`DEVPKEY_Device_Parent`) + Dual-KMD (`2210` + `2319 AM5 BETA`)** with **Secure Boot ON**.
- **Guaranteed `AMD Radeon Pro 5600M` profile** via Windows SetupAPI (no `Pro v540 / v520` hijack, untouched signed INF/CAT).
- **Normal Adrenalin `26.11.2` (not Pro) + Native ReLive + VR support** (`WVR64.msi`, `Khronos\Vulkan\Drivers`, `KMD_DalWirelessLimit1080p = 0`, LiquidVR/AMF diagnostics), **auto-logging**, **MorePowerTool patcher (`[6]`)**, and **1-click rollback (`[5]`)**.

### iGPU & Secondary GPU Compatibility (Headless BC-160 on Windows)

| Display iGPU / Secondary GPU | Windows 10/11 Status | Notes |
|---|---|---|
| **Intel iGPU (4th gen Haswell+ / ideal 6th gen Skylake+)** | Best | HD 4600, HD 530, UHD 630/730/770, Iris Xe. Separate Intel driver, zero AMD conflict, `KMD 2210` + Hybrid ON, full DX11/DX12/Vulkan passthrough. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | Best | **`GT 1030`** is the top budget pick. Also `GTX 650 / 750 / 750 Ti / 1050`, `GT 710` *(GK208 Kepler only)*, `GT 730` *(GDDR5 Kepler only)* on driver 470+. |
| **AMD Ryzen AM4 / Mobile Vega (2000G–5000G)** | Supported | `2200G / 3200G / 4600G / 5600G / 5700G`, etc. Supported in `KMD 2210` — installer auto-detects monitor on APU and defaults `FlexAPU 2210` to Yes. |
| **AMD Ryzen 6000 / 7020 (`Rembrandt` RDNA2 `6800H`, `RX 680` / `Mendocino`)** | Supported | `DEV_1681` / `164D` / `1506` are natively present in `amdkmdag_2210.sys` (DCN 3.1.5, SMU 13.0.1). |
| **AMD Ryzen AM5 `7000` (`Raphael` `164E`: `7600X / 7700 / 7950X`, `RX 660`)** | **BETA (`KMD 2319`)** | **`v1.3.1`** auto-selects `amdkmdag_2319.sys` (`WDDM 3.2 BETA`, native `164E` / `DCN 3.1.5`) + `FlexAPU 2319` + `MS-Cross Hybrid` (**headless BC-160 only**). *For **Mini-DP** BC-160 on AM5, use `KMD 2210` and disable iGPU in BIOS (`KMD 2319` causes a white screen on Mini-DP).* |
| **AMD AM5 `8000G / 9000` & `7040 / 8040 / AI 300` (`15BF/15C8/1900/13C0/150E`)** | **BETA (`KMD 2319`)** | **`v1.3.1`** auto-selects `amdkmdag_2319.sys` (`WDDM 3.2 BETA`, native `15BF`/`15C8`/`1900`/`13C0`/`150E` & `DCN 3.1.4` / `3.5`) + `FlexAPU 2319` (**headless BC-160 only**). *For **Mini-DP** BC-160 on AM5, use `KMD 2210` and disable iGPU in BIOS.* |
| **NVIDIA Fermi (legacy 391.35 driver)** | Incompatible | `GT 610 / 620 / 630 (Fermi) / GT 730 DDR3 (GF108) / GTX 400–500` lack modern DX12/Vulkan swapchain passthrough. |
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
