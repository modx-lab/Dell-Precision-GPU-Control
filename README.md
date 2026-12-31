<h1>
<picture>
  <source media="(prefers-color-scheme: light)" srcset="screenshots/logo-light.png">
  <img src="screenshots/logo-dark.png" width="360" alt="Dell Precision GPU Control">
</picture>
</h1>

<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/latest" title="Latest release"><img src="https://img.shields.io/github/v/release/modx-lab/Dell-Precision-GPU-Control?label=Version&amp;color=2f81f7&amp;logo=github&amp;logoColor=white" alt="Version"></a>
<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control/releases" title="All releases"><img src="https://img.shields.io/github/downloads/modx-lab/Dell-Precision-GPU-Control/total?label=Downloads&amp;color=2ea043&amp;logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik0xMC41IDFoM3YxMWw0LTQgMiAyLTcuNSA3LjVMNC41IDEwbDItMiA0IDR6TTIgMTZoM3Y0aDE0di00aDN2N0gyeiIvPjwvc3ZnPg%3D%3D&amp;logoColor=white" alt="Downloads"></a>
<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control" title="Star this repository on GitHub"><img src="https://img.shields.io/github/stars/modx-lab/Dell-Precision-GPU-Control?style=flat&amp;label=Stars&amp;color=b77909&amp;logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik0xMiAxbDMuNCA3IDcuNiAxLjEtNS41IDUuNCAxLjMgNy42LTYuOC0zLjYtNi44IDMuNiAxLjMtNy42TDEgOS4xIDguNiA4eiIvPjwvc3ZnPg%3D%3D" alt="GitHub Stars"></a>
<a href="LICENSE" title="View license"><img src="https://img.shields.io/github/license/modx-lab/Dell-Precision-GPU-Control?label=License&amp;color=8957e5&amp;logo=gnu&amp;logoColor=white" alt="License"></a>

<a href="#requirements-and-first-run" title="Requirements and first run"><img src="https://img.shields.io/badge/Windows-x64-0078D4?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik0xIDFoMTB2MTBIMXpNMTMgMWgxMHYxMEgxM3pNMSAxM2gxMHYxMEgxek0xMyAxM2gxMHYxMEgxM3oiLz48L3N2Zz4%3D" alt="Windows x64"></a>
<a href="#requirements-and-first-run" title="Run the EXE without an installer"><img src="https://img.shields.io/badge/Portable-EXE-087f72?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik03IDFoMTB2NmgydjEzbC0zIDNIOGwtMy0zVjdoMnptMiAydjRoNlYzem0xIDEzdjJoNHYtMnoiLz48L3N2Zz4%3D" alt="Portable EXE"></a>
<a href="#offline-gpu-database" title="Offline GPU database"><img src="https://img.shields.io/badge/NVIDIA-GPU-578B00?logo=nvidia&amp;logoColor=white" alt="NVIDIA GPU"></a>
<a href="#compatibility" title="Laptop compatibility"><img src="https://img.shields.io/badge/Dell-Precision%20%2F%20XPS-0672ce?logo=dell&amp;logoColor=white" alt="Dell Precision / XPS"></a>

<b>English</b> · <a href="README.ru.md">Русский</a> · <a href="README.uk.md">Українська</a>

<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/latest/download/Dell.Precision.GPU.Control.exe"><img src="screenshots/download-en.png" height="32" alt="Download for Windows"></a>

Dell Precision GPU Control caps NVIDIA GPU clock speeds to keep your Dell Precision laptop cooler. Pick a ready-made mode or set your own core and VRAM limits. The app can switch to another mode on battery power.

