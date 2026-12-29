using System;
using System.Linq;

sealed class SmiReader
{
    const string Basic = "power.draw,temperature.gpu,utilization.gpu,clocks.gr,clocks.mem";
    const string Extra = ",memory.used,memory.total,utilization.memory,utilization.encoder,utilization.decoder";
    const string Reasons = ",clocks_event_reasons.sw_power_cap,clocks_event_reasons.hw_thermal_slowdown,clocks_event_reasons.sw_thermal_slowdown,clocks_event_reasons.hw_power_brake_slowdown,clocks_event_reasons.gpu_idle,clocks_event_reasons.hw_slowdown";
    string query = Basic + Extra + Reasons;
    // Старые драйверы знают не все поля
    public GpuMetrics Read(out string result)
    {
        result = "";
        foreach (string fields in new[] { query, Basic + Extra + Reasons.Replace("clocks_event", "clocks_throttle"), Basic + Extra, Basic + ",memory.used,memory.total", Basic }.Distinct())
        {
            int code = Sys.Exec("nvidia-smi.exe", "-i 0 --query-gpu=" + fields + " --format=csv,noheader,nounits", out result);
            if (code == 0) { query = fields; return GpuMetrics.Parse(result, fields.Split(',').Length); }
            if (code != 2 && result.IndexOf("not a valid field", StringComparison.OrdinalIgnoreCase) < 0) break;
        }
        return null;
    }
}
