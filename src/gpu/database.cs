using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Collections.Generic;

sealed class HardwareModel
{
    public string Model, Gpu, Architecture, Memory;
    public int GB, Tgp, Base, Boost;

    static readonly List<HardwareModel> models = Load();
    static List<HardwareModel> Load()
    {
        var all = new List<HardwareModel>();
        var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("models.tsv");
        if (stream == null) return all;
        using (var reader = new StreamReader(stream))
        {
            string row;
            while ((row = reader.ReadLine()) != null)
            {
                string[] f = row.Split('\t');
                if (f.Length != 8) continue;
                var m = new HardwareModel { Model = f[0], Gpu = f[1], Architecture = f[2], Memory = f[3] };
                if (!int.TryParse(f[4], out m.GB)) continue;
                int.TryParse(f[5], out m.Tgp);
                int.TryParse(f[6], out m.Base);
                int.TryParse(f[7], out m.Boost);
                if (m.Base > 0 && m.Boost > 0 && m.Base > m.Boost) m.Base = m.Boost = 0;
                all.Add(m);
            }
        }
        return all;
    }

    static string Key(string name)
    {
        return Regex.Replace((name ?? "").ToUpperInvariant(),
            @"\b(DELL|NVIDIA|LAPTOP|GPU|GENERATION|WITH MAX-Q DESIGN|MAX-Q)\b|\s+", "");
    }

    public static HardwareModel Find(string laptop, string gpu, double mib)
    {
        string model = Key(laptop);
        var size = Regex.Match(gpu ?? "", @"\b(\d{1,3})\s*GB\b", RegexOptions.IgnoreCase);
        string card = Key(size.Success ? gpu.Remove(size.Index, size.Length) : gpu);
        HardwareModel match = null;
        foreach (var m in models)
        {
            if (Key(m.Model) != model || Key(m.Gpu) != card) continue;
            if (size.Success && int.Parse(size.Groups[1].Value) != m.GB) continue;
            if (mib > 0 && Math.Abs(m.GB * 1024 - mib) > 512) continue;
            if (match != null) return null;
            match = m;
        }
        return match;
    }
}
