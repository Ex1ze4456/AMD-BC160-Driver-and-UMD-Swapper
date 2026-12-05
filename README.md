# AMD BC-160 Driver & UMD Swapper

Готовые драйверы в 1 клик для **AMD BC-160** (и Radeon Pro 5600M) под Windows 10/11 и Linux. Работает со всеми современными играми (DX12, Vulkan 1.4, OpenGL 4.6), **Adrenalin 26.11.2 + Split-ADL (чинит FanControl / HWiNFO / Cyberpunk 2077) + запись ReLive + VR-фиксы (Steam Link / Virtual Desktop)**, **Secure Boot ON** и опциональным **FSR 4.0.2 RDNA1 без OptiScaler**.

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)

[Русский](#русский) | [English](#english) | [Linux](#linux-разблокировка-видеовыхода-и-кодеков) | [Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat)

---

## Русский

### Что скачать (`v1.3.6` — Adrenalin 26.11.2 / Dual-KMD `2210` + `2430 AM5`)

1. **[BC160-AllInOne-26.11.2-DualKMD-2210-2430-FSR4-RDNA1-v1.3.6.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/BC160-AllInOne-26.11.2-DualKMD-2210-2430-FSR4-RDNA1-v1.3.6.7z)** — **основная версия (выбирают почти все)**
   - Единый пакет с двумя подписанными ядрами WHQL (**KMD `2210`** для Mini-DP / AM4 / Intel / NVIDIA + **единое унифицированное WDDM 3.2 ядро KMD `2430` (`u0412791_std_2430.inf`)** для «слепых» BC-160 на AM5 под Win10 и Win11).
   - **Split-ADL + русский Adrenalin из коробки:** в `System32`/`SysWOW64` стоят 100% подписанные AMD DLL (`atiadlxx 7.22.20` на KMD 2210 / родной `7.24.30` на KMD 2430) — работают **FanControl**, **HWiNFO64**, **Afterburner**, **Cyberpunk 2077** и **RDR 2**; в приватной папке `CNext\` работает **Adrenalin `26.11.2`** (автоматически запускается на выбранном языке RU/EN) с полным Tuning.
   - **Выбор SPPT при установке:** **Безопасный СТОК + Tuning (`1570 МГц / 1000 мВ / 175 Вт`, без разгона и без просадки частот)**, **Разгон (`1800 МГц / 190 Вт`)** или **чистый VBIOS**.
   - **VR-фиксы (Pico 4 / Quest 2 Virtual Desktop) + ULPS/ASPM Off:** убран конфликтующий `WVR64.msi`, отключены ULPS, PCIe ASPM, VCN/VCE gating, MPO и HAGS, `TdrDelay=10`.
   - Встроенный быстрый **FSR 4.0.2 RDNA1** и **FSR 4.1.2 INT8 Full** + обновлённый переключатель в трее (запоминает последний режим, авто-восстанавливает `amdxc64_stock.dll` и показывает 3 разных значка):
     - **Зелёная иконка (`4.0`)** — FSR 4.0.2 RDNA1 (~1.83 ms, сингл-игры).
     - **Синяя иконка (`4.1`)** — FSR 4.1.2 INT8 Full (сингл-игры).
     - **Красная иконка (`AC`)** — чистый оригинал AMD (для онлайн-игр с античитами: PUBG, Fortnite, Valorant, Apex, RDR 2; переключение за секунду без перезагрузки).

2. **[BC160-AllInOne-26.11.2-DualKMD-2210-2430-v1.3.6.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/BC160-AllInOne-26.11.2-DualKMD-2210-2430-v1.3.6.7z)** — **чистая античит-версия (без FSR 4)**
   - Всё то же самое (Dual-KMD `2210` + `2430`, Split-ADL, русский Adrenalin, выбор SPPT, ReLive, VR-фиксы, авто-лог), но без патчей FSR 4 и переключателя. Удобно, если вы играете в основном в онлайн-игры с античитами.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/AMD-UMD-Swapper-v1.2.zip)** — **отдельный скрипт** (~24 КБ)
   - Для тех, кто хочет самостоятельно подкидывать будущие версии UMD AMD поверх уже установленного драйвера.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **готовый OptiScaler с быстрым FSR 4 для RDNA 1**
   - Для одиночных игр без нативного FSR 3.1 / FSR 4, но с DLSS, XeSS или FSR 2 (`Fsr4ForceEnableInt8=1`).

### Как установить

> [!CAUTION]
> **ОБЯЗАТЕЛЬНО ОТКЛЮЧИТЕ ИНТЕРНЕТ** (вытащите LAN-кабель / выключите Wi-Fi) **до удаления старых драйверов и на всё время установки!**
> Иначе Центр обновления Windows (Windows Update) в фоне подтянет свой драйвер AMD, перезапишет ядро KMD и сломает установку (Ошибка Код 31 / чёрный или белый экран). Включайте интернет обратно **только после полной установки и перезагрузки ПК**.

> [!IMPORTANT]
> - Если раньше стояли другие драйверы AMD, сначала удалите их через **DDU (Display Driver Uninstaller)** (при отключённом интернете!) и перезагрузите ПК.
> - **Ядро `KMD 2430` (AM5)** предназначено **только для «слепых» BC-160** (монитор подключён в материнскую плату AM5). Если у вас BC-160 с **распаянным Mini-DP**, используйте стабильное ядро **KMD `2210`** (установщик сам определит, к какой видеокарте подключён монитор).

1. **Отключите интернет (LAN / Wi-Fi)** и распакуйте скачанный архив в любую папку.
2. Запустите **`Install_BC160.bat`** (запросит права администратора) и выберите язык интерфейса (**Русский** или **English**).
3. Нажмите **`1`** и `Enter` — установщик сам определит видеовыход монитора, подберёт ядро, привяжет профиль **`AMD Radeon Pro 5600M`**, настроит Split-ADL + Adrenalin + ReLive + VR-фиксы и сохранит авто-лог на Рабочий стол.
4. Перезагрузите ПК один раз, **только после этого включите интернет обратно** и сбросьте кэш шейдеров в Adrenalin (*Игры → Видеокарта → Сбросить кэш шейдеров*).

### Что нового в `v1.3.6`
- **Починен переключатель `BC160_FSR4_Tray.exe` (ошибка `ожидалось: Stock, фактически: Full412`):**
  - Исправлена порча `FSR4_Assets\amdxc64_stock.dll` через NTFS-хардлинк при обновлении/переустановке поверх режима `Stock` — теперь установщик всегда разрывает хардлинки перед копированием и проверяет цифровую подпись (`Valid`), а сам `BC160_FSR4_Tray.exe` автоматически самовосстанавливает `amdxc64_stock.dll` + поддерживает `KMD 2430` (`32.0.13031.`).
- **Исправлен запуск Red Dead Redemption 2 (RDR 2) и Vulkan-игр:**
  - Убрана и автоматически очищается дублирующая глобальная запись `HKLM\SOFTWARE\Khronos\Vulkan\Drivers`, которая ломала Vulkan <-> DXGI LUID в RDR 2.
- **Полный фикс для AM5 (Ryzen 7000/9000 + слепая BC-160) — Код 43 и ошибка Adrenalin `pa-300`:**
  - Ядро **`KMD 2430` (`32.0.13031.3015`, WDDM 3.2)** переведено на **единый унифицированный INF `u0412791_std_2430.inf`** (`u0412791.cat`) — обе карты (`DEV_164E` + `DEV_7360`) в одной папке DriverStore без `PowerXpressLoad=0xFFFFFFFF` и без конфликтующего `KMD_EnableMultiadapter=1` на `amduw23g`.
  - Добавлены принудительное отключение **ULPS** и **PCIe ASPM**, `PciBusReqDisa` (`AMDKMPFD=""`) и родные подписанные ADL/ADLX `B413137` (`7.24.30.1582`) в `System32` (исправляет `OD8 rc=-8`).
- Сохранены все улучшения `v1.3.3`: **Split-ADL** (`FanControl`, `HWiNFO64`, `Cyberpunk 2077`), русский язык Adrenalin из коробки, выбор SPPT (**Safe Stock 1570 МГц** / **OC 1800 МГц** / **чистый VBIOS**), VR-фиксы (Virtual Desktop на Pico 4 / Quest 2), авто-лог, диагностика `[9]` и **Secure Boot ON**.

### Совместимость встроек и «затычек» (для слепой BC-160 на Windows)

Если у вашей BC-160 **нет распаянного Mini-DP**, картинка выводится через встройку процессора или вторую видеокарту. Перед сборкой проверьте таблицу ниже:

| Встройка / вторая карта | Статус (Windows 10/11) | Комментарий |
|---|---|---|
| **Intel iGPU (4-е пок. Haswell+ / лучше 6-е пок. Skylake+)** | Отлично | HD 4600, HD 530, UHD 630/730/770, Iris Xe. Отдельный драйвер Intel — ноль конфликтов с AMD, `KMD 2210` + Hybrid ON, DX11/DX12/Vulkan работают штатно. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | Отлично | **`GT 1030`** — лучший недорогой вариант (HDMI 2.0, WDDM 3.x). Также `GTX 650 / 750 / 750 Ti / 1050`, `GT 710` *(строго GK208 Kepler)*, `GT 730` *(строго GDDR5 Kepler)* на драйвере 470+. |
| **AMD Ryzen AM4 / Mobile Vega (2000G–5000G)** | Работает | `2200G / 3200G / 4600G / 5600G / 5700G` и др. Есть в ядре `KMD 2210` — при подключении монитора во встройку установщик сам предложит `FlexAPU 2210` (`Enter = Да`). |
| **AMD Ryzen 6000 / 7020 (`Rembrandt` RDNA2 `6800H`, `RX 680` / `Mendocino`)** | Работает | `DEV_1681` / `164D` / `1506` полноценно есть в `amdkmdag_2210.sys` (DCN 3.1.5, SMU 13.0.1). |
| **AMD Ryzen AM5 `7000` (`Raphael` `164E`: `7600X / 7700 / 7950X`, `RX 660`)** | **KMD `2430` (WDDM 3.2)** | В **`v1.3.6`** установщик ставит единый унифицированный `u0412791_std_2430.inf` (`32.0.13031.3015`, служба `amduw23g`) + ULPS Off + PCIe ASPM Off (**только для слепой BC-160**). *Если у вас BC-160 с **Mini-DP** на AM5 — используйте `KMD 2210` и отключите встройку в BIOS.* |
| **AMD AM5 `8000G / 9000` (`15BF / 15C8 / 1900 / 13C0`)** | **KMD `2430` (WDDM 3.2)** | В **`v1.3.6`** установщик ставит единый `u0412791_std_2430.inf` (**только для слепой BC-160**). *Для BC-160 с **Mini-DP** на AM5 используйте `KMD 2210` и отключите встройку в BIOS.* |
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

### Which file to download (`v1.3.6` — Adrenalin 26.11.2 / Dual-KMD `2210` + `2430 AM5`)

1. **[BC160-AllInOne-26.11.2-DualKMD-2210-2430-FSR4-RDNA1-v1.3.6.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/BC160-AllInOne-26.11.2-DualKMD-2210-2430-FSR4-RDNA1-v1.3.6.7z)** — **Main edition (recommended for most users)**
   - Unified Dual-KMD WHQL package (**KMD `2210`** for Mini-DP / AM4 / Intel / NVIDIA + **unified WDDM 3.2 KMD `2430` (`u0412791_std_2430.inf`)** for headless BC-160 on AM5 under Windows 10 & 11).
   - **Split-ADL + Auto UI Language:** 100% AMD-signed `atiadlxx` in `System32`/`SysWOW64` (`7.22.20` on KMD 2210 / native `7.24.30` on KMD 2430 — fixes **FanControl**, **HWiNFO64**, **Afterburner**, **Cyberpunk 2077**, **RDR 2**), while **Adrenalin `26.11.2`** launches in your chosen RU/EN language with full Tuning.
   - **SPPT Choice on Install:** **Safe STOCK + Tuning (`1570 MHz / 1000 mV / 175W`)**, **OC (`1800 MHz / 190W`)**, or **Raw VBIOS**.
   - **VR Fixes (Pico 4 / Quest 2 Virtual Desktop) + ULPS/ASPM Off:** removes conflicting `WVR64.msi`, disables ULPS, PCIe ASPM, VCN/VCE gating, MPO & HAGS, sets `TdrDelay=10`.
   - Built-in **FSR 4.0.2 RDNA1** & **FSR 4.1.2 INT8 Full** + upgraded self-healing tray switcher (remembers last active mode, 3 distinct icons):
     - **Green icon (`4.0`)** — FSR 4.0.2 RDNA1 (~1.83 ms, singleplayer).
     - **Blue icon (`4.1`)** — FSR 4.1.2 INT8 Full (singleplayer).
     - **Red icon (`AC`)** — 100% stock signed AMD files (multiplayer anti-cheat safe; instant switch without reboot).

2. **[BC160-AllInOne-26.11.2-DualKMD-2210-2430-v1.3.6.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/BC160-AllInOne-26.11.2-DualKMD-2210-2430-v1.3.6.7z)** — **Standard anti-cheat clean edition (no FSR 4)**
   - Same full driver (Dual-KMD `2210` + `2430`, Split-ADL, SPPT choice, ReLive, VR fixes, Auto-Log) with 100% unmodified AMD-signed DX12 files and no switcher.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/AMD-UMD-Swapper-v1.2.zip)** — **Standalone script** (~24 KB)
   - For advanced users who want to manually swap in future AMD UMD releases.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.3.6/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **Pre-configured OptiScaler with fast RDNA 1 FSR 4**
   - For singleplayer games without native FSR 3.1 / FSR 4 that support DLSS, XeSS, or FSR 2 (`Fsr4ForceEnableInt8=1`).

### How to install

> [!CAUTION]
> **MANDATORY: DISCONNECT FROM THE INTERNET** (unplug Ethernet / turn off Wi-Fi) **before running DDU and for the entire driver installation!**
> Otherwise Windows Update will silently download and overwrite the AMD driver mid-install, breaking the KMD kernel (Code 31 / black or white screen). Reconnect to the internet **only after installation is complete and you have rebooted**.

> [!IMPORTANT]
> - If you previously had AMD drivers installed, remove them cleanly with **DDU (Display Driver Uninstaller)** (while offline!) and reboot first.
> - **AM5 iGPU kernel (`KMD 2430`)** is intended **only for headless ("blind") BC-160** cards outputting via the AM5 motherboard. For **Mini-DP** BC-160 cards, use stable **KMD `2210`** (the installer automatically detects which GPU your monitor is plugged into via `DEVPKEY_Device_Parent`).

1. **Disconnect from the internet (Ethernet / Wi-Fi)** and extract the archive to any folder.
2. Run **`Install_BC160.bat`** (requests Administrator rights) and choose your UI language (**Russian** or **English**).
3. Press **`1`** and `Enter` — everything installs automatically and saves install & diagnostic logs to your Desktop.
4. Reboot once, **then reconnect to the internet**, and reset Shader Cache in Adrenalin (*Gaming → Graphics → Reset Shader Cache*).

### What's new in `v1.3.6`
- **Fixed `BC160_FSR4_Tray.exe` (`expected: Stock, actual: Full412`):** fixed NTFS hardlink corruption of `FSR4_Assets\amdxc64_stock.dll` during reinstall/upgrades; installer now always unlinks before replacing and verifies Authenticode signatures (`Valid`), while `BC160_FSR4_Tray.exe` auto-heals corrupted `amdxc64_stock.dll` and supports `KMD 2430` (`32.0.13031.`).
- **Fixed Red Dead Redemption 2 (RDR 2) & Vulkan launch crashes:** removed and auto-cleans duplicate global `HKLM\SOFTWARE\Khronos\Vulkan\Drivers` entries that broke Vulkan-to-DXGI LUID matching in RDR 2.
- **AM5 Code 43 & Adrenalin `pa-300` fix (`KMD 2430`, `32.0.13031.3015` WDDM 3.2):** switched to single unified **`u0412791_std_2430.inf`** (`u0412791.cat`) for both `DEV_164E` and `DEV_7360` (no split DriverStore, no `PowerXpressLoad=0xFFFFFFFF`, no conflicting `KMD_EnableMultiadapter=1` on `amduw23g`), added forced ULPS Off + PCIe ASPM Off + R.ID `PciBusReqDisa` (`AMDKMPFD=""`), and keeps native `B413137` ADL (`7.24.30.1582`) in `System32` (fixes `OD8 rc=-8`).
- Keeps all `v1.3.3` improvements: **Split-ADL** (`FanControl`, `HWiNFO64`, `Cyberpunk 2077`), auto RU/EN Adrenalin UI language, interactive SPPT choice (**Safe Stock 1570 MHz** / **OC 1800 MHz** / **Raw VBIOS**), VR fixes, auto-logging, diagnostics, and **Secure Boot ON**.

### iGPU & Secondary GPU Compatibility (Headless BC-160 on Windows)

| Display iGPU / Secondary GPU | Windows 10/11 Status | Notes |
|---|---|---|
| **Intel iGPU (4th gen Haswell+ / ideal 6th gen Skylake+)** | Best | HD 4600, HD 530, UHD 630/730/770, Iris Xe. Separate Intel driver, zero AMD conflict, `KMD 2210` + Hybrid ON, full DX11/DX12/Vulkan passthrough. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | Best | **`GT 1030`** is the top budget pick. Also `GTX 650 / 750 / 750 Ti / 1050`, `GT 710` *(GK208 Kepler only)*, `GT 730` *(GDDR5 Kepler only)* on driver 470+. |
| **AMD Ryzen AM4 / Mobile Vega (2000G–5000G)** | Supported | `2200G / 3200G / 4600G / 5600G / 5700G`, etc. Supported in `KMD 2210` — installer auto-detects monitor on APU and defaults `FlexAPU 2210` to Yes. |
| **AMD Ryzen 6000 / 7020 (`Rembrandt` RDNA2 `6800H`, `RX 680` / `Mendocino`)** | Supported | `DEV_1681` / `164D` / `1506` are natively present in `amdkmdag_2210.sys` (DCN 3.1.5, SMU 13.0.1). |
| **AMD Ryzen AM5 `7000` (`Raphael` `164E`: `7600X / 7700 / 7950X`, `RX 660`)** | **KMD `2430` (WDDM 3.2)** | **`v1.3.6`** auto-selects unified `u0412791_std_2430.inf` (`32.0.13031.3015`, Win10+Win11) + ULPS Off + PCIe ASPM Off (**headless BC-160 only**). *For **Mini-DP** BC-160 on AM5, use `KMD 2210` and disable iGPU in BIOS.* |
| **AMD AM5 `8000G / 9000` (`15BF / 15C8 / 1900 / 13C0`)** | **KMD `2430` (WDDM 3.2)** | **`v1.3.6`** auto-selects unified `u0412791_std_2430.inf` (**headless BC-160 only**). *For **Mini-DP** BC-160 on AM5, use `KMD 2210` and disable iGPU in BIOS.* |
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
