using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using WF = System.Windows.Forms;

// Датчики NVAPI, раскладка данных из LibreHardwareMonitor
static class Thermal
{
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr nvapi_QueryInterface(uint id);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Simple();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Enumerate([Out] IntPtr[] handles, out int count);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Bus(IntPtr handle, out uint bus);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Sensors(IntPtr handle, [In, Out] int[] values);
    // Причины ограничения частоты (PerfCap Reason)
    static int Limits(IntPtr gpu)
    {
        var read = Function<Sensors>(0x3D358A0C);
        int[] data = new int[340];
        data[0] = (1 << 16) | (data.Length * sizeof(int));
        return read != null && read(gpu, data) == 0 ? data[4] & 31 : -1;
    }
    static T Function<T>(uint id) where T : class
    {
        IntPtr p = nvapi_QueryInterface(id);
        return p == IntPtr.Zero ? null : Marshal.GetDelegateForFunctionPointer(p, typeof(T)) as T;
    }

    // NvAPI_GPU_GetAllClockFrequencies, частоты в кГц
    static int GraphicsClock(Sensors read, IntPtr gpu, int type)
    {
        int[] data = new int[2 + 32 * 2];
        data[0] = (3 << 16) | (data.Length * sizeof(int));
        data[1] = type;
        if (read(gpu, data) != 0 || (data[2] & 1) == 0 || data[3] < 100000 || data[3] > 10000000) return 0;
        return (data[3] + 500) / 1000;
    }

    public static int BaseMHz, BoostMHz;
    static string clockDevice;
    public static void ResetClocks() { clockDevice = null; BaseMHz = BoostMHz = 0; }

    public static double Read(string pci, bool temperature, out string memoryType, out int limits)
    {
        memoryType = "—"; limits = -1;
        uint wanted;
        var parts = pci.Split(':');
        if (parts.Length != 3 || !uint.TryParse(parts[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out wanted)) return double.NaN;
        try
        {
            var start = Function<Simple>(0x0150E828);
            var stop = Function<Simple>(0xD22BDD7E);
            if (start == null || stop == null || start() != 0) return double.NaN;
            try
            {
                var list = Function<Enumerate>(0xE5AC921F);
                var bus = Function<Bus>(0x1BE0B8E5);
                var read = Function<Sensors>(0x65FE3AAD);
                var handles = new IntPtr[64];
                int count;
                if (list == null || bus == null || list(handles, out count) != 0) return double.NaN;
                for (int i = 0; i < count; i++)
                {
                    uint id;
                    if (bus(handles[i], out id) != 0 || id != wanted) continue;
                    if (clockDevice != pci)
                    {
                        ResetClocks();
                        var clocks = Function<Sensors>(0xDCB616C3);
                        if (clocks != null)
                        {
                            BaseMHz = GraphicsClock(clocks, handles[i], 1);
                            BoostMHz = GraphicsClock(clocks, handles[i], 2);
                            if (BaseMHz > BoostMHz && BoostMHz > 0) BaseMHz = BoostMHz = 0;
                        }
                        clockDevice = pci;
                    }
                    // NvAPI_GPU_GetRamType
                    var ram = Function<Bus>(0x57F7CAAC);
                    uint kind;
                    if (ram != null && ram(handles[i], out kind) == 0)
                    {
                        switch (kind)
                        {
                            case 8: memoryType = "GDDR5"; break;
                            case 10: memoryType = "GDDR5X"; break;
                            case 14: memoryType = "GDDR6"; break;
                        }
                    }
                    limits = Limits(handles[i]);
                    if (!temperature || read == null) break;
                    int[] data = new int[2 + 8 + 32];
                    data[0] = (2 << 16) | (data.Length * sizeof(int));
                    data[1] = 3;
                    if (read(handles[i], data) != 0) break;
                    // data[10] ядро, data[11] Hot Spot
                    double hot = data[11] / 256.0;
                    if (hot > 0 && hot < 150 && data[11] >= data[10]) return hot;
                }
            }
            finally { stop(); }
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        catch (BadImageFormatException) { }
        return double.NaN;
    }
}
