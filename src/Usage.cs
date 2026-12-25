using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Win32;

// Загрузка GPU и видеопамять по процессам (счётчики Windows)
static class Usage
{
    [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern uint PdhOpenQueryW(string source, IntPtr user, out IntPtr query);
    [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern uint PdhAddEnglishCounterW(IntPtr query, string path, IntPtr user, out IntPtr counter);
    [DllImport("pdh.dll")] static extern uint PdhCollectQueryData(IntPtr query);
    [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern uint PdhGetFormattedCounterArrayW(IntPtr counter, uint format, ref int size, out int count, IntPtr items);
    [StructLayout(LayoutKind.Sequential)] struct Item { public IntPtr Name; public uint Status; public double Value; }

    static IntPtr query, engines, memory;
    static bool failed, primed;

    public sealed class Load { public double Gpu = double.NaN, Vram = double.NaN; }

    // LUID видеокарты NVIDIA
    static string Adapter()
    {
        string luid = null; long seen = -1;
        using (RegistryKey all = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\DirectX"))
            if (all != null) foreach (string id in all.GetSubKeyNames())
                using (RegistryKey k = all.OpenSubKey(id))
                {
                    if (k == null) continue;
                    object vendor = k.GetValue("VendorId"), value = k.GetValue("AdapterLuid"), last = k.GetValue("LastSeen");
                    if (!(vendor is int) || (int)vendor != 0x10DE || !(value is long) || (long)value == 0) continue;
                    long time = last is long ? (long)last : 0;
                    if (time > seen) { seen = time; luid = string.Format("_luid_0x{0:X8}_0x{1:X8}_", (long)value >> 32, (long)value & 0xFFFFFFFF); }
                }
        return luid;
    }

    // Все значения счётчика
    static void Each(IntPtr counter, Action<string, double> add)
    {
        int size = 0, count;
        if (PdhGetFormattedCounterArrayW(counter, 0x200, ref size, out count, IntPtr.Zero) != 0x800007D2 || size == 0) return;
        IntPtr buffer = Marshal.AllocHGlobal(size);
        try
        {
            if (PdhGetFormattedCounterArrayW(counter, 0x200, ref size, out count, buffer) != 0) return;
            for (int i = 0; i < count; i++)
            {
                Item item = (Item)Marshal.PtrToStructure(new IntPtr(buffer.ToInt64() + i * Marshal.SizeOf(typeof(Item))), typeof(Item));
                if (item.Status <= 1) add(Marshal.PtrToStringUni(item.Name), item.Value);
            }
        }
        finally { Marshal.FreeHGlobal(buffer); }
    }

    public static Dictionary<int, Load> Read()
    {
        var result = new Dictionary<int, Load>();
        if (failed) return result;
        try
        {
            if (query == IntPtr.Zero && (PdhOpenQueryW(null, IntPtr.Zero, out query) != 0 ||
                PdhAddEnglishCounterW(query, @"\GPU Engine(*)\Utilization Percentage", IntPtr.Zero, out engines) != 0 ||
                PdhAddEnglishCounterW(query, @"\GPU Process Memory(*)\Dedicated Usage", IntPtr.Zero, out memory) != 0)) { failed = true; return result; }
            string adapter = Adapter();
            if (adapter == null || PdhCollectQueryData(query) != 0) return result;
            // Имя вида pid_1234_luid_…
            Func<string, Load> find = name =>
            {
                int pid, end = name.IndexOf(adapter, StringComparison.OrdinalIgnoreCase); Load load;
                if (end < 5 || !int.TryParse(name.Substring(4, end - 4), NumberStyles.None, CultureInfo.InvariantCulture, out pid)) return null;
                if (!result.TryGetValue(pid, out load)) result[pid] = load = new Load();
                return load;
            };
            Each(memory, (name, value) => { Load l = find(name); if (l != null) l.Vram = (double.IsNaN(l.Vram) ? 0 : l.Vram) + value / 1048576; });
            // Как в Диспетчере задач: самый загруженный блок
            Each(engines, (name, value) => { Load l = find(name); if (l != null) l.Gpu = double.IsNaN(l.Gpu) ? value : Math.Max(l.Gpu, value); });
            if (primed) foreach (Load l in result.Values) if (double.IsNaN(l.Gpu)) l.Gpu = 0;
            primed = true;
        }
        catch (DllNotFoundException) { failed = true; }
        catch (EntryPointNotFoundException) { failed = true; }
        catch (System.IO.IOException) { }
        catch (System.Security.SecurityException) { }
        catch (UnauthorizedAccessException) { }
        return result;
    }
}
