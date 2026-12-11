# AMD BC-160 Official Dual-WHQL WDDM 3.1 Driver & UMD Swapper

Готовые драйверы в 1 клик для **AMD BC-160** (и Radeon Pro 5600M, Navi 12 `DEV_7360`) под Windows 10/11 и Linux.
**v3.0 — прорыв мирового уровня на Navi 12:** 100% оригинальные ядра **Microsoft WHQL (`24.5.1` + `22.10.3`, WDDM 3.1)** без единого патча `.sys` и без Radeon.ID, исправленный белый экран на Mini-DP (`1920x1080 @ 165 Гц` через официальный ключ `KMD_EnableDceVmSupport = 1`), **вшитый UEFI-анлокер звука по Mini-DP/HDMI (`1002:AB38`, Secure Boot ON)**, свежий стек **UMD & Adrenalin `26.11.2`** (DX12 SM 6.8 + Vulkan 1.4 + OpenGL 4.6 + DXNAVI DX11 + ReLive + полный Tuning/SPPT) и опциональный нативный **FSR 4.1.2 INT8 Lite** без OptiScaler.

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)
[![Donate](https://img.shields.io/badge/Donate-Donatty-FF6B00?style=for-the-badge&logo=ko-fi&logoColor=white)](https://donatty.com/ex1ze923)

[Русский](#русский) | [English](#english) | [Linux](#linux-разблокировка-видеовыхода-dcn-кодеков-vcn-и-звука-по-mini-dp-1002ab38) | [Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat) | [Поддержать проект (Donatty)](https://donatty.com/ex1ze923)

---

## Русский

### Главный прорыв `v3.0`: конец «белому экрану» Navi 12 на WDDM 3.1

4 года видеокарты на **Navi 12 (`DEV_7360`: BC-160 с Mini-DP и Apple Radeon Pro 5600M)** выдавали белый экран на любом драйвере AMD новее `22.6.1` (WDDM 3.0). Мы разобрали `amdkmdag.sys` и нашли единственную официальную переменную ядра AMD:

```reg
"KMD_EnableDceVmSupport"=dword:00000001
```

В `v3.0` установщик выставляет этот ключ автоматически — и **официальное Microsoft WHQL ядро `24.5.1` (`31.0.24033.1003`, WDDM 3.1)** запускается на **Mini-DP (`1920x1080 @ 165 Гц`)** с **нулевым патчингом `.sys`**, **100% подлинной подписью Microsoft WHQL**, **Secure Boot ON**, **без Кода 43 после холодной перезагрузки** и **без предупреждений Unreal Engine (`>= 24.3.1`)**!

### Что скачать (`v3.0` — Official Dual-WHQL WDDM 3.1 + Вшитый анлокер звука Mini-DP)

1. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z)** — **основная версия с нативным FSR 4.1.2 INT8 Lite** *(1.31 ГБ)*
   - **100% официальные ядра Microsoft WHQL (ноль Radeon.ID, ноль тестовых сертификатов):**
     - **WHQL `24.5.1` (`31.0.24033.1003`, WDDM 3.1, `u0403196.inf`)** — **основное ядро для 95% ПК**: Mini-DP `165 Гц` (через `KMD_EnableDceVmSupport=1`), AM5 (Ryzen `7000` `164E` / `8000G` `15BF,15C8` / Ryzen `6000` `1681`), Intel, NVIDIA и дискретные сборки.
     - **WHQL `22.10.3` (`31.0.12029.4013`, WDDM 3.1, `U0385333.inf`)** — автовыбор для систем со встройкой **AM4 Vega** (`2200G / 3200G / 3400G / 4600G / 5600G / 5700G`), также поддерживает Mini-DP!
   - **Свежий стек UMD & Adrenalin `26.11.2`:** DirectX 12 SM 6.8 (`amdxc64 8.18.10.0500`), Vulkan 1.4 (`amdvlk64 9.2.10.353`), OpenGL 4.6 (`atio6axx 26.11`), современный DXNAVI DX11 (`amdxn64 9.17.11.0260` из `24.5.1`), ReLive и полный Tuning/Разгон (Split-ADL + OD8 Bridge + SPPT).
   - **Вшитый UEFI-анлокер звука Mini-DP / HDMI (`Tools\BC160-Audio-Unlocker` -> пункт `[7]`):** разблокирует скрытый аудиоконтроллер `PCI 1002:AB38` на этапе UEFI-загрузки (6.5 КБ, подписанный MOK + Debian Shim 16.1, работает с **Secure Boot ON**, без прошивки VBIOS!).
   - **Нативный FSR 4.1.2 INT8 Lite (основной DP4a, без OptiScaler) + обновлённый трей (`BC160_FSR4_Tray.exe`):**
     - **Зелёная иконка (`4L`)** — **FSR 4.1.2 INT8 Lite** (основной режим, одиночные игры).
     - **Синяя иконка (`4F`)** — **FSR 4.1.2 INT8 Full** (полная модель Navi2, одиночные игры).
     - **Красная иконка (`AC`)** — **100% чистый подписанный AMD** (для онлайн-игр с античитами: PUBG, Fortnite, Valorant, EAC, BattlEye; переключение двойным кликом за секунду без перезагрузки).

2. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z)** — **чистая античит-версия (без FSR 4)** *(1.31 ГБ)*
   - Всё то же самое (Dual-WHQL `24.5.1` + `22.10.3`, Mini-DP фикс `KMD_EnableDceVmSupport=1`, вшитый анлокер звука `[7]`, UMD & Adrenalin `26.11.2`, Split-ADL, Tuning/SPPT, AM5 BootWake `[8]`, диагностика `[9]`), но с 100% оригинальными подписанными DLL и автоочисткой любых хвостов Radeon.ID / FSR 4. Идеально для онлайн-игр с **EAC / BattlEye / Vanguard / FACEIT**.

3. **Дополнительные утилиты (из релиза `v1.4.0`):**
   - **[BC160-Audio-Unlocker-v1.1.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Audio-Unlocker-v1.1.zip)** — автономный UEFI-анлокер звука по Mini-DP *(уже вшит в `v3.0` в пункт `[7]`!)*.
   - **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/AMD-UMD-Swapper-v1.2.zip)** — отдельный скрипт (~24 КБ) для ручной подмены будущих UMD AMD.
   - **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — готовый OptiScaler для одиночных игр без нативного FSR 3.1/4 (`Fsr4ForceEnableInt8=1`).
   - **[BC160-Linux-Unlocker.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Linux-Unlocker.7z)** — разблокировка видеовыхода, кодеков и звука на Linux.

