using System;
using System.Runtime.InteropServices;

static class Nvml
{
    const string Lib = "nvml.dll";
    [StructLayout(LayoutKind.Sequential)] struct Memory { public ulong Total, Free, Used; }
    [StructLayout(LayoutKind.Sequential)] struct Load { public uint Gpu, Bus; }

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlInit_v2();
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlShutdown();
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetHandleByPciBusId_v2(string pci, out IntPtr device);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetPowerUsage(IntPtr d, out uint mw);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetTemperature(IntPtr d, uint sensor, out uint c);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetUtilizationRates(IntPtr d, out Load load);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetClockInfo(IntPtr d, uint type, out uint mhz);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetMemoryInfo(IntPtr d, out Memory memory);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetEncoderUtilization(IntPtr d, out uint value, out uint period);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetDecoderUtilization(IntPtr d, out uint value, out uint period);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetCurrentClocksThrottleReasons(IntPtr d, out ClockEvents events);

    public static GpuMetrics Read(string pci)
    {
        try
        {
            if (nvmlInit_v2() != 0) return null;
            try
            {
                IntPtr d;
                uint mw, temp, core, mem, enc, dec, period;
                Memory ram;
                Load load;
                ClockEvents events;
                if (nvmlDeviceGetHandleByPciBusId_v2(pci, out d) != 0 ||
                    nvmlDeviceGetPowerUsage(d, out mw) != 0 ||
                    nvmlDeviceGetTemperature(d, 0, out temp) != 0 ||
                    nvmlDeviceGetUtilizationRates(d, out load) != 0 ||
                    nvmlDeviceGetClockInfo(d, 0, out core) != 0 ||
                    nvmlDeviceGetClockInfo(d, 2, out mem) != 0 ||
                    nvmlDeviceGetMemoryInfo(d, out ram) != 0 ||
                    nvmlDeviceGetCurrentClocksThrottleReasons(d, out events) != 0) return null;

                const double MiB = 1048576;
                return new GpuMetrics {
                    Watts = mw / 1000.0, Temperature = temp, Core = core, Memory = mem,
                    Load = load.Gpu, Bus = load.Bus, Events = events,
                    TotalMiB = ram.Total / MiB, UsedMiB = ram.Used / MiB,
                    Encoder = nvmlDeviceGetEncoderUtilization(d, out enc, out period) == 0 ? enc : double.NaN,
                    Decoder = nvmlDeviceGetDecoderUtilization(d, out dec, out period) == 0 ? dec : double.NaN
                };
            }
            finally { nvmlShutdown(); }
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        catch (BadImageFormatException) { }
        return null;
    }
}
