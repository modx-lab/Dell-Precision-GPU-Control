# Dell Precision GPU Control [v1.0.7](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/tag/v1.0.7)

**English** · [Русский](README.ru.md) · [Українська](README.uk.md) · [Download for Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Make your Dell Precision laptop run cooler by capping its NVIDIA GPU clock speeds. Pick a ready-made mode or set your own core and memory limits. The app can switch to another mode on battery power. It also shows temperatures, power draw, what is limiting the clock speed and which programs are using the GPU.

<img src="screenshots/main-en.png" width="600" alt="Main window">

*The main window shows Balanced. The compact view shows Quiet. Readings and running processes are examples.*

If you prefer all the numbers in one place, switch to the [classic theme](#classic-theme), styled after ThrottleStop.

## Requirements and first run

You need 64-bit Windows, .NET Framework 4.7.2 or later, an NVIDIA driver and administrator rights.

**Tested only on a Dell Precision 5560 with an RTX A2000.** Available features depend on your GPU and driver.

1. Download the `.exe` from [Releases](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) and run it as administrator. No installer is required.
2. Select **Balanced** and check temperatures and power draw during your usual workload.

Windows SmartScreen may display a warning because the app is unsigned.

**Start at Windows sign-in is enabled by default.** The app copies itself to `C:\Program Files\Precision-GPU`, creates a scheduled task and restores your settings at sign-in.

## Choose a mode

The table shows **upper limits**, not live readings, for a Precision 5560 with an RTX A2000. Start with **Balanced** and switch to **Quiet** if you want to reduce heat further.

| Mode | Core | VRAM | When to use it |
| --- | ---: | ---: | --- |
| **Quiet** | 1000 MHz | 5001 MHz | To reduce heat when you can trade some performance for a lower core clock. |
| **Balanced** | 1200 MHz | 5001 MHz | For everyday work that benefits from a higher core clock. |
| **Standard** | Auto | Auto | To remove both limits and let the driver manage the clocks. |

Limiting the clock speed can reduce performance in games and demanding applications.

> Upgrading from **v1.0.3**? If you used **Quiet**, select it again to apply the new VRAM limit. The app keeps your saved clock limits after an update.

On other GPUs, the limits depend on the clocks reported by the driver. **Quiet** and **Balanced** choose a supported VRAM clock near 90% of the maximum. Only clocks at or above 80% and below 100% qualify. If none qualify, the driver manages VRAM automatically.

### Manual settings and power limit

**Manual settings.** Drag the core slider or click the arrows beside it. Each step is 25 MHz. If your GPU supports it, a second slider sets the VRAM limit and moves through the available clocks. Select **Auto** to leave VRAM under driver control. A new limit applies on its own shortly after you release the slider or arrow. If the driver rejects the command, a **Retry** button appears.

**Power limit.** The **Reduced power limit** switch disables Dynamic Boost independently of the selected mode. On the test GPU, the limit dropped from 45 W to 40 W. To remove both clock limits and restore Dynamic Boost, select **Standard** and turn the switch off.

### Why limit the GPU?

Dell packed a powerful CPU and a dedicated GPU into the slim chassis of the [Precision 5560](https://www.notebookcheck.net/Dell-Precision-5560-workstation-review-The-Quadro-RTX-A2000-boost.568606.0.html). When both chips run under sustained load, the cooling system can struggle to dissipate the heat. The laptop may reduce clock speeds to prevent overheating.

On models with [NVIDIA Dynamic Boost](https://www.nvidia.com/en-us/products/workstations/professional-laptops/), the CPU and GPU share a power budget. If the CPU sets the pace for your workload, the GPU may have more processing power than you need. Capping the GPU clock can reduce heat and leave more power available to the CPU.

> **I recommend** using Dell Precision GPU Control alongside [ThrottleStop](https://www.techpowerup.com/download/techpowerup-throttlestop/) to tune the CPU. Matching the CPU and GPU power limits to your workload can help the laptop run cooler and more reliably under sustained load.

## Monitoring

Hover over the cards for minimum, average and maximum values. The GPU status under the laptop name is **Standby**, **Idle** or **Active**. In standby, the peak temperature and power draw replace the cards.

The round arrow in the upper-right corner resets the minimum, average and maximum. In the classic theme, these values are always in the table, and the **Reset min/max** button is at the bottom.

**GPU / Hot Spot** shows the core temperature and the hottest point reported by the driver. A dash means the reading is unavailable. The maximum below is the highest core temperature sampled since the app started or the last reset.

**GPU / VRAM bus** shows the share of time the GPU was running at least one task and, after the slash, the share of time video memory was being read or written. The NVIDIA driver measures both over its last sampling interval. VRAM usage appears below them.

### PerfCap Reason

Codes next to the GPU status show what is limiting the clock right now. In the classic theme they are in the **PerfCap Reason** row. Hover over them to see what they mean.

| Code | Reason |
| --- | --- |
| `Pwr` | Power limit |
| `Thrm` | Thermal limit |
| `VRel` | Reliability voltage limit |
| `VOp` | Operating voltage limit |
| `HW` | Hardware slowdown |
| `Idle` | Low load (classic theme only) |

The driver can report `Thrm` even on a cool GPU, so the status turns red only when the temperature is close to the slowdown threshold.

### Laptop and GPU information

Click **ⓘ** in the upper-right corner or, in the classic theme, **About** at the bottom of the window. The page shows the laptop's processor, RAM, Windows edition and build, BIOS version and power source. For the GPU, it shows the NVIDIA driver, VBIOS, VRAM type, current power limit, Dynamic Boost status and more. The app version and license are there too.

**Copy information** copies the app name and version and the laptop and GPU details to the clipboard. Review the text before sharing it.

<img src="screenshots/info-en.png" width="600" alt="Laptop and GPU information">

### GPU processes

Click the processes card to see the PID, GPU load, video memory and file path of each program. Programs using the most video memory come first. To sort by name, PID, GPU load or video memory, click the column heading. Click it again to reverse the order. The app remembers your choice. Rows stay in place while the pointer is over the list. The load and memory figures come from Windows performance counters and cover the NVIDIA GPU only. In the classic theme, the list is always visible in the main window.

<img src="screenshots/processes-en.png" width="600" alt="GPU processes">

## Settings

Click the gear in the upper-right corner or, in the classic theme, **Settings** at the bottom. Here you can choose English, Russian or Ukrainian, pick a theme, turn on compact mode and change startup preferences.

**Modern theme** comes in dark and light and shows the key readings in large type. **Classic theme** is gray and shows all sensors and processes at once. Both have the same functions.

**On battery** temporarily switches profiles. Reconnecting AC restores your previous clock limits. **Tray icon** can show temperature, power draw or utilization as green digits, in the style of ThrottleStop. The normal icon returns when the GPU sleeps.

**Restore clock limits** is on by default. After Windows resumes or the driver reconnects, the app waits for the GPU to wake before reapplying limits. Turning it off does not affect startup or the battery profile.

<img src="screenshots/settings-en.png" width="600" alt="Settings">

### Compact mode · Light theme

A narrow single-column window, shown here in the modern theme. The classic theme has [its own compact view](#classic-theme).

<img src="screenshots/compact-en.png" width="400" alt="Compact mode · Light theme">

### Classic theme

A gray window in the style of ThrottleStop. To turn it on, select **Gray** under **Classic theme** in Settings.

The table lists eight sensors with current, minimum, average and maximum values, starting with temperatures and power draw. Profiles and limits are on the left. **PerfCap Reason** and the power limit are below the table, followed by running processes.

The bar along the bottom edge stays on every page and in compact mode. It shows the laptop model, RAM, GPU with its video memory, and power source: AC or battery with its charge level.

<img src="screenshots/classic-en.png" width="620" alt="Classic theme">

All settings fit on one page.

<img src="screenshots/classic-settings-en.png" width="620" alt="Classic theme settings">

The **About** page shows the same details as in the modern theme.

<img src="screenshots/classic-info-en.png" width="620" alt="About page in the classic theme">

In compact mode, everything is in a single column. The main page has no logo, and the process list has no **Folder** column.

<img src="screenshots/classic-compact-en.png" width="420" alt="Compact mode in the classic theme">

## Updates

**Check for updates automatically** is on by default. The app checks GitHub at startup and every 24 hours while running. If you turn it off, you can still check manually with **Check**. Click the tray notification to open Settings.

When the app finds a new version, **Check** turns into **Update and restart**. Click it and confirm the EXE download. The app checks the file's size, SHA-256 digest and version, keeps the previous file alongside it as a `.bak` and restarts from the same path. If the new process cannot start, the app attempts to restore the backup. If the release has no verifiable EXE, use **Open GitHub** (**GitHub** in the classic theme). This button is always visible.

<details>
<summary>Show an example of an available update</summary>

Version 1.0.8 is shown for illustration only. The confirmation dialog shows the path of the EXE that will be replaced.

<img src="screenshots/update-en.png" width="600" alt="Available update">

The same page in the classic theme.

<img src="screenshots/classic-update-en.png" width="620" alt="Available update in the classic theme">

</details>

## Compatibility

### Why some controls may be unavailable

On **Precision 5510, 5520, 5530, 7510–7530 and 7710–7730**, Quadro M and P GPUs use Maxwell or Pascal. [NVIDIA supports GPU clock locking](https://docs.nvidia.com/deploy/nvidia-smi/) (`-lgc`) starting with Volta.

If the driver reports that clock locking is unsupported, the app tries the older `-ac` command. It selects a memory and core clock pair with the closest core clock at or below your limit. If the driver lists no suitable pair or rejects the command, monitoring may still work while the limit remains inactive.

**Reduced power limit** is independent of clock control. The switch is disabled if Windows cannot find the NVIDIA Dynamic Boost device (`nvpcf`) or report its status.

### Dell Precision models, GPU options and manuals

Only the Precision 5560 with RTX A2000 has been tested. Select a model number to open its official Dell manuals.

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

## Feedback

If you run into a problem, you can [ask me directly on GitHub](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new) or [submit a fix in a pull request](https://github.com/modx-lab/Dell-Precision-GPU-Control/compare).

---

This independent project is unaffiliated with Dell or NVIDIA.

Licensed under [GPL-3.0](LICENSE). The bundled Inter fonts use the [SIL Open Font License 1.1](src/fonts/LICENSE.txt).
