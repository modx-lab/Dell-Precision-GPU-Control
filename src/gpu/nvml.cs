using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

static class Nvml
{
    const string Lib = "nvml.dll";
    [StructLayout(LayoutKind.Sequential)] struct Memory { public ulong Total, Free, Used; }
    [StructLayout(LayoutKind.Sequential)] struct Load { public uint Gpu, Bus; }
    [StructLayout(LayoutKind.Sequential)] struct ProcessInfo { public uint Id; public ulong Memory; public uint GpuInstance, ComputeInstance; }
    delegate int ListProcesses(IntPtr d, ref uint count, ProcessInfo[] list);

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
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetHandleByIndex_v2(uint index, out IntPtr device);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetPowerManagementLimit(IntPtr d, out uint mw);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetEnforcedPowerLimit(IntPtr d, out uint mw);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceSetGpuLockedClocks(IntPtr d, uint min, uint max);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceResetGpuLockedClocks(IntPtr d);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceSetMemoryLockedClocks(IntPtr d, uint min, uint max);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceResetMemoryLockedClocks(IntPtr d);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceSetApplicationsClocks(IntPtr d, uint mem, uint core);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceResetApplicationsClocks(IntPtr d);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetSupportedMemoryClocks(IntPtr d, ref uint count, [Out] uint[] mhz);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetSupportedGraphicsClocks(IntPtr d, uint mem, ref uint count, [Out] uint[] mhz);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetGraphicsRunningProcesses_v3(IntPtr d, ref uint count, [Out] ProcessInfo[] list);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetComputeRunningProcesses_v3(IntPtr d, ref uint count, [Out] ProcessInfo[] list);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetGraphicsRunningProcesses_v2(IntPtr d, ref uint count, [Out] ProcessInfo[] list);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport(Lib, ExactSpelling = true)] static extern int nvmlDeviceGetComputeRunningProcesses_v2(IntPtr d, ref uint count, [Out] ProcessInfo[] list);

    public const int Unavailable = -1, Ok = 0, NotSupported = 3;
    const int TooSmall = 7;

    // Карта 0, как в nvidia-smi -i 0
    static int Use(Func<IntPtr, int> action)
    {
        try
        {
            if (nvmlInit_v2() != Ok) return Unavailable;
            try
            {
                IntPtr d;
                return nvmlDeviceGetHandleByIndex_v2(0, out d) == Ok ? action(d) : Unavailable;
            }
            finally { nvmlShutdown(); }
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        catch (BadImageFormatException) { }
        return Unavailable;
    }

    // Нулевой предел снимает ограничение
    public static int LockCore(int min, int max)
    {
        return Use(d => max > 0 ? nvmlDeviceSetGpuLockedClocks(d, (uint)min, (uint)max) : nvmlDeviceResetGpuLockedClocks(d));
    }

    public static int LockMemory(int min, int max)
    {
        return Use(d => max > 0 ? nvmlDeviceSetMemoryLockedClocks(d, (uint)min, (uint)max) : nvmlDeviceResetMemoryLockedClocks(d));
    }

    public static int SetApplications(int mem, int core)
    {
        return Use(d => core > 0 ? nvmlDeviceSetApplicationsClocks(d, (uint)mem, (uint)core) : nvmlDeviceResetApplicationsClocks(d));
    }

    // Строки «память,ядро», null при ошибке
    public static string SupportedClocks()
    {
        var rows = new List<string>();
        int code = Use(d => {
            uint count = 64;
            var memory = new uint[count];
            int r = nvmlDeviceGetSupportedMemoryClocks(d, ref count, memory);
            if (r != Ok) return r;
            for (int i = 0; i < count; i++)
            {
                uint size = 1024;
                var core = new uint[size];
                r = nvmlDeviceGetSupportedGraphicsClocks(d, memory[i], ref size, core);
                if (r != Ok) return r;
                for (int j = 0; j < size; j++) rows.Add(memory[i] + "," + core[j]);
            }
            return Ok;
        });
        return code == Ok && rows.Count > 0 ? string.Join("\n", rows) : null;
    }

    static bool AddProcesses(ListProcesses read, IntPtr d, HashSet<int> ids)
    {
        for (uint size = 128; size <= 4096; size *= 2)
        {
            uint count = size;
            var list = new ProcessInfo[size];
            int code = read(d, ref count, list);
            if (code == TooSmall) continue;
            if (code != Ok) return false;
            for (int i = 0; i < count && i < size; i++) if (list[i].Id != 0) ids.Add((int)list[i].Id);
            return true;
        }
        return false;
    }

    // null, если драйвер не дал список
    static HashSet<int> Processes(IntPtr d)
    {
        var ids = new HashSet<int>();
        try
        {
            return AddProcesses(nvmlDeviceGetGraphicsRunningProcesses_v3, d, ids) &&
                AddProcesses(nvmlDeviceGetComputeRunningProcesses_v3, d, ids) ? ids : null;
        }
        catch (EntryPointNotFoundException) { }
        ids.Clear();
        try
        {
            return AddProcesses(nvmlDeviceGetGraphicsRunningProcesses_v2, d, ids) &&
                AddProcesses(nvmlDeviceGetComputeRunningProcesses_v2, d, ids) ? ids : null;
        }
        catch (EntryPointNotFoundException) { return null; }
    }

    public static GpuMetrics Read(string pci, bool details)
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
                uint cap;
                return new GpuMetrics {
                    // Первый запрос поддерживают не все драйверы
                    Limit = details && (nvmlDeviceGetPowerManagementLimit(d, out cap) == 0 ||
                        nvmlDeviceGetEnforcedPowerLimit(d, out cap) == 0) ? cap / 1000.0 : double.NaN,
                    Processes = details ? Processes(d) : null,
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
