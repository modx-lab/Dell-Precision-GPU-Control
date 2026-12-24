# Dell Precision GPU Control [v1.0.6](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/tag/v1.0.6)

**English** · [Русский](README.ru.md) · [Українська](README.uk.md) · [Download for Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Set NVIDIA core and video memory clock limits on a Dell Precision laptop. Monitor power draw, GPU and Hot Spot temperatures, and throttling. Choose a separate profile for battery power.

<img src="screenshots/main-en.png" width="600" alt="Main window">

*The main window shows Balanced. The compact view shows Quiet. Readings and running processes are examples.*

## What's new in 1.0.6

- GPU, memory controller, encoder or decoder usage now takes priority over the driver’s idle flag. The percentage on the card still shows GPU utilization alone.
- At 0% GPU usage, the app shows **Active** if power draw reaches 15 W and the core runs at 800 MHz or higher, provided no other engine reports load.
- While the window is open and the GPU is awake, readings refresh about every 1.5 seconds during activity and every 4 seconds at idle.

## Why limit the GPU?

Dell packed a powerful CPU and a dedicated GPU into the slim chassis of the [Precision 5560](https://www.notebookcheck.net/Dell-Precision-5560-workstation-review-The-Quadro-RTX-A2000-boost.568606.0.html). When both chips run under sustained load, the cooling system can struggle to dissipate the heat. The laptop may reduce clock speeds to prevent overheating.

On models with [NVIDIA Dynamic Boost](https://www.nvidia.com/en-us/products/workstations/professional-laptops/), the CPU and GPU share a power budget. If the CPU sets the pace for your workload, the GPU may have more processing power than you need. Capping the GPU clock can reduce heat and leave more power available to the CPU.

> **I recommend** using Dell Precision GPU Control alongside [ThrottleStop](https://www.techpowerup.com/download/techpowerup-throttlestop/) to tune the CPU. Matching the CPU and GPU power limits to your workload can help the laptop run cooler and more reliably under sustained load.

## Choose a mode

The table shows **upper limits**, not live readings, for a Precision 5560 with an RTX A2000. Start with **Balanced** and switch to **Quiet** if you want to reduce heat further.

| Mode | Core | VRAM | When to use it |
| --- | ---: | ---: | --- |
| **Quiet** | 1000 MHz | 5001 MHz | To reduce heat when you can trade some performance for a lower core clock. |
| **Balanced** | 1200 MHz | 5001 MHz | For everyday work that benefits from a higher core clock. |
| **Standard** | Auto | Auto | To remove both clock limits and let the driver manage them. |

> Upgrading from **v1.0.3**? If you used **Quiet**, select it again to apply the new VRAM limit. The app keeps your saved clock limits after an update.

On other GPUs, the limits depend on the clocks reported by the driver. Both presets choose a supported VRAM clock near 90% of the maximum. Only clocks at or above 80% and below 100% qualify. If none qualify, the driver manages VRAM automatically.

**Manual settings.** Adjust the core slider and, if available, the VRAM slider. Select **Auto** to leave VRAM under driver control. Click **Apply** to save your selection.

**Power limit.** The **Reduced power limit** switch disables Dynamic Boost independently of the selected mode. On the test GPU, the limit dropped from 45 W to 40 W. To restore all defaults, select **Standard** and turn the switch off.

Limiting the clock speed can reduce performance in games and demanding applications.

## Compatibility

**Tested only on a Dell Precision 5560 with an RTX A2000.** Available features depend on your GPU and driver.

If you run into a problem, you can [ask me directly on GitHub](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new) or [submit a fix in a pull request](https://github.com/modx-lab/Dell-Precision-GPU-Control/compare).

Select a model number to open its official Dell manuals.

| Dell Precision | NVIDIA GPU options |
| --- | --- |
| [5510](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation/resources/manuals) | Quadro M1000M |
| [5520](https://www.dell.com/support/product-details/en-us/product/precision-15-5520-laptop/resources/manuals) | Quadro M1200 |
| [5530](https://www.dell.com/support/product-details/en-us/product/precision-15-5530-laptop/resources/manuals) | Quadro P1000, Quadro P2000 |
| [5540](https://www.dell.com/support/product-details/en-us/product/precision-15-5540-laptop/resources/manuals) | Quadro T1000, Quadro T2000 |
| [5550](https://www.dell.com/support/product-details/en-us/product/precision-15-5550-laptop/manuals) | Quadro T1000, Quadro T2000 |
| [5560](https://www.dell.com/support/product-details/en-us/product/precision-15-5560-laptop/manuals) | T1200, **RTX A2000** |
| [5570](https://www.dell.com/support/product-details/en-us/product/precision-15-5570-laptop/manuals) | RTX A1000, RTX A2000 |
| [5680](https://www.dell.com/support/product-details/en-us/product/precision-16-5680-laptop/resources/manuals) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 |
| [5690](https://www.dell.com/support/product-details/en-us/product/precision-16-5690-laptop/resources/manuals) | RTX 1000 Ada, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada |
| [5750](https://www.dell.com/support/product-details/en-us/product/precision-17-5750-laptop/resources/manuals) | Quadro T2000, Quadro RTX 3000 |
| [5760](https://www.dell.com/support/product-details/en-us/product/precision-17-5760-laptop/resources/manuals) | RTX A2000, RTX A3000 |
| [5770](https://www.dell.com/support/product-details/en-us/product/precision-17-5770-laptop/resources/manuals) | RTX A2000, RTX A3000 |
| [7510](https://www.dell.com/support/product-details/en-us/product/precision-m7510-workstation/resources/manuals) | Quadro M1000M, Quadro M2000M |
| [7520](https://www.dell.com/support/product-details/en-us/product/precision-15-7520-laptop/resources/manuals) | Quadro M1200, Quadro M2200 |
| [7530](https://www.dell.com/support/product-details/en-us/product/precision-15-7530-laptop/resources/manuals) | Quadro P1000, Quadro P2000, Quadro P3200 |
| [7540](https://www.dell.com/support/product-details/en-us/product/precision-15-7540-laptop/manuals) | Quadro T1000, Quadro T2000, Quadro RTX 3000 |
| [7550](https://www.dell.com/support/product-details/en-us/product/precision-15-7550-laptop/resources/manuals) | Quadro T1000, Quadro T2000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 |
| [7560](https://www.dell.com/support/product-details/en-us/product/precision-15-7560-laptop/resources/manuals) | T1200, RTX A2000, RTX A3000, RTX A4000, RTX A5000 |
| [7670](https://www.dell.com/support/product-details/en-us/product/precision-16-7670-laptop/resources/manuals) | RTX A1000, RTX A2000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti |
| [7680](https://www.dell.com/support/product-details/en-us/product/precision-16-7680-laptop/resources/manuals) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 |
| [7710](https://www.dell.com/support/product-details/en-us/product/precision-m7710-workstation/resources/manuals) | Quadro M3000M, Quadro M4000M, Quadro M5000M |
| [7720](https://www.dell.com/support/product-details/en-us/product/precision-17-7720-laptop/resources/manuals) | Quadro M1200, Quadro P3000, Quadro P4000, Quadro P5000 |
| [7730](https://www.dell.com/support/product-details/en-us/product/precision-17-7730-laptop/resources/manuals) | Quadro P3200, Quadro P4200, Quadro P5200 |
| [7740](https://www.dell.com/support/product-details/en-us/product/precision-17-7740-laptop/resources/manuals) | Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 |
| [7750](https://www.dell.com/support/product-details/en-us/product/precision-17-7750-laptop/resources/manuals) | Quadro T1000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 |
| [7760](https://www.dell.com/support/product-details/en-us/product/precision-17-7760-laptop/resources/manuals) | T1200, RTX A3000, RTX A4000, RTX A5000 |
| [7770](https://www.dell.com/support/product-details/en-us/product/precision-17-7770-laptop/resources/manuals) | RTX A1000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti |
| [7780](https://www.dell.com/support/product-details/en-us/product/precision-17-7780-laptop/resources/manuals) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada |

### Why some controls may be unavailable

On **Precision 5510, 5520, 5530, 7510–7530 and 7710–7730**, Quadro M and P GPUs use Maxwell or Pascal. [NVIDIA supports GPU clock locking](https://docs.nvidia.com/deploy/nvidia-smi/) (`-lgc`) starting with Volta.

If the driver reports that clock locking is unsupported, the app tries the older `-ac` command. It selects a memory and core clock pair with the closest core clock at or below your limit. If the driver lists no suitable pair or rejects the command, monitoring may still work while the limit remains inactive.

**Reduced power limit** is independent of clock control. The switch is disabled if Windows cannot find the NVIDIA Dynamic Boost device (`nvpcf`) or report its status.

You need 64-bit Windows, .NET Framework 4.7.2 or later, an NVIDIA driver and administrator rights.

## First run

1. Download the `.exe` from [Releases](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) and run it as administrator. No installer is required.
2. Choose a mode and check temperature and power draw under your usual workload. The window also shows clock speeds, GPU utilization, standby status and processes using the GPU.

## GPU information

Open **ⓘ** for the app version, laptop BIOS, NVIDIA driver, VBIOS, VRAM type, current power limit and Dynamic Boost status. **Copy information** copies the displayed details to the clipboard. Review them before sharing.

**GPU / Hot Spot** shows the core temperature and the hottest point reported by the driver. A dash means the reading is unavailable. The maximum below is the highest core temperature sampled this session.

Hover over the cards for more readings. The status under the laptop name distinguishes standby, idle and active use, and shows thermal or power limits reported by the driver.

**Utilization** shows the percentage of the last NVIDIA sampling interval during which the GPU ran at least one kernel. VRAM usage appears below it. The status can show **Under load** even at 0% GPU utilization if the memory controller, encoder or decoder is busy.

<img src="screenshots/info-en.png" width="600" alt="GPU information">

## Settings

Click the gear in the upper-right corner to choose English, Russian or Ukrainian, switch between dark, light and system themes, or change compact mode and startup preferences.

**On battery** temporarily switches profiles. Reconnecting AC restores your previous settings. **Tray icon** can show temperature, power draw or utilization.

**Restore clock limits** is on by default. After Windows resumes or the driver reconnects, the app waits for the GPU to wake before reapplying limits. Turning it off leaves startup and battery profiles unchanged.

<img src="screenshots/settings-en.png" width="600" alt="Settings">

**Start at Windows sign-in is enabled by default.** The app copies itself to `C:\Program Files\Precision-GPU`, creates a scheduled task and restores your settings at sign-in.

Windows SmartScreen may display a warning because the app is unsigned.

### Updates

**Check for updates automatically** is on by default. The app checks GitHub at startup and every 24 hours while running. Turn it off to use only **Check**. Click the tray notification to open Settings.

**Update and restart** asks for confirmation before downloading the EXE. The app checks its size, SHA-256 digest and version, keeps the previous file alongside it as a `.bak` and restarts from the same path. If the new process cannot start, the app attempts to restore the backup. If the release has no verifiable EXE, use **Open GitHub**.

<details>
<summary>Show an example of an available update</summary>

Version 1.0.6 is shown for illustration only. The confirmation dialog shows the path of the EXE that will be replaced.

<img src="screenshots/update-en.png" width="600" alt="Show an example of an available update">

</details>

### Compact mode · Light theme

<img src="screenshots/compact-en.png" width="400" alt="Compact mode · Light theme">

### GPU processes

Click the processes card to see executable names and paths.

<img src="screenshots/processes-en.png" width="600" alt="GPU processes">

## Uninstall

1. Select **Standard** and turn off **Reduced power limit**.
2. In settings, turn off **Start at Windows sign-in**.
3. Exit the app through its notification area icon.
4. Delete the downloaded file and the `C:\Program Files\Precision-GPU` folder if present.

## Build from source

Run this command in PowerShell from the project root.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The output file is `build\Dell Precision GPU Control.exe`.

---

This independent project is unaffiliated with Dell or NVIDIA.
