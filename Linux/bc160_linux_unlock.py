#!/usr/bin/env python3
"""
AMD BC-160 (Navi 12 / 1002:7360) Linux DCN (Display), VCN (Video) & DP Audio (1002:AB38) Unlocker
by @Ex1zeQuat

Что делает скрипт:
  1. Находит BC-160 на шине PCI (1002:7360), пробуждает из Runtime PM и дампит IP Discovery из VRAM.
  2. Разблокирует DMU/DCN (hw_id=271, видеовыход) и VCN (hw_id=12, аппаратный декодер/энкодер)
     в таблицах IP_DISCOVERY и HARVEST_INFO, пересчитывая все контрольные суммы.
  3. Сохраняет пропатченный /lib/firmware/amdgpu/ip_discovery.bin (и бэкап оригинала).
  4. Автоматически вшивает ip_discovery.bin в initramfs (initramfs-tools / mkinitcpio / dracut).
  5. Автоматически добавляет amdgpu.discovery=2 в загрузчик (GRUB2 / systemd-boot / kernelstub / Limine).
  6. [NEW v1.4.0] Разблокирует встроенный HDMI/DP аудиоконтроллер AMD BC-160 (PCI 1002:AB38)
     через летучие регистры NBIO v2.3 (PCIEP_STRAP_MISC + RCC_BIF_STRAP0 + RCC_DEV0_EPF1_STRAP0)
     и ставит systemd-сервис авторазлока при каждом запуске Linux (без прошивки VBIOS!).

Использование:
  sudo python3 bc160_linux_unlock.py              # Полная установка (DCN + VCN + DP Audio)
  sudo python3 bc160_linux_unlock.py --audio-only # Только живой разлок DP Audio (1002:AB38) + systemd
  sudo python3 bc160_linux_unlock.py --no-audio   # Только DCN + VCN (без разлока аудио)
  sudo python3 bc160_linux_unlock.py --status     # Проверить текущее состояние DCN/VCN/Audio и загрузчика
  sudo python3 bc160_linux_unlock.py --uninstall  # Полный откат всех изменений
  sudo python3 bc160_linux_unlock.py --dump-only  # Только сдампить и пропатчить ip_discovery.bin
"""

from __future__ import annotations

import argparse
import glob
import mmap
import os
import re
import shlex
import shutil
import struct
import subprocess
import sys
from pathlib import Path
from typing import Optional

VENDOR_ID = "0x1002"
DEVICE_ID = "0x7360"  # AMD BC-160 (Navi 12)
TARGET_HW_IDS = {271, 12}  # 271 = DMU/DCN (дисплей), 12 = VCN (видеодекодер/энкодер)
HW_ID_NAMES = {271: "DMU/DCN (Display)", 12: "VCN (Video Encode/Decode)"}

OUT_PATH = "/lib/firmware/amdgpu/ip_discovery.bin"
BACKUP_DIR = "/var/backups/bc160"
BACKUP_ORIG = os.path.join(BACKUP_DIR, "ip_discovery.orig.bin")
MAX_KERNEL_DISCOVERY_SIZE = 10240
KERNEL_ARG = "amdgpu.discovery=2"

MKINITCPIO_CONF = "/etc/mkinitcpio.conf.d/99-bc160-discovery.conf"
DRACUT_CONF = "/etc/dracut.conf.d/99-bc160-discovery.conf"
INITRAMFS_HOOK = "/etc/initramfs-tools/hooks/bc160-discovery"
AUDIO_HELPER_PATH = "/usr/local/sbin/bc160-audio-unlock.py"
AUDIO_SERVICE_PATH = "/etc/systemd/system/bc160-audio-unlock.service"
AUDIO_DEVICE_ID = "0xab38"


def run_cmd(cmd: list[str], check: bool = True) -> subprocess.CompletedProcess:
    print(f"[*] Выполняю: {' '.join(shlex.quote(c) for c in cmd)}")
    res = subprocess.run(cmd, text=True, capture_output=True)
    if res.stdout.strip():
        for line in res.stdout.strip().splitlines()[-8:]:
            print(f"    {line}")
    if res.returncode != 0 and res.stderr.strip():
        for line in res.stderr.strip().splitlines()[-8:]:
            print(f"    [stderr] {line}")
    if check and res.returncode != 0:
        raise RuntimeError(f"Команда завершилась с кодом {res.returncode}: {' '.join(cmd)}")
    return res


def require_root() -> None:
    if os.geteuid() != 0:
        raise RuntimeError("Запустите скрипт от root (например: sudo python3 bc160_linux_unlock.py)")


def find_bc160() -> str:
    for dev in sorted(glob.glob("/sys/bus/pci/devices/*")):
        try:
            with open(os.path.join(dev, "vendor")) as fv, open(os.path.join(dev, "device")) as fd:
                if fv.read().strip().lower() == VENDOR_ID and fd.read().strip().lower() == DEVICE_ID:
                    return dev
        except OSError:
            continue
    raise RuntimeError(f"Видеокарта BC-160 ({VENDOR_ID}:{DEVICE_ID}) не найдена на шине PCI")


