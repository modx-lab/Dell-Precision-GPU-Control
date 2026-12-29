using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;

partial class Ui
{
    HardwareModel model;
    bool DriverClocks { get { return Thermal.BaseMHz > 0 || Thermal.BoostMHz > 0; } }
    int BaseClock { get { return DriverClocks ? Thermal.BaseMHz : model == null ? 0 : model.Base; } }
    int BoostClock { get { return DriverClocks ? Thermal.BoostMHz : model == null ? 0 : model.Boost; } }
    readonly Capabilities features = new Capabilities();
    Validation checks = new Validation();
    double minPower = double.NaN, maxPower = double.NaN, defaultPower = double.NaN;
    string matchedDevice, lastAdapter;
    Validation adapterChecks;
    string Source { get { return asleep ? "—" : features.Source; } }

    void ReadTelemetry(GpuMetrics m, string report, bool shown)
    {
        checks = new Validation();
        checks.Filter(m);
        hotSpot = checks.Check("Hot Spot C", hotSpot, -40, 160);
        slowdown = checks.Check("Slowdown C", slowdown, 1, 150);
        features.Source = m.Source;
        watts = shown ? checks.Limit(report, "Current Power Limit") : double.NaN;
        if (lastAdapter != adapter || adapterChecks == null)
        {
            lastAdapter = adapter;
            adapterChecks = new Validation();
            minPower = adapterChecks.Limit(adapter, "Min Power Limit");
            defaultPower = adapterChecks.Limit(adapter, "Default Power Limit");
            maxPower = adapterChecks.Limit(adapter, "Max Power Limit");
        }
        checks.Rejected.AddRange(adapterChecks.Rejected);
        string device = Sys.Laptop + "|" + Sys.Gpu + "|" + m.TotalMiB + "|" + Thermal.BaseMHz + "|" + Thermal.BoostMHz;
        if (matchedDevice == device) return;
        matchedDevice = device;
        model = HardwareModel.Find(Sys.Laptop, Sys.Gpu, m.TotalMiB);
        DrawMarks(""); DrawMarks("c");
    }

    static string Capability(bool? value)
    {
        return value.HasValue ? L.T(value.Value ? "Поддерживается" : "Не поддерживается") : "—";
    }

    string Reference(int value, string unit)
    {
        return value > 0 ? Fmt(value, L.T(unit)) : "—";
    }

    void DatabaseInfo()
    {
        var rows = new Dictionary<string,string> {
            { L.T("База моделей"), L.T(model == null ? "Нет совпадения" : "Совпадение") },
            { L.T("Источник данных"), Source },
            { L.T("Лимит ядра"), Capability(features.Core) },
            { L.T("Лимит памяти"), Capability(features.Memory) }
        };
        if (model != null)
        {
            rows.Add(L.T("Справочный TGP"), Reference(model.Tgp, "Вт"));
        }
        if (model != null || DriverClocks)
            rows.Add("Base / Boost", Reference(BaseClock,"МГц") + " / " + Reference(BoostClock,"МГц"));
        F<ItemsControl>("Database").ItemsSource = rows;
    }

    static string Number(double value)
    {
        return double.IsNaN(value) ? "N/A" : value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    // Только разрешённые поля, без вывода команд и процессов
    string Diagnostics(string driver, int boost)
    {
        var lines = new List<string> {
            "Dell Precision GPU Control " + CurrentVersion,
            "Model: " + Sys.Laptop, "BIOS: " + Machine.Bios, "Windows: " + Machine.Windows + " " + Machine.Build,
            "GPU: " + Sys.Gpu, "Architecture: " + Architecture(),
            "VRAM MiB: " + Number(total), "VRAM type: " + MemoryKind(),
            "PCI bus: " + pci, "PCI device: " + Field(adapter,"Device Id"),
            "VBIOS: " + Field(adapter,"VBIOS Version"), "Driver: " + driver,
            "Database: " + (model == null ? "No match" : model.Model + " / " + model.Gpu),
            "Sensors: " + (asleep ? "Standby" : Source),
            "Core control: " + Capabilities.Status(features.Core),
            "Hot spot (NVAPI) C: " + (Source == "—" ? "N/A" : Number(hotSpot)),
            "Core / memory MHz: " + (Source == "—" ? "N/A" : Number(now[iCore]) + " / " + Number(now[iMemory])),
            "Temperature C: " + (Source == "—" ? "N/A" : Number(currentTemp)),
            "Power draw W: " + (Source == "—" ? "N/A" : Number(currentPower)),
            "Memory control: " + Capabilities.Status(features.Memory),
            "Dynamic Boost: " + (boost < 0 ? "Unknown" : boost == 0 ? "Disabled" : "Enabled"),
            "Core max MHz: " + (Sys.HasMaxClock ? Sys.MaxClock.ToString() : "N/A"),
            "Memory steps MHz: " + (steps.Length > 1 ? string.Join(", ", steps.Skip(1)) : "N/A"),
            "Power limit W (min/default/max): " + Number(minPower) + "/" + Number(defaultPower) + "/" + Number(maxPower),
            "Current limit W: " + (Source == "—" ? "N/A" : Number(watts))
        };
        if (model != null && model.Tgp > 0) lines.Add("Reference TGP W: " + model.Tgp);
        if (BaseClock > 0 || BoostClock > 0) lines.Add("Clock source: " + (DriverClocks ? "NVAPI" : "Database"));
        if (BaseClock > 0) lines.Add("Reference base MHz: " + BaseClock);
        if (BoostClock > 0) lines.Add("Reference boost MHz: " + BoostClock);
        if (Source != "—") lines.AddRange(checks.Rejected.Select(s => "Rejected: " + s));
        return string.Join(Environment.NewLine, lines);
    }

    string Architecture()
    {
        string value = Field(adapter,"Product Architecture");
        return value == "—" && model != null ? model.Architecture + " (DB)" : value;
    }

    string MemoryKind()
    {
        return memoryType == "—" && model != null ? model.Memory + " (DB)" : memoryType;
    }
}
