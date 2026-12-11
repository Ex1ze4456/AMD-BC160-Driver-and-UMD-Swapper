# AMD BC-160 Driver & UMD Swapper

Готовый установщик драйверов для **AMD BC-160** (и Radeon Pro 5600M, Navi 12 `DEV_7360`) под Windows 10/11 и Linux.
Официальные WHQL-ядра `24.5.1` и `22.10.3` (WDDM 3.1), фикс белого экрана на Mini-DP (`KMD_EnableDceVmSupport=1`), UMD и Adrenalin `26.11.2`, анлокер звука по Mini-DP (Secure Boot ON) и сборка с нативным FSR 4.1.2 Lite.

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)
[![Donate](https://img.shields.io/badge/Donate-Donatty-FF6B00?style=for-the-badge&logo=ko-fi&logoColor=white)](https://donatty.com/ex1ze923)

[Русский](#русский) | [English](#english) | [Linux](#linux-видеовыход-dcn-кодеки-vcn-и-звук-mini-dp-1002ab38) | [Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat) | [Поддержать проект (Donatty)](https://donatty.com/ex1ze923)

---

## Русский

### Что скачать (`v3.0`)

1. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z)** — **версия с FSR 4.1.2 Lite** *(1.31 ГБ)*
   - Два официальных ядра Microsoft WHQL без модификации `.sys` и без Radeon.ID:
     - **WHQL `24.5.1` (`31.0.24033.1003`, WDDM 3.1, `u0403196.inf`)** — основное ядро. Работает с Mini-DP (165 Гц), AM5 (`Ryzen 7000 / 8000G`), `Ryzen 6000`, Intel и NVIDIA. Закрывает предупреждение Unreal Engine (`>= 24.3.1`).
     - **WHQL `22.10.3` (`31.0.12029.4013`, WDDM 3.1, `U0385333.inf`)** — ставится автоматически на системы со встройкой AM4 Vega (`2200G–5700G`).
   - Фикс белого экрана на Mini-DP в WDDM 3.1 через параметр реестра `KMD_EnableDceVmSupport = 1`.
   - Подписанные UMD от **Adrenalin `26.11.2`** (DX12 SM 6.8 `8.18.10.0500`, Vulkan 1.4 `9.2.10.353`, OpenGL 4.6) + DXNAVI DX11 из `24.5.1`, Adrenalin `26.11.2`, ReLive, Split-ADL и Tuning/SPPT.
   - Встроенный UEFI-анлокер звука по Mini-DP/HDMI (`PCI 1002:AB38`, Secure Boot ON) — пункт `[7]` в меню установщика.
   - Нативный **FSR 4.1.2 INT8 Lite** (без OptiScaler) + переключатель в трее `BC160_FSR4_Tray.exe` (переключение без перезагрузки):
     - `4L` (зелёная) — FSR 4.1.2 Lite (одиночные игры).
     - `4F` (синяя) — FSR 4.1.2 Full (одиночные игры).
     - `AC` (красная) — стоковые подписанные DLL AMD (для игр с античитами: PUBG, Fortnite, EAC, BattlEye).

2. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z)** — **обычная версия (без FSR 4)** *(1.31 ГБ)*
   - Тот же состав (`24.5.1` + `22.10.3`, фикс Mini-DP, UMD/Adrenalin `26.11.2`, Tuning/SPPT, анлокер звука `[7]`, AM5 BootWake `[8]`, диагностика `[9]`), без патчей FSR 4. Подходит для постоянного онлайна с античитами.

3. **Отдельные утилиты (в релизе `v1.4.0`):**
   - [BC160-Audio-Unlocker-v1.1.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Audio-Unlocker-v1.1.zip) — отдельный UEFI-анлокер звука *(в `v3.0` уже встроен в пункт `[7]`)*.
   - [AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/AMD-UMD-Swapper-v1.2.zip) — отдельный скрипт для ручной замены UMD.
   - [OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip) — OptiScaler для игр без нативного FSR 3.1/4.
   - [BC160-Linux-Unlocker.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Linux-Unlocker.7z) — скрипт разблокировки под Linux.

### Установка

> [!CAUTION]
> Отключите интернет (LAN / Wi-Fi) перед удалением старых драйверов и до конца установки, чтобы Windows Update не подтянул свой драйвер в фоне.

1. Если раньше стояли другие драйверы AMD или Radeon.ID, удалите их через **DDU** (без интернета) и перезагрузите ПК.
2. Распакуйте архив в папку без русских символов (например, `C:\BC160_v3`).
3. Запустите **`Install_BC160_WHQL_v3.0.bat`** от имени администратора.
4. Выберите **`[1]`** — установщик определит конфигурацию, поставит ядро (`24.5.1` или `22.10.3`), пропишет `KMD_EnableDceVmSupport=1`, поставит UMD `26.11.2`, Adrenalin и Tuning/SPPT.
5. Перезагрузите ПК, после чего можно включать интернет.
6. Если нужен звук по Mini-DP/HDMI — откройте установщик и выберите пункт **`[7]`**.

### Изменения в `v3.0`
- Убран белый экран на Mini-DP в ядрах WDDM 3.1 через ключ реестра `KMD_EnableDceVmSupport = 1`.
- Переход на официальные WHQL-ядра `24.5.1` (`31.0.24033.1003`) и `22.10.3` (`31.0.12029.4013`) — отказ от Radeon.ID, старого `22.Q2` (WDDM 3.0) и проблемного `25.3.1` (белый экран и Код 43 на холодном старте).
- В меню установщика добавлен встроенный анлокер звука `BC160-Audio-Unlocker` (пункт `[7]`) и отображение статуса `1002:AB38`.
- Обновлён `BC160_FSR4_Tray.exe` под службу `amduw23g` ядра `24.5.1` (`31.0.24033.*`), добавлен пункт `[F]` и `Toggle_FSR4.bat`.
- Убраны конфликты с MPO/HAGS (оставлен сток Windows), в пункте `[5]` можно отключить `OD8 Bridge`.

### Совместимость (Windows 10/11)

| Конфигурация / видеовыход | Ядро в `v3.0` | Примечание |
|---|---|---|
| **BC-160 с Mini-DP** | `WHQL 24.5.1` | 1920x1080 @ 165 Гц, фикс `KMD_EnableDceVmSupport=1`, звук через пункт `[7]`. |
| **Intel iGPU (Haswell+ / Skylake+ / Iris Xe)** | `WHQL 24.5.1` | Hybrid ON, без конфликтов драйверов. |
| **NVIDIA (Kepler / Maxwell / Pascal / Turing+)** | `WHQL 24.5.1` | `GT 1030`, `GTX 750/1050+`, `GT 710/730 (Kepler)` на драйвере 470+. |
| **AMD AM5 (`7000 / 8000G`) и `Ryzen 6000`** | `WHQL 24.5.1` | ID `164E / 15BF / 15C8 / 1681` есть в `u0403196.inf`, автоустановка BootWake (`[8]`). В BIOS: Above 4G=ON, CSM=OFF, ReBAR=OFF. |
| **AMD AM4 Vega (`2200G–5700G`)** | `WHQL 22.10.3` | Автовыбор (в `24.5.1-rdna` нет Vega). |
| **NVIDIA Fermi (391.35) / AMD HD 5000–6000** | Не подходит | Нет нормального DX12/Vulkan passthrough. |

### Linux: видеовыход (DCN), кодеки (VCN) и звук Mini-DP (1002:AB38)
Скрипт **[`Linux/bc160_linux_unlock.py`](Linux/bc160_linux_unlock.py)** разблокирует DCN, VCN и аудиоконтроллер `1002:AB38`, обновляет `initramfs` и загрузчик:

```bash
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot
```
Статус: `--status`. Только звук: `--audio-only`. Откат: `--uninstall`.

---

## English

### Downloads (`v3.0`)

1. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-FSR4-Lite-v3.0.7z)** — **FSR 4.1.2 Lite edition** *(1.31 GB)*
   - Official unmodified Microsoft WHQL kernels (no Radeon.ID, no custom certificates):
     - **WHQL `24.5.1` (`31.0.24033.1003`, WDDM 3.1, `u0403196.inf`)** — primary kernel for Mini-DP (`165 Hz`), AM5 (`7000 / 8000G`), `Ryzen 6000`, Intel, and NVIDIA. Passes Unreal Engine `>= 24.3.1` checks.
     - **WHQL `22.10.3` (`31.0.12029.4013`, WDDM 3.1, `U0385333.inf`)** — auto-selected for AM4 Vega iGPUs (`2200G–5700G`).
   - Fixes the WDDM 3.1 Mini-DP white screen on Navi 12 via `KMD_EnableDceVmSupport = 1`.
   - Signed **Adrenalin `26.11.2`** UMD (DX12 SM 6.8, Vulkan 1.4, OpenGL 4.6) + DXNAVI DX11 from `24.5.1`, Adrenalin `26.11.2`, ReLive, Split-ADL, and Tuning/SPPT.
   - Built-in UEFI Mini-DP/HDMI Audio Unlocker (`PCI 1002:AB38`, Secure Boot ON) under Option `[7]`.
   - Native **FSR 4.1.2 INT8 Lite** (no OptiScaler) + tray switcher `BC160_FSR4_Tray.exe` (`4L` Lite / `4F` Full / `AC` Stock AMD for anti-cheat games, no reboot required).