def dump_vram_discovery(dev_path: str) -> bytearray:
    pm_path = os.path.join(dev_path, "power", "control")
    orig_pm = None
    if os.path.exists(pm_path):
        try:
            orig_pm = Path(pm_path).read_text().strip()
            if orig_pm != "on":
                Path(pm_path).write_text("on\n")
        except OSError:
            orig_pm = None

    try:
        try:
            with open(os.path.join(dev_path, "enable"), "w") as fe:
                fe.write("1")
        except OSError:
            pass

        res5 = os.path.join(dev_path, "resource5")
        if not os.path.exists(res5):
            raise RuntimeError(f"Не найден MMIO BAR5 ({res5}). Убедитесь, что BC-160 инициализирована BIOS.")

        try:
            f = open(res5, "r+b")
        except PermissionError as exc:
            raise RuntimeError(
                f"Нет доступа к {res5} (PermissionError).\n"
                "Возможная причина: включён Secure Boot / Kernel Lockdown (integrity).\n"
                "Отключите Secure Boot в BIOS на время первого дампа или передайте готовый дамп через --input."
            ) from exc

        with f:
            mm = mmap.mmap(f.fileno(), 524288)
            try:
                def rreg32(reg: int) -> int:
                    return struct.unpack("<I", mm[reg * 4 : reg * 4 + 4])[0]

                def wreg32(reg: int, val: int) -> None:
                    mm[reg * 4 : reg * 4 + 4] = struct.pack("<I", val)

                vram_mb = rreg32(0x0DE3)  # RCC_CONFIG_MEMSIZE
                if vram_mb == 0xFFFFFFFF:
                    raise RuntimeError(
                        "Карта вернула 0xFFFFFFFF при чтении MMIO (вероятно, спит в D3cold/BACO).\n"
                        "Попробуйте временно загрузиться с amdgpu.runpm=0 и повторить скрипт."
                    )
                if vram_mb == 0 or vram_mb > 32768:
                    vram_mb = 8192

                vram_size = vram_mb << 20
                start_addr = vram_size - 65536
                print(f"[*] Дамп IP Discovery из VRAM ({dev_path}, VRAM={vram_mb} MB, offset=0x{start_addr:X})...")
                raw = bytearray()
                for addr in range(start_addr, vram_size, 4):
                    wreg32(0x0000, (addr & 0x7FFFFFFF) | 0x80000000)  # mmMM_INDEX
                    wreg32(0x0006, addr >> 31)                        # mmMM_INDEX_HI
                    raw.extend(struct.pack("<I", rreg32(0x0001)))     # mmMM_DATA
                return raw
            finally:
                mm.close()
    finally:
        if orig_pm and orig_pm != "on":
            try:
                Path(pm_path).write_text(orig_pm + "\n")
            except OSError:
                pass


def find_die_offset(data: bytearray, t0_off: int, t0_size: int) -> int:
    # Проверяем стандартные поля смещения die_info (14 и 16 байт от начала таблицы 0)
    for rel in (14, 16):
        if t0_off + rel + 4 <= len(data):
            die_id, candidate = struct.unpack_from("<HH", data, t0_off + rel)
            if die_id == 0 and t0_off < candidate < t0_off + t0_size:
                _, num_ips = struct.unpack_from("<HH", data, candidate)
                if 10 <= num_ips <= 64:
                    return candidate
    # Резервный поиск по структуре заголовка die
    for off in range(t0_off + 16, min(t0_off + 128, len(data) - 4), 2):
        die_id, num_ips = struct.unpack_from("<HH", data, off)
        if die_id == 0 and 15 <= num_ips <= 50:
            return off
    raise RuntimeError("Не удалось определить die_offset в таблице IP_DISCOVERY")