### Как установить `v3.0`

> [!CAUTION]
> **ОТКЛЮЧИТЕ ИНТЕРНЕТ** (вытащите LAN-кабель / выключите Wi-Fi) **до удаления старых драйверов через DDU и на всё время установки!**
> Иначе Windows Update в фоне подтянет свой драйвер AMD и собьёт привязку. Включайте интернет обратно **только после установки и перезагрузки ПК**.

1. *(Если раньше стояли Radeon.ID или другие драйверы AMD)* Удалите их через **DDU** при отключённом интернете и перезагрузите ПК.
2. Распакуйте архив `v3.0` в папку без русских букв (например, `C:\BC160_v3`).
3. Запустите **`Install_BC160_WHQL_v3.0.bat`** от имени администратора и выберите язык (**Русский** или **English**).
4. Нажмите **`1`** — умная установка в 1 клик сама определит платформу, поставит официальное WHQL-ядро (`24.5.1` или `22.10.3` для AM4 Vega), применит `KMD_EnableDceVmSupport=1`, настроит `UMD 26.11.2`, `Adrenalin 26.11.2`, `SPPT/Tuning` (+ `FSR 4.1.2 Lite` и значок в трее в Lite-редакции).
5. Перезагрузите ПК один раз и включите интернет обратно.
6. *(По желанию для карт с Mini-DP)* Запустите установщик ещё раз и выберите **`[7]`**, чтобы разблокировать **звук по Mini-DP / HDMI (`PCI 1002:AB38`, Secure Boot ON)**.

