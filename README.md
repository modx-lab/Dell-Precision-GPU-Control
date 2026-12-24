# Dell Precision GPU Control

**English** · [Русский](README.ru.md) · [Download for Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Limit the clock speed and power draw of your NVIDIA GPU to reduce heat and energy use on a Dell Precision laptop.

![Dell Precision GPU Control main window](screenshots/main.png)

## Choose a mode

| Goal | What to do |
| --- | --- |
| Reduce heat | Choose one of two presets or set a custom core clock limit. |
| Lower the power limit | Enable **Reduced power limit** to disable Dynamic Boost. On the tested RTX A2000, the limit dropped from 45 W to 40 W. |
| Restore default settings | Select **Standard** and turn off **Reduced power limit**. |

Limiting the clock speed can reduce performance in games and demanding applications.

## Compatibility

**Tested only on a Dell Precision 5560 with an RTX A2000.** On Precision models 5510–5570, 5680–5690 and 5750–5770, available features depend on the GPU and driver.

You need 64-bit Windows, .NET Framework 4.7.2 or later, an NVIDIA driver and administrator rights.

## First run

1. Download the `.exe` from [Releases](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) and run it as administrator. No installer is required.
2. Choose a mode and check temperature and power draw under your usual workload. The window also shows clock speeds, GPU utilization, standby status and processes using the GPU.
3. Choose a language (English, Russian or Ukrainian) and a light or dark theme in settings. Use compact mode to keep an eye on GPU readings.

**Start at Windows sign-in is enabled by default.** The app copies itself to `C:\Program Files\Precision-GPU`, creates a scheduled task and restores your settings at sign-in.

Windows SmartScreen may display a warning because the app is unsigned.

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
