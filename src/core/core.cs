using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using Timer = System.Windows.Forms.Timer;

[assembly: System.Reflection.AssemblyTitle("Dell Precision GPU Control")]
[assembly: System.Reflection.AssemblyProduct("Dell Precision GPU Control")]
[assembly: System.Reflection.AssemblyVersion("1.0.15.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.0.15")]
// Точное округление размеров в WPF
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.7.2", FrameworkDisplayName = ".NET Framework 4.7.2")]

// Процесс на видеокарте
sealed class Proc : System.ComponentModel.INotifyPropertyChanged
{
    public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    public string Name { get; set; }
    public string Path { get; set; }
    public string Dir { get; set; }
    public int Id { get; set; }
    // Нет данных — NaN
    public double Load { get; private set; }
    public double Memory { get; private set; }
    public string Gpu { get { return double.IsNaN(Load) ? "—" : Load.ToString("0"); } }
    public string Vram { get { return double.IsNaN(Memory) ? "—" : Memory.ToString("0"); } }
    public void Set(double load, double memory)
    {
        Load = Math.Round(load, MidpointRounding.AwayFromZero); Memory = Math.Round(memory, MidpointRounding.AwayFromZero);
        if (PropertyChanged != null) PropertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(null));
    }

    // Столбец × 2: 0 — имя, 1 — PID, 2 — GPU, 3 — VRAM. Нечётное — по убыванию
    public static List<Proc> Sorted(IEnumerable<Proc> list, int order)
    {
        int column = order / 2, sign = order % 2 == 0 ? 1 : -1;
        var r = new List<Proc>(list);
        r.Sort((x, y) =>
        {
            if (column == 1) return sign * x.Id.CompareTo(y.Id);
            double a = column == 2 ? x.Load : x.Memory, b = column == 2 ? y.Load : y.Memory;
            // Строки без данных в конце
            if (column > 1 && double.IsNaN(a) != double.IsNaN(b)) return double.IsNaN(a) ? 1 : -1;
            if (column > 1 && a.CompareTo(b) != 0) return sign * a.CompareTo(b);
            int name = string.Compare(x.Name, y.Name, StringComparison.CurrentCultureIgnoreCase);
            return name != 0 ? (column == 0 ? sign : 1) * name : x.Id.CompareTo(y.Id);
        });
        return r;
    }
}