def patch_discovery(raw_data: bytearray) -> bytearray:
    data = bytearray(raw_data)
    if len(data) < 64:
        raise RuntimeError(f"Слишком маленький буфер IP Discovery: {len(data)} байт")

    sig, vmaj, vmin, b_chk, b_size = struct.unpack_from("<IHHHH", data, 0)
    if sig != 0x28211407:
        raise RuntimeError(f"Неверная сигнатура IP Discovery: {hex(sig)} (ожидалось 0x28211407)")
    if b_size == 0 or b_size > len(data):
        raise RuntimeError(f"Некорректный binary_size в заголовке: {b_size}")

    print(f"[+] Найдена валидная таблица IP Discovery v{vmaj}.{vmin} (binary_size={b_size} байт)")

    t0_off, t0_chk, t0_size, _ = struct.unpack_from("<HHHH", data, 12)
    t2_off, t2_chk, t2_size, _ = struct.unpack_from("<HHHH", data, 28)

    # Определяем точные границы подсчёта заводских контрольных сумм до патча
    t0_sum_start = next(
        (s for s in range(t0_off, min(t0_off + 16, len(data))) if (sum(data[s : t0_off + t0_size]) & 0xFFFF) == t0_chk),
        None,
    )
    t2_sum_start = (
        next(
            (s for s in range(t2_off, min(t2_off + 16, len(data))) if (sum(data[s : t2_off + t2_size]) & 0xFFFF) == t2_chk),
            None,
        )
        if (t2_off > 0 and t2_size > 0)
        else None
    )
    b_sum_start = next(
        (s for s in range(4, 16) if (sum(data[s:b_size]) & 0xFFFF) == b_chk),
        None,
    )

    die_offset = find_die_offset(data, t0_off, t0_size)
    _, num_ips = struct.unpack_from("<HH", data, die_offset)
    cur = die_offset + 4

    delta_t0 = 0
    unlocked = []
    for _ in range(num_ips):
        hw_id, inst, num_base, maj, min_v, rev, flags = struct.unpack_from("<HBBBBBB", data, cur)
        if hw_id in TARGET_HW_IDS:
            label = HW_ID_NAMES.get(hw_id, str(hw_id))
            if flags & 0x0F:
                new_flags = flags & ~0x0F  # обнуляем 4-битное поле harvest (бит 0..3)
                delta_t0 += flags - new_flags
                data[cur + 7] = new_flags
                unlocked.append(hw_id)
                print(f"[+] IP_DISCOVERY: разблокирован {label} hw_id={hw_id} inst={inst} (v{maj}.{min_v}.{rev}), flags {hex(flags)} -> {hex(new_flags)}")
            else:
                print(f"[=] IP_DISCOVERY: {label} hw_id={hw_id} inst={inst} (v{maj}.{min_v}.{rev}) уже разблокирован (flags={hex(flags)})")
        cur += 8 + num_base * 4

    # Очищаем блокировки этих же блоков в таблице HARVEST_INFO и уплотняем список
    # (важно: amdgpu_discovery.c прерывает чтение HARVEST_INFO при встрече hw_id == 0!)
    if t2_off > 0 and t2_size > 8:
        max_entries = (t2_size - 8) // 4
        kept_entries = []
        removed_count = 0
        for i in range(max_entries):
            e_off = t2_off + 8 + i * 4
            h_hwid, h_inst, h_res = struct.unpack_from("<HBB", data, e_off)
            if h_hwid == 0:
                continue
            if h_hwid in TARGET_HW_IDS:
                label = HW_ID_NAMES.get(h_hwid, str(h_hwid))
                print(f"[+] HARVEST_INFO: удалена блокировка {label} (hw_id={h_hwid}, inst={h_inst})")
                removed_count += 1
            else:
                kept_entries.append((h_hwid, h_inst, h_res))

        if removed_count > 0:
            for i in range(max_entries):
                e_off = t2_off + 8 + i * 4
                if i < len(kept_entries):
                    struct.pack_into("<HBB", data, e_off, *kept_entries[i])
                else:
                    struct.pack_into("<HBB", data, e_off, 0, 0, 0)

    # Пересчитываем контрольные суммы (сначала таблицы, затем общий заголовок)
    new_t0_chk = (
        (sum(data[t0_sum_start : t0_off + t0_size]) & 0xFFFF)
        if t0_sum_start is not None
        else ((t0_chk - delta_t0) & 0xFFFF)
    )
    struct.pack_into("<H", data, 14, new_t0_chk)

    if t2_off > 0 and t2_size > 0:
        if t2_sum_start is not None:
            new_t2_chk = sum(data[t2_sum_start : t2_off + t2_size]) & 0xFFFF
            struct.pack_into("<H", data, 30, new_t2_chk)
        else:
            new_t2_chk = sum(data[t2_off : t2_off + t2_size]) & 0xFFFF
            struct.pack_into("<H", data, 30, new_t2_chk)

    new_b_chk = (
        (sum(data[b_sum_start:b_size]) & 0xFFFF)
        if b_sum_start is not None
        else (sum(data[10:b_size]) & 0xFFFF)
    )
    struct.pack_into("<H", data, 8, new_b_chk)

    # Самопроверка пересчитанной контрольной суммы
    verify_start = b_sum_start if b_sum_start is not None else 10
    assert (sum(data[verify_start:b_size]) & 0xFFFF) == new_b_chk, "Ошибка проверки контрольной суммы binary_checksum!"

    out_len = max(MAX_KERNEL_DISCOVERY_SIZE, b_size)
    return data[: min(out_len, len(data))]