### Что нового в `v3.0`
- **Впервые в мире на Navi 12 (`DEV_7360`):** найден и применён официальный ключ `KMD_EnableDceVmSupport = 1` — полностью устраняет белый экран на Mini-DP в современных ядрах WDDM 3.1 без патча `amdkmdag.sys`!
- **Переход на 100% официальные Microsoft WHQL ядра без Radeon.ID:**
  - Основное ядро — **WHQL `24.5.1` (`31.0.24033.1003`, WDDM 3.1, `amduw23g`)**: 1920x1080 @ 165 Гц по Mini-DP, нативная поддержка AM5 (`7000`/`8000G`) и Ryzen `6000`, выше требования Unreal Engine (`24.3.1`), без холодного Кода 43 и с родным DXNAVI DX11!
  - Второе ядро — **WHQL `22.10.3` (`31.0.12029.4013`, WDDM 3.1, `amdwddmg`)** для систем со встройкой AM4 Vega.
  - Старые ядра `22.Q2` (WDDM 3.0) и проблемный `25.3.1` (WDDM 3.2 с белым экраном и холодным Кодом 43) больше не нужны.
- **Вшитый `BC160-Audio-Unlocker` прямо в установщик (пункт `[7]`):** полная разблокировка звука по Mini-DP/HDMI (`1002:AB38`) с **Secure Boot ON** + отображение статуса аудио прямо в шапке меню.
- **FSR 4.1.2 INT8 Lite Edition + обновлённый `BC160_FSR4_Tray.exe`:** добавлена поддержка службы `amduw23g` ядра `24.5.1` (`31.0.24033.*`), мгновенное переключение `4L` / `4F` / `AC` без перезагрузки, пункт `[F]` и `Toggle_FSR4.bat`.
- **Чистота для античитов:** 0 сторонних сертификатов Radeon.ID, сохранён стоковый Windows MPO/HAGS (без фризов DWM в Cyberpunk 2077), 1-клик отключение `OD8 Bridge` в пункте `[5]`.

### Совместимость встроек и видеовыходов (Windows 10/11)

| Конфигурация / видеовыход | Ядро в `v3.0` (автовыбор) | Статус и комментарий |
|---|---|---|
| **BC-160 с Mini-DP (прямой вывод)** | **WHQL `24.5.1`** (`WDDM 3.1`) | **Идеально!** `1920x1080 @ 165 Гц`, `KMD_EnableDceVmSupport=1` (без белого экрана!), звук через пункт `[7]`. |
| **Intel iGPU (Haswell / Skylake+ / Iris Xe)** | **WHQL `24.5.1`** (`WDDM 3.1`) | **Отлично.** Отдельный драйвер Intel + Hybrid ON, DX11/DX12/Vulkan/FSR4 без конфликтов. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | **WHQL `24.5.1`** (`WDDM 3.1`) | **Отлично.** `GT 1030`, `GTX 750/1050+`, `GT 710/730 (Kepler)` на драйвере 470+. |
| **AMD Ryzen AM5 `7000 / 8000G` & Ryzen `6000`** | **WHQL `24.5.1`** (`WDDM 3.1`) | **Нативная поддержка** (`164E / 15BF / 15C8 / 1681` внутри официального `u0403196.inf`) + авто-установка AM5 BootWake (`[8]`). В BIOS: Above 4G=ON, CSM=OFF, ReBAR=OFF. |
| **AMD Ryzen AM4 Vega (`2200G–5700G`)** | **WHQL `22.10.3`** (`WDDM 3.1`) | **Поддерживается.** Установщик сам выбирает WHQL `22.10.3` (т.к. `24.5.1-rdna` не содержит Vega); также работает с Mini-DP через `KMD_EnableDceVmSupport=1`. |
| **NVIDIA Fermi (391.35) / AMD TeraScale (HD 5000/6000)** | Не подходит | Устаревшие драйверы без современного DX12/Vulkan passthrough. |

