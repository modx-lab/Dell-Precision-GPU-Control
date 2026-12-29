using System;
using System.Collections.Generic;
using System.Globalization;

[Flags]
enum ClockEvents : ulong
{
    Idle = 1, Power = 4, Hardware = 8, SoftwareHeat = 32, HardwareHeat = 64, Brake = 128
}

sealed class GpuMetrics
{
    public double Watts, Temperature, Load, Core, Memory, UsedMiB, TotalMiB, Bus, Encoder, Decoder;
    public double Limit = double.NaN;
    public HashSet<int> Processes;
    public ClockEvents Events;
    public string Source = "nvidia-smi";

    public static GpuMetrics Parse(string csv, int expected)
    {
        string[] fields = csv.Split(',');
        if (fields.Length != expected || expected < 5) return null;
        Func<int,double> number = i => {
            double v;
            return i < expected && double.TryParse(fields[i], NumberStyles.Float,
                CultureInfo.InvariantCulture, out v) ? v : double.NaN;
        };
        var m = new GpuMetrics {
            Watts = number(0), Temperature = number(1), Load = number(2),
            Core = number(3), Memory = number(4), UsedMiB = number(5),
            TotalMiB = number(6), Bus = number(7), Encoder = number(8), Decoder = number(9)
        };
        var flags = new[] { ClockEvents.Power, ClockEvents.HardwareHeat, ClockEvents.SoftwareHeat,
                            ClockEvents.Brake, ClockEvents.Idle, ClockEvents.Hardware };
        for (int i = 0; i < flags.Length && i + 10 < expected; i++)
            if (fields[i+10].Trim() == "Active") m.Events |= flags[i];
        return m;
    }
}

sealed class SensorReader
{
    SmiReader smi = new SmiReader();
    DateTime retry;

    public void Reset()
    {
        smi = new SmiReader();
        retry = DateTime.MinValue;
    }

    public GpuMetrics Read(string pci, bool details, out string error)
    {
        error = "";
        if (!string.IsNullOrEmpty(pci) && DateTime.UtcNow >= retry)
        {
            var metrics = Nvml.Read(pci, details);
            if (metrics != null) { metrics.Source = "NVML"; return metrics; }
            retry = DateTime.UtcNow.AddMinutes(1);
        }
        return smi.Read(out error);
    }
}