def install_initramfs() -> list[str]:
    updated = []

    # 1. Arch / CachyOS / EndeavourOS / Manjaro (mkinitcpio)
    if shutil.which("mkinitcpio") and os.path.exists("/etc/mkinitcpio.conf"):
        os.makedirs(os.path.dirname(MKINITCPIO_CONF), exist_ok=True)
        Path(MKINITCPIO_CONF).write_text(f"# Added by bc160_linux_unlock.py\nFILES+=({OUT_PATH})\n")
        print(f"[+] Создан конфиг mkinitcpio: {MKINITCPIO_CONF}")
        run_cmd(["mkinitcpio", "-P"])
        updated.append("mkinitcpio")

    # 2. Debian / Ubuntu / Mint / Pop!_OS (initramfs-tools)
    elif shutil.which("update-initramfs") and os.path.isdir("/etc/initramfs-tools/hooks"):
        hook_body = (
            "#!/bin/sh\n"
            "PREREQ=\"\"\n"
            "prereqs() { echo \"$PREREQ\"; }\n"
            "case \"$1\" in prereqs) prereqs; exit 0;; esac\n"
            ". /usr/share/initramfs-tools/hook-functions\n"
            f"if [ -f {OUT_PATH} ]; then\n"
            f"    copy_file firmware {OUT_PATH}\n"
            "fi\n"
        )
        Path(INITRAMFS_HOOK).write_text(hook_body)
        os.chmod(INITRAMFS_HOOK, 0o755)
        print(f"[+] Создан hook initramfs-tools: {INITRAMFS_HOOK}")
        run_cmd(["update-initramfs", "-u", "-k", "all"])
        updated.append("initramfs-tools")

    # 3. Fedora / Nobara / openSUSE / EndeavourOS-dracut (dracut)
    elif shutil.which("dracut"):
        os.makedirs(os.path.dirname(DRACUT_CONF), exist_ok=True)
        Path(DRACUT_CONF).write_text(f'# Added by bc160_linux_unlock.py\ninstall_items+=" {OUT_PATH} "\n')
        print(f"[+] Создан конфиг dracut: {DRACUT_CONF}")
        run_cmd(["dracut", "--regenerate-all", "--force"])
        updated.append("dracut")

    if not updated:
        print("[!] Не найден mkinitcpio / initramfs-tools / dracut — убедитесь вручную, что")
        print(f"    {OUT_PATH} попадает в ваш initramfs!")
    return updated


def uninstall_initramfs() -> None:
    rebuilt = False
    if os.path.exists(MKINITCPIO_CONF):
        os.remove(MKINITCPIO_CONF)
        print(f"[-] Удалён {MKINITCPIO_CONF}")
        if shutil.which("mkinitcpio"):
            run_cmd(["mkinitcpio", "-P"], check=False)
            rebuilt = True
    if os.path.exists(DRACUT_CONF):
        os.remove(DRACUT_CONF)
        print(f"[-] Удалён {DRACUT_CONF}")
        if shutil.which("dracut"):
            run_cmd(["dracut", "--regenerate-all", "--force"], check=False)
            rebuilt = True
    if os.path.exists(INITRAMFS_HOOK):
        os.remove(INITRAMFS_HOOK)
        print(f"[-] Удалён {INITRAMFS_HOOK}")
        if shutil.which("update-initramfs"):
            run_cmd(["update-initramfs", "-u", "-k", "all"], check=False)
            rebuilt = True
    if not rebuilt:
        print("[=] Конфигов initramfs от скрипта не найдено.")


def _edit_cmdline_tokens(line: str, add: bool) -> str:
    tokens = line.split()
    tokens = [t for t in tokens if not t.startswith("amdgpu.discovery=")]
    if add:
        tokens.append(KERNEL_ARG)
    return " ".join(tokens)