static class Sys
{
    public const string Name = "Precision-GPU";
    const string Folder = "Dell Precision GPU Control";
    const string Old = "GPU-A2000";
    public static string Gpu = "", Laptop = "";
    public static int MaxClock = 2100;
    public static bool HasMaxClock;
    static readonly string ProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
    static readonly string Dir = Path.Combine(ProgramFiles, Folder);
    static readonly string Exe = Path.Combine(Dir, Folder + ".exe");
    static readonly string Options = Path.Combine(Application.StartupPath, "options.ini");
    static readonly string StartupOptions = Path.Combine(Dir, "options.ini");
    static readonly object SettingsLock = new object();
    static bool Mirror;
    static bool Separate { get { return !string.Equals(Options, StartupOptions, StringComparison.OrdinalIgnoreCase); } }

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)] static extern int CM_Locate_DevNodeW(out uint dev, string id, uint flags);
    [DllImport("cfgmgr32.dll")] static extern int CM_Get_DevNode_Status(out uint status, out uint problem, uint dev, uint flags);
    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)] static extern int CM_Get_DevNode_PropertyW(uint dev, ref PropKey key, out uint type, byte[] data, ref uint size, uint flags);
    [StructLayout(LayoutKind.Sequential)] struct PropKey { public Guid Id; public uint Pid; }
    static PropKey powerData = new PropKey { Id = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), Pid = 32 }; // DEVPKEY_Device_PowerData
    static string boostId, gpuId;

    // Подключённое устройство по значению в реестре
    static string Find(string bus, string prefix, string name, string want)
    {
        const string Enum = @"SYSTEM\CurrentControlSet\Enum\";
        uint dev;
        using (RegistryKey b = Registry.LocalMachine.OpenSubKey(Enum + bus))
            foreach (string hw in b.GetSubKeyNames())
            {
                if (!hw.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
                using (RegistryKey k = b.OpenSubKey(hw))
                    foreach (string n in k.GetSubKeyNames())
                    {
                        string id = bus + @"\" + hw + @"\" + n;
                        if (want.Equals(Registry.GetValue(@"HKEY_LOCAL_MACHINE\" + Enum + id, name, "") as string, StringComparison.OrdinalIgnoreCase) && CM_Locate_DevNodeW(out dev, id, 0) == 0) return id;
                    }
            }
        return null;
    }

    // Питание D3, проверка не будит карту
    public static bool Asleep()
    {
        uint dev, type, size = 256; byte[] d = new byte[size];
        if (gpuId == null) gpuId = Find("PCI", "VEN_10DE", "ClassGUID", "{4d36e968-e325-11ce-bfc1-08002be10318}");
        return gpuId != null && CM_Locate_DevNodeW(out dev, gpuId, 0) == 0 && CM_Get_DevNode_PropertyW(dev, ref powerData, out type, d, ref size, 0) == 0 && BitConverter.ToInt32(d, 4) == 4;
    }

    // -1 нет устройства, 0 отключено, 1 работает
    public static int BoostState()
    {
        uint dev, st, problem;
        if (boostId == null) boostId = Find("ACPI", "NVDA", "Service", "nvpcf");
        if (boostId == null || CM_Locate_DevNodeW(out dev, boostId, 0) != 0) return -1;
        if (CM_Get_DevNode_Status(out st, out problem, dev, 0) != 0) return -1;
        return problem == 22 ? 0 : 1;
    }

    // null при успехе, иначе текст ошибки
    public static string SetBoost(bool on)
    {
        string o;
        int c = Exec("pnputil.exe", (on ? "/enable-device" : "/disable-device") + " \"" + boostId + "\"", out o);
        if (c == 3010) return L.T("a restart is required to complete the operation");
        return BoostState() == (on ? 1 : 0) ? null : L.T("code ") + c + " " + o.Replace("\r\n", " ");
    }

    static string SmiPath()
    {
        string p = Path.Combine(Environment.SystemDirectory, "nvidia-smi.exe");
        if (File.Exists(p)) return p;
        p = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"NVIDIA Corporation\NVSMI\nvidia-smi.exe");
        if (File.Exists(p)) return p;
        try
        {
            foreach (string d in Directory.GetDirectories(Path.Combine(Environment.SystemDirectory, @"DriverStore\FileRepository"), "nv*"))
                if (File.Exists(Path.Combine(d, "nvidia-smi.exe"))) return Path.Combine(d, "nvidia-smi.exe");
        }
        catch (Exception) { }
        return p;
    }

    // Имя карты и максимальная частота
    public static bool Detect()
    {
        Laptop = (Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\BIOS", "SystemProductName", "") as string ?? "").Trim();
        string maker = (Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\BIOS", "SystemManufacturer", "") as string ?? "").Trim();
        if (maker.StartsWith("Dell", StringComparison.OrdinalIgnoreCase)) maker = "Dell";
        if (!Laptop.StartsWith(maker, StringComparison.OrdinalIgnoreCase)) Laptop = maker + " " + Laptop;
        string data;
        if (Exec("nvidia-smi.exe", "-i 0 --query-gpu=name,clocks.max.gr --format=csv,noheader,nounits", out data) != 0)
        {
            if (Exec("nvidia-smi.exe", "-i 0 --query-gpu=name --format=csv,noheader,nounits", out data) != 0) return false;
        }
        string[] f = data.Split(',');
        if (String.IsNullOrWhiteSpace(f[0])) return false;
        Gpu = f[0].Trim();
        if (!Gpu.StartsWith("NVIDIA", StringComparison.OrdinalIgnoreCase)) Gpu = "NVIDIA " + Gpu;
        int m, mem;
        if (f.Length < 2 || !int.TryParse(f[1].Trim(), out m) || m < 600)
            m = SelectClock(SupportedClocks(), int.MaxValue, out mem);
        HasMaxClock = m >= 600;
        MaxClock = HasMaxClock ? m : 2100;
        return true;
    }

    // Только параметры, которые сохраняли предыдущие версии, включая старое имя Lang.
    static readonly HashSet<string> RegistrySettings = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "LimitMHz", "MemoryMHz", "NoBoost", "Autostart", "AutoRestore", "AutoUpdates", "BatteryMode",
        "Theme", "Compact", "Language", "Lang", "TrayMode", "ProcessSort", "MemoryRow"
    };

    // До первого чтения языка, темы и профилей.
    public static void Migrate()
    {
        Mirror = Separate && File.Exists(StartupOptions) && File.Exists(Path.Combine(Environment.SystemDirectory, "Tasks", Name));
        // Задача уже удалена, если пользователь отключил запуск из установленной копии.
        int enabled;
        bool disabled = Separate && File.Exists(StartupOptions) && TryRead(StartupOptions, "Autostart", out enabled) && enabled == 0;
        if ((Mirror || disabled) && File.GetLastWriteTimeUtc(StartupOptions) > File.GetLastWriteTimeUtc(Options))
            File.Copy(StartupOptions, Options, true);
        bool existing = File.Exists(Options);

        var values = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var keys = new Dictionary<string, Dictionary<string, int>>();
        foreach (string id in new[] { Old, Name })
        {
            string path = @"SOFTWARE\" + id;
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(path))
            {
                if (key == null) continue;
                var imported = new Dictionary<string, int>();
                foreach (string n in key.GetValueNames())
                {
                    if (!RegistrySettings.Contains(n)) continue;
                    object value = key.GetValue(n);
                    if (value is int) imported[n] = values[n] = (int)value;
                }
                if (imported.Count > 0) keys.Add(path, imported);
            }
        }
        if (keys.Count == 0) return;

        // При ошибке записи следующий запуск повторит перенос целиком.
        string temp = Options + "." + Guid.NewGuid().ToString("N");
        try
        {
            if (existing) File.Copy(Options, temp);
            foreach (var entry in values)
            {
                int current;
                if (!existing || !TryRead(Options, entry.Key, out current)) Save(temp, entry.Key, entry.Value);
            }
            if (existing) File.Replace(temp, Options, null);
            else if (values.Count > 0) File.Move(temp, Options);
        }
        finally { File.Delete(temp); }
        // Не удаляем строки, вложенные разделы и значения, изменившиеся во время переноса.
        foreach (var source in keys)
        {
            string path = source.Key;
            bool empty;
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(path, true))
            {
                if (key == null) continue;
                foreach (var entry in source.Value)
                {
                    int saved;
                    if (TryRead(Options, entry.Key, out saved) && object.Equals(key.GetValue(entry.Key), entry.Value))
                        key.DeleteValue(entry.Key, false);
                }
                empty = key.ValueCount == 0 && key.SubKeyCount == 0;
            }
            if (empty) Registry.LocalMachine.DeleteSubKey(path, false);
        }
    }

    static void CleanupLegacy()
    {
        foreach (string id in new[] { Old, Name })
        {
            string dir = Path.Combine(ProgramFiles, id);
            if (!Directory.Exists(dir) || string.Equals(Application.StartupPath, dir, StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                string legacyExe = Path.Combine(dir, id + ".exe");
                // Сохраняем резервные копии обновлятора вместе с программой.
                foreach (string file in Directory.GetFiles(dir, id + ".exe.v*.bak"))
                {
                    string name = Path.GetFileName(file);
                    if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^[A-Za-z0-9-]+\.exe\.v[0-9]+\.[0-9]+\.[0-9]+\.[a-f0-9]{8}\.bak$")) continue;
                    File.Move(file, Path.Combine(Dir, name));
                }
                if (!File.Exists(legacyExe)) continue;
                File.Delete(legacyExe);
                File.Delete(Path.Combine(dir, "options.ini"));
                if (Directory.GetFileSystemEntries(dir).Length == 0) Directory.Delete(dir);
            }
            catch (IOException) { } // Повторим при следующем запуске.
            catch (UnauthorizedAccessException) { }
        }
    }

    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int access, bool inherit, int pid);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageNameW(IntPtr p, int flags, StringBuilder path, ref int size);

    // Процессы из ответа nvidia-smi: номер и имя
    public static Dictionary<int, string> ParsePrograms(string report)
    {
        var r = new Dictionary<int, string>();
        int pid = 0;
        foreach (string l in report.Split('\n'))
        {
            int i = l.IndexOf(':'); if (i < 0) continue;
            string k = l.Substring(0, i).Trim(), v = l.Substring(i + 1).Trim();
            if (k == "Process ID") int.TryParse(v, out pid);
            if (k != "Name" || pid == 0) continue;
            if (!r.ContainsKey(pid)) r.Add(pid, v);
            pid = 0;
        }
        return r;
    }

    public static List<Proc> Programs(Dictionary<int, string> found, Dictionary<int, Usage.Load> loads)
    {
        var r = new List<Proc>();
        foreach (var item in found)
        {
            int pid = item.Key;
            string v = item.Value;
            StringBuilder b = new StringBuilder(1024); int size = b.Capacity;
            // Путь от Windows: nvidia-smi искажает кириллицу
            IntPtr h = OpenProcess(0x1000, false, pid);
            if (h != IntPtr.Zero) { if (QueryFullProcessImageNameW(h, 0, b, ref size)) v = b.ToString(); CloseHandle(h); }
            int slash = v.LastIndexOf('\\');
            string name = v.Substring(slash + 1), dir = slash < 0 ? null : v.Substring(0, slash);
            if (slash < 0)
            {
                try { using (Process p = Process.GetProcessById(pid)) name = p.ProcessName; } catch (Exception) { continue; }
                v = dir = L.T("Path not available");
            }
            Usage.Load load;
            if (!loads.TryGetValue(pid, out load)) load = new Usage.Load();
            var row = new Proc { Name = name, Path = v, Dir = dir.EndsWith(":") ? dir + "\\" : dir, Id = pid };
            row.Set(load.Gpu, load.Vram);
            r.Add(row);
        }
        return r;
    }

    public static int Exec(string file, string args, out string output)
    {
        output = "";
        try
        {
            ProcessStartInfo si = new ProcessStartInfo(file == "nvidia-smi.exe" ? SmiPath() : Path.Combine(Environment.SystemDirectory, file), args)
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true };
            using (Process p = Process.Start(si))
            {
                output = p.StandardOutput.ReadToEnd().Trim();
                p.WaitForExit();
                return p.ExitCode;
            }
        }
        catch (Exception e) { output = e.Message; return -1; }
    }

    public static string Smi(string args)
    {
        string o;
        int c = Exec("nvidia-smi.exe", "-i 0 " + args, out o);
        return o.Length > 0 ? o : L.T("code ") + c;
    }

    const string ClockQuery = "--query-supported-clocks=mem,gr --format=csv,noheader,nounits";

    static string SupportedClocks() { return Nvml.SupportedClocks() ?? Smi(ClockQuery); }

    // Доступные частоты памяти, 0 = авто
    public static int[] MemorySteps()
    {
        string info;
        // В NVML такого запроса нет
        if (Exec("nvidia-smi.exe", "-i 0 -lmci", out info) != 0 ||
            info.IndexOf(": Runtime", StringComparison.OrdinalIgnoreCase) < 0) return new int[] { 0 };
        string rows = SupportedClocks();
        var values = new SortedSet<int> { 0 };
        foreach (string row in rows.Split('\n'))
        {
            string[] pair = row.Split(',');
            int mem, gr;
            if (pair.Length == 2 && int.TryParse(pair[0], out mem) && mem > 0 &&
                int.TryParse(pair[1], out gr) && gr > 0) values.Add(mem);
        }
        if (values.Count < 3) return new int[] { 0 };
        int[] steps = new int[values.Count];
        values.CopyTo(steps);
        return steps;
    }

    // Ступень около 90 % максимума, иначе авто
    public static int PresetMemory(int[] steps)
    {
        int max = steps[steps.Length - 1], best = 0;
        for (int i = 1; i < steps.Length - 1; i++)
        {
            int value = steps[i];
            if (value >= max * 0.8 && Math.Abs(value - max * 0.9) < Math.Abs(best - max * 0.9))
                best = value;
        }
        return best;
    }

    public static bool SetMemory(int min, int max, out string response)
    {
        response = "";
        int direct = Nvml.LockMemory(min, max);
        if (direct == Nvml.Ok) return true;
        if (direct == Nvml.NotSupported) { response = "Not supported"; return false; }
        string args = max == 0 ? "-rmc" : "-lmc " + min + "," + max;
        int code = Exec("nvidia-smi.exe", "-i 0 " + args, out response);
        if (code != 0 && response.Length == 0) response = L.T("code ") + code;
        return code == 0 && response.IndexOf("not supported", StringComparison.OrdinalIgnoreCase) < 0;
    }

    // Ближайшая частота не выше предела
    internal static int SelectClock(string rows, int ceiling, out int mem)
    {
        mem = 0;
        int clock = 0;
        foreach (string l in rows.Split('\n'))
        {
            string[] f = l.Split(',');
            int m, g;
            if (f.Length != 2 || !int.TryParse(f[0], out m) || !int.TryParse(f[1], out g) || m <= 0 || g <= 0 || g > ceiling) continue;
            if (g > clock || g == clock && m > mem) { mem = m; clock = g; }
        }
        return clock;
    }

    // Сначала NVML, при сбое та же команда через nvidia-smi
    public static string SetClock(int mhz, out int applied, out bool success)
    {
        applied = mhz;
        string r = "";
        int code = Nvml.LockCore(210, mhz);
        if (code != Nvml.Ok && code != Nvml.NotSupported) code = Exec("nvidia-smi.exe", "-i 0 " + (mhz > 0 ? "-lgc 210," + mhz : "-rgc"), out r);
        // Maxwell и Pascal: частоты приложений
        if (code == 3 || r.IndexOf("not supported", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            int mem = 0;
            if (mhz > 0) applied = SelectClock(SupportedClocks(), mhz, out mem);
            if (mhz == 0 || applied > 0)
            {
                r = "";
                code = Nvml.SetApplications(mem, applied);
                if (code != Nvml.Ok && code != Nvml.NotSupported) code = Exec("nvidia-smi.exe", "-i 0 " + (mhz == 0 ? "-rac" : "-ac " + mem + "," + applied), out r);
            }
        }
        success = code == 0 && (mhz == 0 || applied > 0);
        if (code == 3) return "not supported";
        return r.Length > 0 ? r : L.T("code ") + code;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetPrivateProfileStringW")]
    static extern int Get(string section, string name, string missing, StringBuilder value, int size, string file);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "WritePrivateProfileStringW", SetLastError = true)]
    static extern bool Put(string section, string name, string value, string file);

    static bool TryRead(string path, string name, out int value)
    {
        var text = new StringBuilder(32);
        Get("Settings", name, "", text, text.Capacity, path);
        return int.TryParse(text.ToString(), out value);
    }

    public static int Read(string name, int def)
    {
        int value;
        return TryRead(Options, name, out value) ? value : def;
    }

    static void Save(string path, string name, int value)
    {
        if (!Put("Settings", name, value.ToString(CultureInfo.InvariantCulture), path))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
    }

    public static void Write(string name, int v)
    {
        lock (SettingsLock)
        {
            Save(Options, name, v);
            if (Mirror) File.Copy(Options, StartupOptions, true);
        }
    }

    static void RemoveTask(string id)
    {
        string task = Path.Combine(Environment.SystemDirectory, "Tasks", id);
        if (!File.Exists(task)) return;
        string output;
        int code = Exec("schtasks.exe", "/delete /f /tn " + id, out output);
        if (code != 0 || File.Exists(task)) throw new IOException(L.T("code ") + code + " " + output);
    }

    // Автозапуск ведёт на копию в Program Files
    public static string SetAutostart(bool on)
    {
        string o;
        try
        {
            if (!on)
            {
                RemoveTask(Old);
                RemoveTask(Name);
                lock (SettingsLock)
                {
                    Write("Autostart", 0);
                    Mirror = false;
                }
                return null;
            }
            string self = Application.ExecutablePath;
            if (!string.Equals(self, Exe, StringComparison.OrdinalIgnoreCase))
            {
                Directory.CreateDirectory(Dir);
                File.Copy(self, Exe, true);
                // До замены задачи убедимся, что копия получит настройки.
                lock (SettingsLock)
                {
                    if (Separate && File.Exists(Options)) File.Copy(Options, StartupOptions, true);
                }
            }
            string xml = TaskXml(WindowsIdentity.GetCurrent().Name);
            string tmp = Path.Combine(Dir, "task.xml");
            File.WriteAllText(tmp, xml, Encoding.Unicode);
            int c;
            try { c = Exec("schtasks.exe", "/create /f /tn " + Name + " /xml \"" + tmp + "\"", out o); }
            finally { File.Delete(tmp); }
            if (c != 0) return L.T("code ") + c + " " + o;
            lock (SettingsLock)
            {
                Mirror = Separate;
                Write("Autostart", 1);
            }
            RemoveTask(Old);
            CleanupLegacy();
            return null;
        }
        catch (System.ComponentModel.Win32Exception e) { return L.T("Failed to save the setting: ") + e.Message; }
        catch (Exception e) { return e.Message; }
    }

    public static string TaskXml(string user)
    {
        user = SecurityElement.Escape(user);
        return "<?xml version=\"1.0\" encoding=\"UTF-16\"?><Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">" +
            "<Triggers><LogonTrigger><Enabled>true</Enabled><UserId>" + user + "</UserId><Delay>PT5S</Delay></LogonTrigger></Triggers>" +
            "<Principals><Principal id=\"A\"><UserId>" + user + "</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>" +
            "<Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>5</Priority></Settings>" +
            "<Actions Context=\"A\"><Exec><Command>" + SecurityElement.Escape(Exe) + "</Command><Arguments>--tray</Arguments></Exec></Actions></Task>";
    }
}
