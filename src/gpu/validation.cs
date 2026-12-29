using System;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Допустимые пределы показаний, без привязки к TGP
sealed class Validation
{
    public readonly List<string> Rejected = new List<string>();

    public double Check(string name, double value, double low, double high)
    {
        if (double.IsNaN(value) || (value >= low && value <= high)) return value;
        Rejected.Add(name + ": " + value.ToString(CultureInfo.InvariantCulture) + " (out of range)");
        return double.NaN;
    }

    public double Limit(string report, string name)
    {
        Match line = Regex.Match(report, @"(?m)^[ \t]*" + Regex.Escape(name) + @"[ \t]*:[ \t]*([^\r\n]*)");
        if (!line.Success && name == "Current Power Limit") return Limit(report, "Power Limit");
        if (!line.Success) return double.NaN;
        Match watts = Regex.Match(line.Groups[1].Value.Trim(), @"^(-?\d+(?:\.\d+)?)\s*W$");
        double value;
        if (!double.TryParse(watts.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return double.NaN;
        return Check(name + " (W)", value, 0.001, 1000);
    }

    public void Filter(GpuMetrics m)
    {
        m.Temperature = Check("GPU C", m.Temperature, -40, 150);
        m.Watts = Check("Power W", m.Watts, 0, 1000);
        m.Core = Check("Core MHz", m.Core, 0, 10000);
        m.Memory = Check("Memory MHz", m.Memory, 0, 50000);
        m.Load = Check("GPU %", m.Load, 0, 100);
        m.Bus = Check("Bus %", m.Bus, 0, 100);
        m.Encoder = Check("Encoder %", m.Encoder, 0, 100);
        m.Decoder = Check("Decoder %", m.Decoder, 0, 100);
        m.TotalMiB = Check("Total MiB", m.TotalMiB, 1, 1048576);
        m.UsedMiB = Check("Used MiB", m.UsedMiB, 0, double.IsNaN(m.TotalMiB) ? 1048576 : m.TotalMiB);
    }
}