def configure_bootloader(enable: bool) -> list[str]:
    touched = []

    # 0. Immutable OS (Fedora Silverblue / Bazzite / Kinoite) -> rpm-ostree
    if shutil.which("rpm-ostree") and os.path.exists("/run/ostree-booted"):
        flag = "--append-if-missing" if enable else "--delete-if-present"
        run_cmd(["rpm-ostree", "kargs", f"{flag}={KERNEL_ARG}"], check=False)
        touched.append("rpm-ostree")
        return touched

    # 1. Pop!_OS kernelstub
    if shutil.which("kernelstub") and os.path.exists("/etc/kernelstub/configuration"):
        arg_flag = "-a" if enable else "-d"
        run_cmd(["kernelstub", arg_flag, KERNEL_ARG], check=False)
        touched.append("kernelstub")

    # 1b. Fedora / Nobara / RHEL grubby (BLS)
    if shutil.which("grubby") and os.path.isdir("/boot/loader/entries"):
        g_flag = f"--args={KERNEL_ARG}" if enable else f"--remove-args={KERNEL_ARG}"
        run_cmd(["grubby", "--update-kernel=ALL", g_flag], check=False)
        touched.append("grubby (BLS)")

    # 2. GRUB2 (/etc/default/grub)
    grub_default = Path("/etc/default/grub")
    if grub_default.exists():
        os.makedirs(BACKUP_DIR, exist_ok=True)
        bak = Path(BACKUP_DIR) / "grub.default.bak"
        if enable and not bak.exists():
            shutil.copy2(grub_default, bak)

        text = grub_default.read_text(encoding="utf-8", errors="ignore")
        pattern = re.compile(r'^(GRUB_CMDLINE_LINUX_DEFAULT=)(["\'])(.*?)(\2)\s*$', re.MULTILINE)
        match = pattern.search(text)
        if match:
            old_val = match.group(3)
            new_val = _edit_cmdline_tokens(old_val, enable)
            new_line = f"{match.group(1)}{match.group(2)}{new_val}{match.group(4)}"
            new_text = text[: match.start()] + new_line + text[match.end() :]
        elif enable:
            new_text = text.rstrip("\n") + f'\nGRUB_CMDLINE_LINUX_DEFAULT="{KERNEL_ARG}"\n'
        else:
            new_text = text

        if new_text != text:
            grub_default.write_text(new_text, encoding="utf-8")
            print(f"[+] Обновлён /etc/default/grub ({'добавлен' if enable else 'удалён'} {KERNEL_ARG})")

        # Пересборка grub.cfg
        if shutil.which("update-grub"):
            run_cmd(["update-grub"])
            touched.append("GRUB2 (update-grub)")
        elif shutil.which("grub-mkconfig") and os.path.isdir("/boot/grub"):
            run_cmd(["grub-mkconfig", "-o", "/boot/grub/grub.cfg"])
            touched.append("GRUB2 (grub-mkconfig)")
        elif shutil.which("grub2-mkconfig"):
            for target in ("/boot/grub2/grub.cfg", "/boot/efi/EFI/fedora/grub.cfg"):
                if os.path.exists(target):
                    run_cmd(["grub2-mkconfig", "-o", target])
                    touched.append(f"GRUB2 ({target})")

    # 3. systemd-boot (/etc/kernel/cmdline + loader/entries/*.conf)
    sd_entries = []
    for base in ("/boot/loader/entries", "/efi/loader/entries", "/boot/efi/loader/entries"):
        if os.path.isdir(base):
            sd_entries.extend(sorted(glob.glob(os.path.join(base, "*.conf"))))

    etc_cmdline = Path("/etc/kernel/cmdline")
    if etc_cmdline.exists():
        old_c = etc_cmdline.read_text(encoding="utf-8").strip()
        new_c = _edit_cmdline_tokens(old_c, enable)
        if new_c != old_c:
            etc_cmdline.write_text(new_c + "\n", encoding="utf-8")
            print(f"[+] Обновлён /etc/kernel/cmdline ({'добавлен' if enable else 'удалён'} {KERNEL_ARG})")
            touched.append("/etc/kernel/cmdline")

    if sd_entries:
        edited_entries = 0
        for entry in sd_entries:
            p = Path(entry)
            lines = p.read_text(encoding="utf-8", errors="ignore").splitlines()
            changed = False
            new_lines = []
            for ln in lines:
                if ln.startswith("options "):
                    rest = ln[len("options ") :].strip()
                    new_rest = _edit_cmdline_tokens(rest, enable)
                    if new_rest != rest:
                        changed = True
                    new_lines.append("options " + new_rest)
                else:
                    new_lines.append(ln)
            if changed:
                p.write_text("\n".join(new_lines) + "\n", encoding="utf-8")
                edited_entries += 1
        if edited_entries:
            print(f"[+] Обновлено записей systemd-boot: {edited_entries}")
            touched.append(f"systemd-boot ({edited_entries} entries)")

    # 4. Limine (/boot/limine.conf, /boot/limine/limine.conf, /etc/default/limine)
    for lim_path in ("/etc/default/limine", "/boot/limine.conf", "/boot/limine/limine.conf", "/efi/limine/limine.conf"):
        lp = Path(lim_path)
        if not lp.exists():
            continue
        lines = lp.read_text(encoding="utf-8", errors="ignore").splitlines()
        changed = False
        new_lines = []
        for ln in lines:
            m = re.match(r'^(\s*(?:KERNEL_CMDLINE(?:\[default\])?\+?=|cmdline:\s*))(["\']?)(.*?)(\2)\s*$', ln)
            if m:
                new_val = _edit_cmdline_tokens(m.group(3), enable)
                if new_val != m.group(3):
                    changed = True
                new_lines.append(f"{m.group(1)}{m.group(2)}{new_val}{m.group(4)}")
            else:
                new_lines.append(ln)
        if changed:
            lp.write_text("\n".join(new_lines) + "\n", encoding="utf-8")
            print(f"[+] Обновлён Limine конфиг: {lim_path}")
            touched.append(f"Limine ({lim_path})")
            if shutil.which("limine-mkinitcpio"):
                run_cmd(["limine-mkinitcpio"], check=False)

    if not touched:
        print(f"[!] Загрузчик не определён автоматически. Добавьте вручную параметр ядра: {KERNEL_ARG}")
    return touched


def find_bc160_audio() -> Optional[str]:
    for dev in sorted(glob.glob("/sys/bus/pci/devices/*")):
        try:
            with open(os.path.join(dev, "vendor")) as fv, open(os.path.join(dev, "device")) as fd:
                if fv.read().strip().lower() == VENDOR_ID and fd.read().strip().lower() == AUDIO_DEVICE_ID:
                    return dev
        except OSError:
            continue
    return None


