# Dell Precision GPU Control

[Русский](README.ru.md)

Reduces the heat and power consumption of the NVIDIA graphics card in Dell Precision laptops.

![Main window](screenshots/main.png)

- Limits the core clock: two presets or a custom value
- Turns off Dynamic Boost: on the RTX A2000 the power limit drops from 45 to 40 W
- Shows power draw, temperature, clocks, utilization and standby state
- Lists the processes using the graphics card
- Starts with Windows and restores your settings
- Compact mode, dark and light themes
- English, Russian, Ukrainian

Limiting the clock reduces performance in games and heavy workloads.

## Download

Get the `.exe` from the **Releases** page. No installation is needed. With startup enabled (the default), the program copies itself to `C:\Program Files\Precision-GPU` and creates a scheduled task.

The program is not digitally signed, so Windows SmartScreen may show a warning: select **More info**, then **Run anyway**.

## Requirements

- 64-bit Windows with .NET Framework 4.7.2 or later
- NVIDIA driver
- Administrator rights

## Supported models

Dell Precision 5510–5570, 5680–5690 and 5750–5770. Tested only on the Precision 5560 with an RTX A2000. Available features depend on the graphics card and driver.

## Restore the defaults

Before deleting the program, select **Standard**, turn off **Reduced power limit**, then turn off **Start at Windows sign-in** in the settings. Exit through the icon in the notification area and delete the `.exe` and the `C:\Program Files\Precision-GPU` folder.

## Build

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The result appears in the `build` folder.

## Notes

This is an unofficial program. It is not affiliated with Dell or NVIDIA; their names are trademarks of their respective owners.

The [Inter](https://github.com/rsms/inter) font is distributed under the [SIL Open Font License](src/fonts/LICENSE.txt).