### Linux: разблокировка видеовыхода (DCN), кодеков (VCN) и звука по Mini-DP (1002:AB38)
На Linux у BC-160 по умолчанию заблокированы видеовыход (DCN), аппаратное видео (VCN) и звук Mini-DP (`1002:AB38`). Скрипт **[`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py)** автоматически разблокирует всё, обновляет `initramfs` и прописывает запуск в загрузчик:

```bash
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot
```
Проверка после перезагрузки: `sudo python3 bc160_linux_unlock.py --status`. Только звук: `--audio-only`. Полный откат: `--uninstall`.

### Контакты
- **Telegram-канал автора:** [@Ex1zeQuat](https://t.me/Ex1zeQuat) — обновления, тесты и гайды по BC-160.
- *Используйте на свой страх и риск. Все компоненты драйвера AMD принадлежат Advanced Micro Devices, Inc.*

---

## English

### The `v3.0` Breakthrough: World-First Navi 12 WDDM 3.1 Mini-DP Fix

For 4 years, Navi 12 cards (`DEV_7360`: AMD BC-160 Mini-DP & Apple Radeon Pro 5600M) suffered from a solid white screen on every AMD driver newer than `22.6.1` (WDDM 3.0). Reverse-engineering `amdkmdag.sys` revealed the single official AMD registry DWORD that fixes it completely with **zero `.sys` modifications**:

```reg
"KMD_EnableDceVmSupport"=dword:00000001
```

In **`v3.0`**, the installer applies this automatically — running **100% untouched Microsoft WHQL `24.5.1` (`31.0.24033.1003`, WDDM 3.1)** on **Mini-DP (`1920x1080 @ 165 Hz`)** with **valid Microsoft WHQL signature**, **Secure Boot ON**, **zero cold-boot Code 43**, and **above Unreal Engine's `24.3.1` minimum driver check**!

### Which file to download (`v3.0` — Official Dual-WHQL WDDM 3.1 + Embedded Audio Unlocker)

1. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z)** — **Main edition with Native FSR 4.1.2 INT8 Lite** *(1.31 GB)*
   - **100% Official Microsoft WHQL Kernels (zero Radeon.ID, zero custom certificates):**
     - **WHQL `24.5.1` (`31.0.24033.1003`, WDDM 3.1, `u0403196.inf`)** — **Primary kernel for 95% of PCs:** Mini-DP `165 Hz` (`KMD_EnableDceVmSupport=1`), AM5 (`7000` `164E` / `8000G` `15BF,15C8` / Ryzen `6000` `1681`), Intel, NVIDIA & discrete rigs.
     - **WHQL `22.10.3` (`31.0.12029.4013`, WDDM 3.1, `U0385333.inf`)** — Auto-selected for **AM4 Vega iGPU** rigs (`2200G–5700G`), also supports Mini-DP!
   - **Latest UMD & Adrenalin `26.11.2`:** DX12 SM 6.8 (`amdxc64 8.18.10.0500`), Vulkan 1.4 (`amdvlk64 9.2.10.353`), OpenGL 4.6 (`atio6axx 26.11`), modern DXNAVI DX11 (`amdxn64 9.17.11.0260` from `24.5.1`), ReLive, and full Tuning/OC (Split-ADL + OD8 Bridge + SPPT).
   - **Embedded UEFI Mini-DP Audio Unlocker (`Tools\BC160-Audio-Unlocker` -> Option `[7]`):** Unlocks hidden `PCI 1002:AB38` DisplayPort/HDMI audio at UEFI boot (6.5 KB, MOK-signed + Debian Shim 16.1, **Secure Boot ON**, no VBIOS flash!).
   - **Native FSR 4.1.2 INT8 Lite (Primary DP4a, No OptiScaler) + Updated Tray Switcher (`BC160_FSR4_Tray.exe`):**
     - **Green icon (`4L`)** — FSR 4.1.2 INT8 Lite (primary, singleplayer).
     - **Blue icon (`4F`)** — FSR 4.1.2 INT8 Full (stock Navi2 model, singleplayer).
     - **Red icon (`AC`)** — 100% Stock Signed AMD (anti-cheat safe for PUBG / Fortnite / EAC / BattlEye; instant double-click toggle without reboot).

2. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z)** — **Clean Anti-Cheat Edition (no FSR 4)** *(1.31 GB)*
   - Identical Dual-WHQL WDDM 3.1 driver (`24.5.1` + `22.10.3`), Mini-DP fix, embedded Audio Unlocker `[7]`, UMD & Adrenalin `26.11.2`, Split-ADL, Tuning/SPPT, AM5 BootWake `[8]`, and diagnostics `[9]`, with 100% stock AMD-signed DLLs and automatic Radeon.ID/FSR4 cleanup. Ideal for **EAC / BattlEye / Vanguard / FACEIT**.

3. **Additional Tools (from `v1.4.0`):**
   - **[BC160-Audio-Unlocker-v1.1.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Audio-Unlocker-v1.1.zip)** — Standalone UEFI Mini-DP Audio Unlocker *(already embedded in `v3.0` Option `[7]`!)*.
   - **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/AMD-UMD-Swapper-v1.2.zip)** — Standalone UMD swapper script (~24 KB).
   - **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — Pre-configured OptiScaler for singleplayer games without native FSR 3.1/4.
   - **[BC160-Linux-Unlocker.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Linux-Unlocker.7z)** — Linux DCN/VCN/Audio unlocker.

### How to install `v3.0`

> [!CAUTION]
> **DISCONNECT FROM THE INTERNET** (unplug Ethernet / turn off Wi-Fi) **before running DDU and for the entire installation!**
> Otherwise Windows Update may silently overwrite the AMD driver mid-install. Reconnect **only after installation and reboot**.

1. *(If switching from Radeon.ID or older drivers)* Cleanly uninstall with **DDU** while offline and reboot.
2. Extract the `v3.0` archive to an ASCII path (e.g., `C:\BC160_v3`).
3. Run **`Install_BC160_WHQL_v3.0.bat`** as Administrator and select your language (**Russian** or **English**).
4. Press **`1`** — smart 1-click install auto-detects your platform, binds official WHQL (`24.5.1` or `22.10.3` for AM4 Vega), applies `KMD_EnableDceVmSupport=1`, deploys signed `UMD 26.11.2`, `Adrenalin 26.11.2`, and `SPPT/Tuning` (+ `FSR 4.1.2 Lite` & Tray Switcher in the Lite edition).
5. Reboot once, then reconnect to the internet.
6. *(Optional for Mini-DP cards)* Re-open the installer and press **`[7]`** to unlock **Mini-DP / HDMI Audio (`PCI 1002:AB38`, Secure Boot ON)**.

### Linux: Unlock Display (DCN), Video Codec (VCN) & Mini-DP Audio (1002:AB38)
Unlock disabled DCN (display), VCN (hardware video), and Mini-DP/HDMI Audio (`1002:AB38` via NBIO v2.3 + `systemd` autostart) on Linux in one command:

```bash
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot
```
Check status: `sudo python3 bc160_linux_unlock.py --status`. Audio only: `--audio-only`. Full rollback: `--uninstall`.

### Links & Support / Ссылки и поддержка
- **Author's Telegram:** [@Ex1zeQuat](https://t.me/Ex1zeQuat)
- **Support the project / Поддержать автора:** [Donatty (https://donatty.com/ex1ze923)](https://donatty.com/ex1ze923)
- Use at your own risk. All AMD driver binaries belong to Advanced Micro Devices, Inc. [MIT License](LICENSE)