def unlock_dp_audio_live(dev_path: str) -> bool:
    """Разблокирует PCIe Function 1 (1002:AB38, HDMI/DP Audio) на Navi 12 через NBIO v2.3 BAR5."""
    pm_path = os.path.join(dev_path, "power", "control")
    orig_pm = None
    if os.path.exists(pm_path):
        try:
            orig_pm = Path(pm_path).read_text().strip()
            if orig_pm != "on":
                Path(pm_path).write_text("on\n")
        except OSError:
            orig_pm = None

    try:
        res5 = os.path.join(dev_path, "resource5")
        if not os.path.exists(res5):
            print(f"[!] Не найден MMIO BAR5 ({res5}) — разлок DP Audio пропущен.")
            return False

        with open(res5, "r+b") as f:
            mm = mmap.mmap(f.fileno(), 524288)
            try:
                def rreg32(reg_dw: int) -> int:
                    return struct.unpack_from("<I", mm, reg_dw * 4)[0]

                def wreg32(reg_dw: int, val: int) -> None:
                    struct.pack_into("<I", mm, reg_dw * 4, val & 0xFFFFFFFF)

                # Защита: проверяем якорь RCC_DEV0_EPF0_STRAP0 (0x0D31 == BAR5+0x34C4)
                epf0 = rreg32(0x0D31)
                if (epf0 & 0xFFFF) != 0x7360:
                    print(f"[!] Якорь NBIO RCC_DEV0_EPF0_STRAP0=0x{epf0:08X} (ожидалось 0x....7360) — пропуск аудио.")
                    return False

                # 1. RCC_DEV0_EPF1_STRAP0 (0x0D3A == BAR5+0x34E8): STRAP_FUNC_EN_DEV0_F1 (бит 28)
                epf1 = rreg32(0x0D3A)
                new_epf1 = epf1 | 0x10000000
                if (new_epf1 & 0xFFFF) == 0:
                    new_epf1 = (new_epf1 & 0xFFFF0000) | 0xAB38
                if new_epf1 != epf1:
                    wreg32(0x0D3A, new_epf1)

                # 2. PCIEP_STRAP_MISC (0x0D73 == BAR5+0x35CC): STRAP_MULTI_FUNC_EN (бит 10)
                misc = rreg32(0x0D73)
                if (misc & 0x00000400) == 0:
                    wreg32(0x0D73, misc | 0x00000400)

                # 3. RCC_BIF_STRAP0 (0x0D20 == BAR5+0x3480): STRAP_AUD_PIN (биты 19:18)
                bif0 = rreg32(0x0D20)
                if (bif0 & 0x000C0000) == 0:
                    wreg32(0x0D20, bif0 | 0x00040000)

                print(f"[+] NBIO v2.3 DP Audio разблокирован: EPF1=0x{rreg32(0x0D3A):08X}, MISC=0x{rreg32(0x0D73):08X}, BIF0=0x{rreg32(0x0D20):08X}")
            finally:
                mm.close()

        # Рескан шины PCIe чтобы ядро сразу подхватило 1002:AB38 (snd_hda_intel)
        try:
            Path("/sys/bus/pci/rescan").write_text("1\n")
        except OSError:
            pass

        aud = find_bc160_audio()
        if aud:
            print(f"[+] Аудиоконтроллер BC-160 (1002:AB38) активен на шине PCIe: {aud}")
            return True
        print("[!] Страпы записаны, но 1002:AB38 пока не виден (появится после перезагрузки/systemd).")
        return True
    finally:
        if orig_pm and orig_pm != "on":
            try:
                Path(pm_path).write_text(orig_pm + "\n")
            except OSError:
                pass


