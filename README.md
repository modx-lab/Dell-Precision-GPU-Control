# Dell Precision GPU Control [v1.0.5](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/tag/v1.0.5)

**English** · [Русский](README.ru.md) · [Українська](README.uk.md) · [Download for Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Limit the clock speed and power draw of your NVIDIA GPU to reduce heat and energy use on a Dell Precision laptop.

<img src="screenshots/main-en.png" width="600" alt="Main window">

*GPU readings and processes are examples.*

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

| Dell Precision | NVIDIA GPU options | Documentation |
| --- | --- | --- |
| [5510](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation) | Quadro M1000M | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation/resources/manuals) |
| [5520](https://i.dell.com/sites/doccontent/shared-content/data-sheets/en/Documents/Precision-5520-Spec-Sheet.pdf#page=2) | Quadro M1200 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-5520-laptop/resources/manuals) |
| [5530](https://dl.dell.com/topicspdf/precision-15-5530-laptop_specifications_en-us.pdf#page=10) | Quadro P1000, Quadro P2000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-5530-laptop/resources/manuals) |
| [5540](https://i.dell.com/sites/csdocuments/shared-content_data-sheets_documents/en/precision-5540-spec-sheet.pdf#page=4) | Quadro T1000, Quadro T2000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-5540-laptop/resources/manuals) |
| [5550](https://www.dell.com/en-us/shop/workstations-isv-certified/spd/precision-15-5550-laptop) | Quadro T1000, Quadro T2000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-5550-laptop/manuals) |
| [5560](https://downloads.dell.com/topicspdf/precision-15-5560-laptop_Owners-Manual_en-us.pdf#page=20) | T1200, **RTX A2000** | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-5560-laptop/manuals) |
| [5570](https://www.dell.com/en-us/shop/laptops-2-in-1-pcs/spd/precision-15-5570-laptop) | RTX A1000, RTX A2000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-5570-laptop/manuals) |
| [5680](https://www.dell.com/en-us/shop/laptops/spd/precision-16-5680-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-16-5680-laptop/resources/manuals) |
| [5690](https://www.dell.com/en-us/shop/dell-laptops/precision-5690-workstation/spd/precision-16-5690-laptop) | RTX 1000 Ada, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-16-5690-laptop/resources/manuals) |
| [5750](https://dl.dell.com/topicspdf/precision-17-5750-laptop_Owners-Manual_en-us.pdf#page=14) | Quadro T2000, Quadro RTX 3000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-5750-laptop/resources/manuals) |
| [5760](https://dl.dell.com/topicspdf/precision-17-5760-laptop_users-guide_en-us.pdf#page=19) | RTX A2000, RTX A3000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-5760-laptop/resources/manuals) |
| [5770](https://www.dell.com/en-us/shop/dell-laptops-and-notebooks/spd/precision-17-5770-laptop) | RTX A2000, RTX A3000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-5770-laptop/resources/manuals) |
| [7510](https://i.dell.com/sites/csdocuments/Shared-Content_data-Sheets_Documents/en/us/Dell_Precision_15_7000_Series_7510_Spec_Sheet.pdf#page=2) | Quadro M1000M, Quadro M2000M | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-m7510-workstation/resources/manuals) |
| [7520](https://i.dell.com/sites/doccontent/shared-content/data-sheets/en/Documents/Precision-7520-Spec-Sheet.pdf#page=2) | Quadro M1200, Quadro M2200 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-7520-laptop/resources/manuals) |
| [7530](https://i.dell.com/sites/csdocuments/Product_Docs/en/precision-7530-spec-sheet.pdf#page=4) | Quadro P1000, Quadro P2000, Quadro P3200 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-7530-laptop/resources/manuals) |
| [7540](https://i.dell.com/sites/csdocuments/shared-content_data-sheets_documents/en/us/861_dell_precision_7540_spec_sheet.pdf#page=4) | Quadro T1000, Quadro T2000, Quadro RTX 3000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-7540-laptop/manuals) |
| [7550](https://downloads.dell.com/topicspdf/precision-15-7550-laptop_Users-Guide_en-us.pdf#page=5) | Quadro T1000, Quadro T2000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-7550-laptop/resources/manuals) |
| [7560](https://downloads.dell.com/topicspdf/precision-15-7560-laptop_Owners-Manual6_en-us.pdf#page=4) | T1200, RTX A2000, RTX A3000, RTX A4000, RTX A5000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-15-7560-laptop/resources/manuals) |
| [7670](https://i.dell.com/sites/csdocuments/Merchandizing_Docs/ja/mws-precision-7670-spec-sheet-jp.pdf#page=7) | RTX A1000, RTX A2000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-16-7670-laptop/resources/manuals) |
| [7680](https://www.dell.com/fr-ch/shop/cty/pdp/spd/precision-16-7680-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-16-7680-laptop/resources/manuals) |
| [7710](https://dl.dell.com/topicspdf/precision-m7710-workstation_owners-manual_en-us.pdf#page=51) | Quadro M3000M, Quadro M4000M, Quadro M5000M | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-m7710-workstation/resources/manuals) |
| [7720](https://dl.dell.com/topicspdf/precision-17-7720-laptop_owners-manual_en-us.pdf#page=59) | Quadro M1200, Quadro P3000, Quadro P4000, Quadro P5000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-7720-laptop/resources/manuals) |
| [7730](https://i.dell.com/sites/csdocuments/Product_Docs/en/precision-7730-spec-sheet.pdf#page=4) | Quadro P3200, Quadro P4200, Quadro P5200 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-7730-laptop/resources/manuals) |
| [7740](https://downloads.dell.com/topicspdf/precision-17-7740-laptop_Owners-Manual_en-us.pdf#page=15) | Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-7740-laptop/resources/manuals) |
| [7750](https://dl.dell.com/topicspdf/precision-17-7750-laptop_users-guide_en-us.pdf#page=5) | Quadro T1000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-7750-laptop/resources/manuals) |
| [7760](https://dl.dell.com/topicspdf/precision-17-7760-laptop_owners-manual_en-us.pdf#page=21) | T1200, RTX A3000, RTX A4000, RTX A5000 | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-7760-laptop/resources/manuals) |
| [7770](https://www.dell.com/en-us/shop/dell-laptops/precision-7770-workstation/spd/precision-17-7770-laptop) | RTX A1000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-7770-laptop/resources/manuals) |
| [7780](https://www.dell.com/en-us/shop/dell-laptops/precision-7780-workstation/spd/precision-17-7780-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada | [Manuals](https://www.dell.com/support/product-details/en-us/product/precision-17-7780-laptop/resources/manuals) |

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

<img src="screenshots/info-en.png" width="600" alt="GPU information">

## Settings

Click the gear in the upper-right corner to choose English, Russian or Ukrainian, switch between dark, light and system themes, or change compact mode and startup preferences.

**On battery** temporarily switches profiles. Reconnecting AC restores your previous settings. **Tray icon** can show temperature, power draw or utilization.

**Restore clock limits** is on by default. After Windows resumes or the driver reconnects, the app waits for the GPU to wake before reapplying limits. Turning it off leaves startup and battery profiles unchanged.

Under **GitHub updates**, click **Check** to compare your version with the latest release. The app only contacts GitHub on request. You choose whether to open the release page and install an update.

<img src="screenshots/settings-en.png" width="600" alt="Settings">

**Start at Windows sign-in is enabled by default.** The app copies itself to `C:\Program Files\Precision-GPU`, creates a scheduled task and restores your settings at sign-in.

Windows SmartScreen may display a warning because the app is unsigned.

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