The window shows temperatures, power draw, what is limiting the clock speed and which programs are using the GPU. GPU specifications for Precision and XPS laptops come from a [built-in database](#offline-gpu-database) that works offline. The app may also work on [Dell XPS](#dell-xps-models-gpu-options-and-manuals) laptops.

<img src="screenshots/main-light-en-1.0.15.png" width="640" alt="Main window">

<sub>The screenshots use a sample Precision 5560 configuration. Sensor readings, processes and system details are illustrative.</sub>

The app has three [themes](#themes): modern light, modern dark and classic, styled after ThrottleStop.

## Contents

- [Requirements and first run](#requirements-and-first-run)
- [Choose a mode](#choose-a-mode)
- [Monitoring](#monitoring)
- [Settings](#settings)
- [Updates](#updates)
- [Compatibility](#compatibility)
- [Uninstall](#uninstall)
- [Build from source](#build-from-source)
- [Feedback](#feedback)

## Requirements and first run

You need 64-bit Windows, .NET Framework 4.7.2 or later, an NVIDIA driver and administrator rights.

1. Download the `.exe` from [Releases](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) and run it as administrator. No installer is required.
2. Select **Balanced** and check temperatures and power draw during your usual workload.

Windows SmartScreen may display a warning because the app is unsigned.

**Start at Windows sign-in is enabled by default.** The app copies itself to `C:\Program Files\Dell Precision GPU Control`, creates a scheduled task and restores your settings at sign-in.

Settings are stored in `options.ini` next to the EXE. On first launch, the app imports missing settings from the registry and removes the migrated settings after saving. Unrelated registry values are preserved. With startup enabled, the app uses the newer of the two copies of `options.ini`.

## Choose a mode

The table shows **upper limits**, not live readings, for a Precision 5560 with an RTX A2000. Start with **Balanced** and switch to **Quiet** if you want to reduce heat further.

| Mode | Core | VRAM | When to use it |
| --- | ---: | ---: | --- |
| **Quiet** | 1000 MHz | 5001 MHz | To reduce heat when you can trade some performance for a lower core clock. |
| **Balanced** | 1200 MHz | 5001 MHz | For everyday work that benefits from a higher core clock. |
| **Standard** | Auto | Auto | To remove both limits and let the driver manage the clocks. |

Limiting the clock speed can reduce performance in games and demanding applications.

On other GPUs, the limits depend on the clocks reported by the driver. **Quiet** and **Balanced** choose a supported VRAM clock near 90% of the maximum. Only clocks at or above 80% and below 100% qualify. If none qualify, the driver manages VRAM automatically.

### Manual settings and power limit

**Manual settings.** Moving a slider selects the **Manual** profile. Drag the core slider or click the arrows beside it. Each step is 25 MHz. If your GPU supports it, a second slider sets the VRAM limit and moves through the available clocks. Select **Auto** to leave VRAM under driver control. A new limit applies on its own shortly after you release the slider or arrow. If the driver rejects the command, a **Retry** button appears.

**Base and Boost** mark reference core clocks for the matched laptop and GPU. Hover over the slider if only ticks are visible. Missing or out-of-range values are omitted. The markers do not change your limits.

Base and Boost come from the driver via NVAPI when available. The [offline database](#offline-gpu-database) provides fallback values.

**Power limit.** The **Reduced power limit** switch disables Dynamic Boost independently of the selected mode. On a Precision 5560 with an RTX A2000, the limit dropped from 45 W to 40 W. To remove both clock limits and restore Dynamic Boost, select **Standard** and turn the switch off.

### Why limit the GPU?

Dell Precision and Dell XPS laptops fit a powerful CPU and a dedicated GPU into one chassis with limited room for cooling. When both chips run under sustained load, the cooling system can struggle to dissipate the heat. The laptop may reduce clock speeds to prevent overheating.

On models with [NVIDIA Dynamic Boost](https://www.nvidia.com/en-us/products/workstations/professional-laptops/), the CPU and GPU share a power budget. If the CPU sets the pace for your workload, the GPU may have more processing power than you need. Capping the GPU clock can reduce heat and leave more power available to the CPU.

> **I recommend** using Dell Precision GPU Control alongside [ThrottleStop](https://www.techpowerup.com/download/techpowerup-throttlestop/) to tune the CPU. Matching the CPU and GPU power limits to your workload can help the laptop run cooler and more reliably under sustained load.

### Why not MSI Afterburner?

MSI Afterburner is built mainly for overclocking. Its clock slider sets an offset from the stock clocks and works only if the driver allows that offset.

On a Dell Precision 5560 with an RTX A2000, NVIDIA driver 621.47 does not allow it: the permitted range for both core and VRAM is 0 to 0 MHz. The slider is locked, and enabling low-level hardware access in the settings does not help. The slider can neither overclock the GPU nor lower its clocks. Afterburner also fails to read the sensors at times on this laptop.

Dell Precision GPU Control does not shift the clocks. It sets an upper limit through a separate driver command, which works on the same GPU.

What you get:

- **Direct clock limits.** You set a maximum for the core and, if your GPU supports it, for VRAM. There is no voltage curve to edit.
- **Fallback for sensor readings.** If NVML does not respond, the app switches to `nvidia-smi`. It does not show invalid values.
- **Lets the GPU sleep.** Sensor polling stops in standby.
- **Follows the power source.** The app can switch to another mode on battery and restore your previous limits on AC power.
- **Small.** It is a single 2.3 MB EXE with no installer. In the tray, it uses about 35 MB of RAM.

If you need overclocking, voltage control or an in-game overlay, choose Afterburner.

## Monitoring

The GPU panel at the top looks the same in every theme. It shows GPU and Hot Spot temperatures, power draw and the current core and VRAM clocks.

On supported systems, the app reads GPU sensors directly through the NVIDIA Management Library (NVML). The process list, the power limit and clock control use NVML too. The app runs `nvidia-smi` at startup to identify the GPU and once more after Windows resumes from sleep. If NVML does not respond or cannot provide the required data, the app automatically falls back to `nvidia-smi`. It retries NVML sensor readings after one minute.

Invalid sensor readings are excluded from the minimum, average and maximum. A power limit such as 5001 W appears as a dash. The app never substitutes a reference rating for the current driver limit.

The table lists eight sensors with current, minimum, average and maximum values. The **Status** row below the table shows **Standby**, **Idle**, **Active** or **Thermal throttling**. In standby, the **Now** column shows dashes, and the minimum, average and maximum stay visible.

Click **↻** in the sensor table header to reset the minimum, average and maximum. Graph history is preserved.

**GPU** is the core temperature, and **Hot Spot** is the hottest point reported by the driver. A dash means the reading is unavailable.

**GPU load** is the share of time the GPU was running at least one task. **VRAM bus** is the share of time video memory was being read or written. The NVIDIA driver measures both over its last sampling interval. The last row shows VRAM usage in GiB.

### Graphs

Open **Graphs** to see GPU temperature, power draw, core clock and GPU load over the last 1, 5 or 15 minutes. Hover over a graph to read all four values at the same time.

<img src="screenshots/graphs-en-1.0.15.png" width="640" alt="Graphs">

The app keeps up to 15 minutes of readings in memory. It uses the existing sensor polling interval, so readings may be less frequent in the tray. Gaps indicate unavailable data.

### PerfCap Reason

Codes in the **PerfCap Reason** row show what is limiting the clock right now. Hover over them to see what they mean.

| Code | Reason |
| --- | --- |
| `Pwr` | Power limit |
| `Thrm` | Thermal limit |
| `VRel` | Reliability voltage limit |
| `VOp` | Operating voltage limit |
| `HW` | Hardware slowdown |
| `Clk` | The clock has reached the limit set in the app |
| `Idle` | Low load |

`Clk` is this app's own code. With a clock limit on, the GPU often stays well below its power limit, and the driver reports `Idle` even at 100% load. The app then shows `Clk` if the clock has reached your limit, or a dash if it has not.

The color shows whether the limit matters:

- **Green:** normal operation. A power, voltage or clock limit is in effect.
- **Yellow:** the driver reports `Thrm`, but the GPU is not hot. This can happen even on a cool GPU.
- **Red:** `HW`, or `Thrm` when the temperature is close to the slowdown threshold. The GPU status also turns red when it overheats.
- **Gray:** the GPU is idle.

### Laptop and GPU information

Click **About** at the bottom of the window. The page shows the laptop's processor, RAM, Windows edition and build, BIOS version and power source. For the GPU, it shows the NVIDIA driver, VBIOS, VRAM type, current power limit, Dynamic Boost status and more. The app version and license are there too.

**About** also shows whether your laptop was found in the [offline database](#offline-gpu-database), the current sensor source and reference values when available. A dash under clock control means support is unknown. The app does not change clocks to test support.

**Copy diagnostics** puts an English report on the clipboard, including GPU and driver details, power limits and rejected values. The report excludes service tags, usernames, paths and running processes. Nothing is sent automatically. Review the report before sharing it.

<img src="screenshots/info-en-1.0.15.png" width="640" alt="Laptop and GPU information">

### Offline GPU database

The app comes with a [database of GPU specifications](src/data/models.md) for 118 configurations across 41 Dell Precision and XPS models. It is built into the EXE, so it works without an internet connection.

How it works:

1. The app detects the laptop model, GPU and amount of VRAM, then looks for an exact match in the database.
2. It asks the NVIDIA driver for the Base and Boost clocks first. If the driver does not report them, the app uses the values from the database.
3. The clocks appear as marks on the core slider. **About** shows whether a match was found and the reference GPU power (TGP).

These values are for reference only. They do not change your limits or replace sensor readings. If a value has not been confirmed yet, the app leaves it out.

**The database is regularly updated with current data** from Dell documents, reviews, VBIOS records and driver readings from real laptops. New data arrives with app updates. If something is missing for your laptop, [send me the details](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new).

### GPU processes

The table at the bottom of the main window shows the PID, GPU load, video memory and folder of each program. Hover over a row to see the full path. Programs using the most video memory come first. To sort by name, PID, GPU load or video memory, click the column heading. Click it again to reverse the order. The app remembers your choice. Rows stay in place while the pointer is over the list. The load and memory figures come from Windows performance counters and cover the NVIDIA GPU only.

## Settings

Click **Settings** at the bottom of the window. Here you can choose English, Russian or Ukrainian, pick a theme, turn on compact mode and change startup preferences.

**Theme** offers **Classic**, **Modern light** and **Modern dark**. The change applies at once, and the window keeps its size. All three have the same sensors, profiles and settings.

**On battery** temporarily switches profiles. Reconnecting AC restores your previous clock limits. **Tray icon** can show temperature, power draw or utilization as green digits, in the style of ThrottleStop. The normal icon returns when the GPU sleeps. Hover over the icon to see the GPU name and status, the current mode and limits, temperature, power draw, utilization, clocks and VRAM use.

**Restore clock limits** is on by default. After Windows resumes or the driver reconnects, the app waits for the GPU to wake before reapplying limits. Turning it off does not affect startup or the battery profile.

<img src="screenshots/settings-en-1.0.15.png" width="640" alt="Settings">

### Themes

From left to right: **Modern light**, **Modern dark** and **Classic**. Click the image to see the windows at full size.

<img src="screenshots/themes-en-1.0.15.png" width="100%" alt="Three themes side by side: Modern light, Modern dark and Classic">

The two modern themes share the same layout and differ only in color. Classic follows the style of ThrottleStop: a gray window with standard Windows buttons and check boxes.

The **Settings** and **About** pages are laid out the same way in every theme.

<img src="screenshots/classic-settings-en-1.0.15.png" width="640" alt="Classic theme settings">

The bar along the bottom edge stays on every page. It shows the laptop model, RAM, GPU with its video memory, and power source: AC or battery with its charge level.

### Compact mode

A narrow single-column window, available in every theme. The main page has no logo, and the process list has no **Folder** column.

<img src="screenshots/compact-en-1.0.15.png" width="400" alt="Compact mode, modern light theme"> <img src="screenshots/classic-compact-en-1.0.15.png" width="400" alt="Compact mode, classic theme">

## Updates

**Check for updates automatically** is on by default. The app checks GitHub at startup and every 24 hours while running. If you turn it off, you can still check manually with **Check**. Click the tray notification to open Settings.

When the app finds a new version, **Check** turns into **Update and restart**. Click it and confirm the EXE download. The app checks the file's size, SHA-256 digest and version, keeps the previous file alongside it as a `.bak` and restarts from the same path. If the new process cannot start, the app attempts to restore the backup. If the release has no verifiable EXE, use **Open GitHub**. This button is always visible.

<details>
<summary>Show an example of an available update</summary>

Version 1.0.15 is shown for illustration only. The confirmation dialog shows the path of the EXE that will be replaced.

<img src="screenshots/update-en-1.0.15.png" width="640" alt="Available update">

</details>

## Compatibility

The app has been tested on one model: a Dell Precision 5560 with an RTX A2000. On other Dell Precision and Dell XPS laptops, the available features depend on the GPU and driver.

### Why some controls may be unavailable

On **Precision 5510, 5520, 5530, 7510–7530 and 7710–7730**, Quadro M and P GPUs use Maxwell or Pascal. [NVIDIA supports GPU clock locking](https://docs.nvidia.com/deploy/nvidia-smi/) (`-lgc`) starting with Volta.

If the driver reports that clock locking is unsupported, the app tries application clocks, an older method (`-ac` in `nvidia-smi`). It selects a memory and core clock pair with the closest core clock at or below your limit. If the driver lists no suitable pair or rejects the request, monitoring may still work while the limit remains inactive.

**Reduced power limit** is independent of clock control. The switch is disabled if Windows cannot find the NVIDIA Dynamic Boost device (`nvpcf`) or report its status.

### Dell Precision models, GPU options and manuals

Select a model number to open its official Dell manuals.

| Dell Precision | NVIDIA GPU options |
| --- | --- |
| [5510](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation/resources/manuals) | Quadro M1000M |
| [5520](https://www.dell.com/support/product-details/en-us/product/precision-15-5520-laptop/resources/manuals) | Quadro M1200 |
| [5530](https://www.dell.com/support/product-details/en-us/product/precision-15-5530-laptop/resources/manuals) | Quadro P1000, Quadro P2000 |
| [5540](https://www.dell.com/support/product-details/en-us/product/precision-15-5540-laptop/resources/manuals) | Quadro T1000, Quadro T2000 |
| [5550](https://www.dell.com/support/product-details/en-us/product/precision-15-5550-laptop/manuals) | Quadro T1000, Quadro T2000 |
| [5560](https://www.dell.com/support/product-details/en-us/product/precision-15-5560-laptop/manuals) | T1200, RTX A2000 |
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

### Dell XPS models, GPU options and manuals

The app is not tied to a laptop model, so it may work if the NVIDIA driver accepts the required commands. Clock limits may be unavailable on the Pascal-based XPS 15 9560 and 9570. Configurations without an NVIDIA GPU are not supported.

| Dell&nbsp;XPS | NVIDIA GPU options |
| --- | --- |
| [14 9440](https://www.dell.com/support/product-details/en-us/product/xps-14-9440-laptop/resources/manuals) | GeForce RTX 4050 |
| [15 7590](https://www.dell.com/support/product-details/en-us/product/xps-15-7590-laptop/resources/manuals) | GeForce GTX 1650 |
| [15 9500](https://www.dell.com/support/product-details/en-us/product/xps-15-9500-laptop/resources/manuals) | GeForce GTX 1650 Ti |
| [15 9510](https://www.dell.com/support/product-details/en-us/product/xps-15-9510-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3050 Ti |
| [15 9520](https://www.dell.com/support/product-details/en-us/product/xps-15-9520-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3050 Ti |
| [15 9530](https://www.dell.com/support/product-details/en-us/product/xps-15-9530-laptop/resources/manuals) | GeForce RTX 4050, GeForce RTX 4060, GeForce RTX 4070 |
| [15 9560](https://www.dell.com/support/product-details/en-us/product/xps-15-9560-laptop/resources/manuals) | GeForce GTX 1050 |
| [15 9570](https://www.dell.com/support/product-details/en-us/product/xps-15-9570-laptop/resources/manuals) | GeForce GTX 1050, GeForce GTX 1050 Ti |
| [16 9640](https://www.dell.com/support/product-details/en-us/product/xps-16-9640-laptop/resources/manuals) | GeForce RTX 4050, GeForce RTX 4060, GeForce RTX 4070 |
| [17 9700](https://www.dell.com/support/product-details/en-us/product/xps-17-9700-laptop/resources/manuals) | GeForce GTX 1650 Ti, GeForce RTX 2060 |
| [17 9710](https://www.dell.com/support/product-details/en-us/product/xps-17-9710-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3060 |
| [17 9720](https://www.dell.com/support/product-details/en-us/product/xps-17-9720-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3060 |
| [17 9730](https://www.dell.com/support/product-details/en-us/product/xps-17-9730-laptop/resources/manuals) | GeForce RTX 4050, GeForce RTX 4060, GeForce RTX 4070, GeForce RTX 4080 |

## Uninstall

1. Select **Standard** and turn off **Reduced power limit**.
2. In settings, turn off **Start at Windows sign-in**.
3. Exit the app through its notification area icon.
4. Delete the downloaded EXE, its `options.ini` file and the `C:\Program Files\Dell Precision GPU Control` folder if present.

## Build from source

Run this command in PowerShell from the project root.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The output file is `build\Dell Precision GPU Control.exe`.

The interface is written in English. Translations are in `src/lang/ru.json` and `src/lang/uk.json`, where the English text is the key. The build stops if the two files have different keys.

## Feedback

If you run into a problem, you can [ask me directly on GitHub](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new) or [submit a fix in a pull request](https://github.com/modx-lab/Dell-Precision-GPU-Control/compare).

---

This independent project is unaffiliated with Dell or NVIDIA.

Licensed under [GPL-3.0](LICENSE). The bundled Inter fonts use the [SIL Open Font License 1.1](src/fonts/LICENSE.txt).