def install_audio_systemd_service() -> bool:
    """Устанавливает systemd-сервис авторазлока DP Audio (1002:AB38) при каждой загрузке Linux."""
    helper_code = (
        "#!/usr/bin/env python3\n"
        "import glob, mmap, os, struct\n"
        "from pathlib import Path\n"
        "for dev in sorted(glob.glob('/sys/bus/pci/devices/*')):\n"
        "    try:\n"
        "        v = Path(dev, 'vendor').read_text().strip().lower()\n"
        "        d = Path(dev, 'device').read_text().strip().lower()\n"
        "        if v != '0x1002' or d != '0x7360':\n"
        "            continue\n"
        "        pm = Path(dev, 'power', 'control')\n"
        "        if pm.exists():\n"
        "            try: pm.write_text('on\\n')\n"
        "            except OSError: pass\n"
        "        with open(os.path.join(dev, 'resource5'), 'r+b') as f:\n"
        "            mm = mmap.mmap(f.fileno(), 524288)\n"
        "            try:\n"
        "                r = lambda dw: struct.unpack_from('<I', mm, dw * 4)[0]\n"
        "                w = lambda dw, val: struct.pack_into('<I', mm, dw * 4, val & 0xFFFFFFFF)\n"
        "                if (r(0x0D31) & 0xFFFF) != 0x7360:\n"
        "                    continue\n"
        "                epf1 = r(0x0D3A) | 0x10000000\n"
        "                if (epf1 & 0xFFFF) == 0: epf1 |= 0xAB38\n"
        "                w(0x0D3A, epf1)\n"
        "                w(0x0D73, r(0x0D73) | 0x00000400)\n"
        "                if (r(0x0D20) & 0x000C0000) == 0:\n"
        "                    w(0x0D20, r(0x0D20) | 0x00040000)\n"
        "            finally:\n"
        "                mm.close()\n"
        "        Path('/sys/bus/pci/rescan').write_text('1\\n')\n"
        "    except Exception:\n"
        "        pass\n"
    )
    os.makedirs(os.path.dirname(AUDIO_HELPER_PATH), exist_ok=True)
    Path(AUDIO_HELPER_PATH).write_text(helper_code, encoding="utf-8")
    os.chmod(AUDIO_HELPER_PATH, 0o755)

    if shutil.which("systemctl") and os.path.isdir("/etc/systemd/system"):
        unit = (
            "[Unit]\n"
            "Description=AMD BC-160 (Navi 12) HDMI/DP Audio (1002:AB38) Unlocker\n"
            "After=systemd-udev-settle.service\n"
            "Before=sound.target\n\n"
            "[Service]\n"
            "Type=oneshot\n"
            f"ExecStart=/usr/bin/env python3 {AUDIO_HELPER_PATH}\n"
            "RemainAfterExit=yes\n\n"
            "[Install]\n"
            "WantedBy=multi-user.target\n"
        )
        Path(AUDIO_SERVICE_PATH).write_text(unit, encoding="utf-8")
        run_cmd(["systemctl", "daemon-reload"], check=False)
        run_cmd(["systemctl", "enable", "bc160-audio-unlock.service"], check=False)
        print(f"[+] Установлен автозапуск DP Audio: {AUDIO_SERVICE_PATH}")
        return True
    print(f"[!] systemd не найден — скрипт разлока сохранён в {AUDIO_HELPER_PATH} (добавьте его в автозапуск вручную).")
    return False


def uninstall_audio_systemd_service() -> None:
    if shutil.which("systemctl") and os.path.exists(AUDIO_SERVICE_PATH):
        run_cmd(["systemctl", "disable", "--now", "bc160-audio-unlock.service"], check=False)
    if os.path.exists(AUDIO_SERVICE_PATH):
        os.remove(AUDIO_SERVICE_PATH)
        print(f"[-] Удалён {AUDIO_SERVICE_PATH}")
        if shutil.which("systemctl"):
            run_cmd(["systemctl", "daemon-reload"], check=False)
    if os.path.exists(AUDIO_HELPER_PATH):
        os.remove(AUDIO_HELPER_PATH)
        print(f"[-] Удалён {AUDIO_HELPER_PATH}")


def show_status() -> None:
    print("=== Статус AMD BC-160 Linux Unlocker ===")
    try:
        dev = find_bc160()
        print(f"[+] BC-160 найдена        : {dev}")
    except RuntimeError as e:
        print(f"[-] BC-160                : {e}")

    aud = find_bc160_audio()
    if aud:
        print(f"[+] DP Audio (1002:AB38)  : АКТИВЕН ({aud})")
    else:
        print("[-] DP Audio (1002:AB38)  : НЕ АКТИВЕН (запустите --audio-only или полную установку)")
    svc_on = os.path.exists(AUDIO_SERVICE_PATH)
    print(f"[{'+' if svc_on else '-'}] Автозапуск DP Audio   : {'УСТАНОВЛЕН (' + AUDIO_SERVICE_PATH + ')' if svc_on else 'НЕ УСТАНОВЛЕН'}")

    if os.path.exists(OUT_PATH):
        sz = os.path.getsize(OUT_PATH)
        print(f"[+] ip_discovery.bin      : ЕСТЬ ({OUT_PATH}, {sz} байт)")
    else:
        print(f"[-] ip_discovery.bin      : ОТСУТСТВУЕТ ({OUT_PATH})")

    cmdline = Path("/proc/cmdline").read_text() if os.path.exists("/proc/cmdline") else ""
    has_arg = KERNEL_ARG in cmdline.split()
    print(f"[{'+' if has_arg else '-'}] /proc/cmdline         : {KERNEL_ARG} {'АКТИВЕН' if has_arg else 'НЕ АКТИВЕН (нужна перезагрузка или установка)'}")

    drms = sorted(glob.glob("/sys/class/drm/card*-*"))
    if drms:
        print("[*] Активные видеовыходы  :")
        for c in drms:
            st = Path(c, "status").read_text().strip() if os.path.exists(os.path.join(c, "status")) else "?"
            print(f"    {os.path.basename(c)}: {st}")

    if shutil.which("dmesg"):
        res = subprocess.run(["dmesg"], text=True, capture_output=True)
        if res.returncode == 0:
            hits = [
                ln for ln in res.stdout.splitlines()
                if re.search(r"amdgpu.*(discovery|dcn|vcn|harvest|Display Core)", ln, re.IGNORECASE)
            ]
            if hits:
                print("[*] Последние строки dmesg (amdgpu DCN/VCN/discovery):")
                for ln in hits[-10:]:
                    print(f"    {ln}")


