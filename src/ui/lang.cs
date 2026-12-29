using System.Collections.Generic;
using System.IO;

// Ключ: английский текст, значения: русский и украинский
static class L
{
    public static int Cur = 2; // 0 ru, 1 uk, 2 en
    public static readonly List<string> Missing = new List<string>();

    public static bool Has(string s) { return s != null && D.ContainsKey(s); }
    public static string T(string s)
    {
        string[] v;
        if (!D.TryGetValue(s, out v)) { if (!Missing.Contains(s)) Missing.Add(s); return s; }
        return Cur == 2 ? s : v[Cur];
    }

    static readonly Dictionary<string, string[]> D = Load();

    // Таблица собрана в build.ps1 из src/lang/*.json
    static Dictionary<string, string[]> Load()
    {
        var all = new Dictionary<string, string[]>();
        using (var reader = new StreamReader(typeof(L).Assembly.GetManifestResourceStream("lang.tsv")))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] f = line.Split('\t');
                all.Add(f[0], new[] { f[1], f[2] });
            }
        }
        return all;
    }
}
