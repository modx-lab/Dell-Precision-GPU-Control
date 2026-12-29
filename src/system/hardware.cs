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

static class Machine
{
    [DllImport("kernel32.dll")] static extern bool GetPhysicallyInstalledSystemMemory(out long kb);
    const string Board = @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\", Setup = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion";
    public static readonly string Cpu = Clean(Regex.Replace(Value(Board + @"CentralProcessor\0","ProcessorNameString"),@"\((R|TM)\)|^\d+th Gen | CPU\b| @.*$",""));
    public static readonly string Bios = Clean(Value(Board + "BIOS","BIOSVersion")), Windows = Edition(), Build = Release();
    public static readonly double Ram = Installed();

    static string Value(string key, string name) { return Convert.ToString(Microsoft.Win32.Registry.GetValue(key,name,"")); }
    static string Clean(string s) { s = Regex.Replace(s,@"\s+"," ").Trim(); return s.Length == 0 ? "—" : s; }
    static double Installed() { long kb; return GetPhysicallyInstalledSystemMemory(out kb) ? kb / 1048576.0 : double.NaN; }
    // В реестре Windows 11 тоже названа Windows 10
    static string Edition()
    {
        int build; string name = Value(Setup,"ProductName").Replace("Windows ","");
        if (int.TryParse(Value(Setup,"CurrentBuild"),out build) && build >= 22000 && name.StartsWith("10 ")) name = "11 " + name.Substring(3);
        return Clean(name);
    }
    static string Release()
    {
        string version = Value(Setup,"DisplayVersion"), build = Value(Setup,"CurrentBuild"), patch = Value(Setup,"UBR");
        return Clean((version.Length > 0 ? version + ", " : "") + build + (patch.Length > 0 ? "." + patch : ""));
    }
    public static string Supply()
    {
        var s = WF.SystemInformation.PowerStatus;
        if (s.PowerLineStatus == WF.PowerLineStatus.Online) return L.T("AC power");
        if (s.PowerLineStatus != WF.PowerLineStatus.Offline) return "—";
        return L.T("Battery") + (s.BatteryLifePercent <= 1 ? " " + Math.Round(s.BatteryLifePercent * 100) + " %" : "");
    }
}