2. **[BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v3.0/BC160-WHQL-AllInOne-26.11.2-DualKMD-WDDM31-v3.0.7z)** — **Standard edition (no FSR 4)** *(1.31 GB)*
   - Same driver stack and tools without FSR 4 patches. Best suited for EAC / BattlEye / Vanguard multiplayer.

3. **Additional tools (`v1.4.0`):**
   - [BC160-Audio-Unlocker-v1.1.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Audio-Unlocker-v1.1.zip) — standalone UEFI audio unlocker *(already included in `v3.0` Option `[7]`)*.
   - [AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/AMD-UMD-Swapper-v1.2.zip) — standalone UMD swapper script.
   - [OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip) — OptiScaler for games without native FSR 3.1/4.
   - [BC160-Linux-Unlocker.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.4.0/BC160-Linux-Unlocker.7z) — Linux DCN/VCN/Audio unlocker.

### Installation

> [!CAUTION]
> Disconnect from the internet before running DDU and until installation + reboot are finished, so Windows Update does not overwrite the driver.

1. Remove existing AMD / Radeon.ID drivers with **DDU** while offline and reboot.
2. Extract the archive to an ASCII path (e.g., `C:\BC160_v3`).
3. Run **`Install_BC160_WHQL_v3.0.bat`** as Administrator and select **`[1]`**.
4. Reboot once, then reconnect to the internet.
5. Optional (Mini-DP audio): open the installer and select **`[7]`**.

### Linux: Display (DCN), Video (VCN) & Mini-DP Audio (1002:AB38)
```bash
curl -LO https://raw.githubusercontent.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/main/Linux/bc160_linux_unlock.py
sudo python3 bc160_linux_unlock.py
sudo reboot
```
Status: `--status`. Audio only: `--audio-only`. Rollback: `--uninstall`.

### Links & Support / Ссылки и поддержка
- **Telegram:** [@Ex1zeQuat](https://t.me/Ex1zeQuat)
- **Donate:** [Donatty (https://donatty.com/ex1ze923)](https://donatty.com/ex1ze923)
- Use at your own risk. All AMD driver binaries belong to Advanced Micro Devices, Inc. [MIT License](LICENSE)
