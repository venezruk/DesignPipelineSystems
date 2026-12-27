using System.Globalization;

namespace DesignPipelineSystems.Services;

public sealed class DatFileParser
{
    public sealed class ParsedDat
    {
        public int ApparatusCount { get; set; }
        public int BaseCount { get; set; }
        public int FormCount { get; set; }
        public List<string> Elements { get; set; } = new();
        public List<string> FormNames { get; set; } = new();
        public Dictionary<string, double> InputConcentrations { get; set; } = new();
    }

    public ParsedDat Parse(string path)
    {
        var lines = File.ReadAllLines(path);
        var result = new ParsedDat();
        if (lines.Length < 2) return result;

        var header = lines[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (header.Length >= 3)
        {
            int.TryParse(header[0], out var n);
            int.TryParse(header[1], out var b);
            int.TryParse(header[2], out var f);
            result.ApparatusCount = n;
            result.BaseCount = b;
            result.FormCount = f;
        }

        for (int i = 2; i < Math.Min(lines.Length, 5); i++)
        {
            var line = lines[i].Trim();
            if (line.StartsWith("'"))
            {
                var parts = line.Split('\'');
                foreach (var p in parts)
                {
                    var t = p.Trim();
                    if (!string.IsNullOrEmpty(t) && !t.Contains("EQUILIBRIUM"))
                        result.Elements.Add(t);
                }
            }
        }

        var initWaterIndex = Array.FindIndex(lines, l => l.Contains("INITIAL BASE CONCENTRATIONS OF WATER PHASE"));
        if (initWaterIndex >= 0)
        {
            for (int i = initWaterIndex + 1; i < lines.Length && i < initWaterIndex + 32; i++)
            {
                var parts = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 5 && double.TryParse(parts[0], NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
                {
                    var key = $"Water_{i - initWaterIndex}";
                    result.InputConcentrations[key] = val;
                }
            }
        }

        return result;
    }
}