def main() -> None:
    parser = argparse.ArgumentParser(description="AMD BC-160 Linux DCN, VCN & DP Audio (1002:AB38) Unlocker")
    parser.add_argument("--input", help="Использовать готовый дамп ip_discovery.bin вместо чтения из VRAM")
    parser.add_argument("--dump-only", action="store_true", help="Только создать /lib/firmware/amdgpu/ip_discovery.bin (без initramfs и загрузчика)")
    parser.add_argument("--audio-only", action="store_true", help="Только разблокировать DP/HDMI Audio (1002:AB38) сейчас + установить systemd автозапуск")
    parser.add_argument("--no-audio", action="store_true", help="Не включать разлок DP/HDMI Audio (только DCN + VCN)")
    parser.add_argument("--uninstall", action="store_true", help="Удалить патч, очистить initramfs, убрать amdgpu.discovery=2 и автозапуск DP Audio")
    parser.add_argument("--status", action="store_true", help="Показать текущий статус BC-160, DCN/VCN, DP Audio и загрузчика")
    args = parser.parse_args()

    if args.status:
        show_status()
        return

    require_root()

    if args.uninstall:
        print("=== Откат AMD BC-160 Linux Unlocker ===")
        if os.path.exists(OUT_PATH):
            os.remove(OUT_PATH)
            print(f"[-] Удалён {OUT_PATH}")
        uninstall_initramfs()
        configure_bootloader(enable=False)
        uninstall_audio_systemd_service()
        print("\n[+] Откат завершён! Перезагрузите систему.")
        return

    if args.audio_only:
        print("=== AMD BC-160 (Navi 12) Linux DP/HDMI Audio (1002:AB38) Unlocker ===")
        dev = find_bc160()
        print(f"[+] Найдена AMD BC-160: {dev}")
        unlock_dp_audio_live(dev)
        install_audio_systemd_service()
        print("\n[+] Готово! Проверьте звук через: aplay -l / pavucontrol")
        return

    print("=== AMD BC-160 (Navi 12) Linux DCN + VCN + DP Audio Unlocker ===")
    dev = None
    if args.input:
        print(f"[*] Читаю готовый дамп: {args.input}")
        raw = bytearray(Path(args.input).read_bytes())
    else:
        dev = find_bc160()
        print(f"[+] Найдена AMD BC-160: {dev}")
        raw = dump_vram_discovery(dev)

    os.makedirs(BACKUP_DIR, exist_ok=True)
    if not os.path.exists(BACKUP_ORIG):
        Path(BACKUP_ORIG).write_bytes(raw[:MAX_KERNEL_DISCOVERY_SIZE])
        print(f"[+] Сохранён бэкап оригинального дампа: {BACKUP_ORIG}")

    patched = patch_discovery(raw)

    os.makedirs(os.path.dirname(OUT_PATH), exist_ok=True)
    with open(OUT_PATH, "wb") as out:
        out.write(patched)
    os.chmod(OUT_PATH, 0o644)
    print(f"[+] Записан пропатченный файл: {OUT_PATH} ({len(patched)} байт)")

    if args.dump_only:
        print(f"\n[+] Режим --dump-only завершён. Добавьте {KERNEL_ARG} в загрузчик и обновите initramfs вручную.")
        return

    print("\n--- Шаг 2/4: Вшиваем ip_discovery.bin в initramfs ---")
    inits = install_initramfs()

    print("\n--- Шаг 3/4: Прописываем amdgpu.discovery=2 в загрузчик ---")
    loaders = configure_bootloader(enable=True)

    audio_ok = False
    if not args.no_audio:
        print("\n--- Шаг 4/4: Разблокировка DP/HDMI Audio (1002:AB38) + systemd ---")
        try:
            dev_for_audio = dev if dev else find_bc160()
            unlock_dp_audio_live(dev_for_audio)
            audio_ok = install_audio_systemd_service()
        except Exception as exc:
            print(f"[!] Предупреждение по DP Audio: {exc}")

    print("\n============================================================")
    print("[+] ГОТОВО! DCN (видеовыход), VCN (энкодер/декодер) и DP Audio настроены.")
    print(f"    Firmware  : {OUT_PATH}")
    print(f"    Initramfs : {', '.join(inits) if inits else 'вручную'}")
    print(f"    Загрузчик : {', '.join(loaders) if loaders else 'вручную'}")
    print(f"    DP Audio  : {'Включён + systemd' if audio_ok else 'пропущен/вручную'}")
    print("    Перезагрузите ПК (sudo reboot), затем проверьте:")
    print("      sudo python3 bc160_linux_unlock.py --status")
    print("      vainfo && aplay -l")
    print("============================================================")


if __name__ == "__main__":
    try:
        main()
    except Exception as exc:
        print(f"\n[ОШИБКА] {exc}", file=sys.stderr)
        sys.exit(1)
