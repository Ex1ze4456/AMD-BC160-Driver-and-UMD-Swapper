# AMD BC-160 Driver & UMD Swapper

Готовые драйверы в 1 клик для **AMD BC-160** (и Radeon Pro 5600M) под Windows 10/11 и Linux. Работает со всеми современными играми (DX12, Vulkan 1.4, OpenGL 4.6), **Adrenalin 26.11.2 + запись ReLive**, **Secure Boot ON** и опциональным **FSR 4 без OptiScaler**.

[![Telegram](https://img.shields.io/badge/Telegram-@Ex1zeQuat-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Ex1zeQuat)
[![Release](https://img.shields.io/github/v/release/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper?style=for-the-badge&color=red)](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/latest)

[Русский](#русский) | [English](#english) | [Linux](#linux-разблокировка-видеовыхода-и-кодеков) | [Telegram (@Ex1zeQuat)](https://t.me/Ex1zeQuat)

---

## Русский

### Что скачать

1. **[BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z)** — **основная версия (выбирают почти все)**
   - Ставит весь драйвер целиком + **встроенный быстрый FSR 4** (в играх с FSR 3.1 / FSR 4 он сам появляется в меню настроек без OptiScaler), **Anti-Lag 2** и **генерацию кадров**.
   - Добавляет в трей (рядом с часами) удобный переключатель:
     - **Зелёная иконка** — FSR 4 включён (для одиночных игр).
     - **Красная иконка** — чистый оригинал AMD (для онлайн-игр с античитами: PUBG, Fortnite, Valorant, Apex и т.д.).
     - Переключается правой кнопкой мыши или двойным кликом за секунду, перезагружать ПК не нужно.

2. **[BC160-AllInOne-26.11.2-KMD2210.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210.7z)** — **обычная версия (без FSR 4)**
   - Всё то же самое, но без патчей FSR 4 и переключателя. Удобно, если вы играете в основном в онлайн-игры с античитами и не хотите ничего переключать.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/AMD-UMD-Swapper-v1.2.zip)** — **отдельный скрипт** (~24 КБ)
   - Для тех, кто хочет самостоятельно подкидывать любые будущие версии драйверов AMD поверх уже установленного драйвера.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **готовый OptiScaler с быстрым FSR 4 для RDNA 1**
   - Для одиночных игр, в которых нет нативного FSR 3.1 / FSR 4, но есть DLSS, XeSS или FSR 2.
   - Уже преднастроен (`Fsr4ForceEnableInt8=1`) и содержит оптимизированную версию FSR 4 для BC-160 / RDNA 1: распакуйте в папку с `.exe` игры и запустите `setup_windows.bat`.

### Как установить

> [!IMPORTANT]
> Если раньше стояли другие драйверы AMD, сначала удалите их через **DDU (Display Driver Uninstaller)** и перезагрузите ПК.

1. Распакуйте скачанный архив в любую папку.
2. Запустите **`Install_BC160.bat`** (запросит права администратора).
3. Нажмите **`1`** и `Enter` — всё установится автоматически.
4. Перезагрузите ПК один раз и сбросьте кэш шейдеров в Adrenalin (*Игры → Видеокарта → Сбросить кэш шейдеров*).

### Как это работает (коротко)
- На BC-160 свежие драйверы AMD целиком не работают (дают белый экран), поэтому в сборке стабильная основа сочетается со свежей графикой от **Adrenalin 26.11.2** — новые игры не вылетают и выдают нормальный FPS.
- Подходит для карт **с распаянным видеовыходом** и **без видеовыхода («слепых»)**, в том числе в связке со встройкой **Intel** или **AMD Ryzen** (5600G, 5700G и т.д.).
- **Secure Boot** отключать не нужно.
- Работают **Adrenalin 26.11.2**, **запись ReLive**, **MSI Afterburner** и встроенный патчер **MorePowerTool** (пункт `[6]` в меню).
- В любой момент можно откатиться назад в 1 клик (пункт `[5]`).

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

1. **[BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210-FSR4-RDNA1.7z)** — **Main edition (recommended for most users)**
   - Full 1-click driver + **built-in fast FSR 4** (appears natively in games with FSR 3.1 / FSR 4 without OptiScaler), **Anti-Lag 2**, and **FSR Frame Generation**.
   - Adds a small tray icon next to the clock:
     - **Green icon** — FSR 4 ON (for singleplayer games).
     - **Red icon** — 100% stock signed AMD files (for multiplayer games with anti-cheats like PUBG, Fortnite, Valorant, Apex).
     - Right-click or double-click to switch instantly without rebooting.

2. **[BC160-AllInOne-26.11.2-KMD2210.7z](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/BC160-AllInOne-26.11.2-KMD2210.7z)** — **Standard edition (no FSR 4)**
   - Same full driver with 100% unmodified AMD-signed files and no switcher. Best if you mostly play competitive multiplayer games with strict anti-cheats.

3. **[AMD-UMD-Swapper-v1.2.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/AMD-UMD-Swapper-v1.2.zip)** — **Standalone script** (~24 KB)
   - For advanced users who want to manually swap in any future AMD driver release.

4. **[OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip](https://github.com/Ex1ze4456/AMD-BC160-Driver-and-UMD-Swapper/releases/download/v1.2.0/OptiScaler-0.9.5-FSR4-RDNA1-BC160.zip)** — **Pre-configured OptiScaler with fast RDNA 1 FSR 4**
   - For singleplayer games without native FSR 3.1 / FSR 4 that support DLSS, XeSS, or FSR 2.
   - Pre-configured (`Fsr4ForceEnableInt8=1`) with the optimized BC-160 / RDNA 1 DLL: extract into the game's `.exe` folder and run `setup_windows.bat`.

### How to install

> [!IMPORTANT]
> If you previously had AMD drivers installed, remove them cleanly with **DDU (Display Driver Uninstaller)** and reboot first.

1. Extract the archive to any folder.
2. Run **`Install_BC160.bat`** (will request Administrator rights).
3. Press **`1`** and `Enter` — everything installs automatically.
4. Reboot once and reset Shader Cache in Adrenalin (*Gaming → Graphics → Reset Shader Cache*).

### Key features
- Works on both **display-modded** and **headless ("blind") BC-160** cards, including **Intel** and **AMD Ryzen APU** (5600G, 5700G, etc.) hybrid setups.
- Works with **Secure Boot ON** (no Test Signing required).
- Includes **DX12, Vulkan 1.4, OpenGL 4.6, Adrenalin 26.11.2, Native ReLive recording, MSI Afterburner support, MorePowerTool patcher (`[6]`)**, and **1-click rollback (`[5]`)**.
- Full technical details are included in `README.txt` inside the driver archive.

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
