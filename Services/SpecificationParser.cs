using System.Globalization;
using System.Text.RegularExpressions;
using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public sealed class SpecificationParser
{
    public sealed class ParsedSpecItem
    {
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
        public string Type { get; set; } = "";
        public double DiameterMm { get; set; }
        public string Material { get; set; } = "";
        public double Efficiency { get; set; } = 0.8;
        public double PowerW { get; set; } = 10;
        public double LocalResistance { get; set; } = 0.5;
    }

    public List<ParsedSpecItem> Parse(IEnumerable<SpecificationItem> items, IEnumerable<Component> components)
    {
        var compList = components.ToList();
        var result = new List<ParsedSpecItem>();

        foreach (var item in items)
        {
            var parsed = new ParsedSpecItem
            {
                Name = item.Name,
                Quantity = item.Quantity
            };

            var typeMatch = Regex.Match(item.Characteristics, @"Тип:\s*([^;]+)");
            if (typeMatch.Success) parsed.Type = typeMatch.Groups[1].Value.Trim();

            var diamMatch = Regex.Match(item.Characteristics, @"Диаметр:\s*([0-9.,]+)\s*мм");
            if (diamMatch.Success && double.TryParse(diamMatch.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
                parsed.DiameterMm = d;

            var matMatch = Regex.Match(item.Characteristics, @"Материал:\s*(.+)$");
            if (matMatch.Success) parsed.Material = matMatch.Groups[1].Value.Trim();

            var powerMatch = Regex.Match(item.Characteristics, @"Мощность:\s*([0-9.,]+)\s*Вт");
            if (powerMatch.Success && double.TryParse(powerMatch.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var pw))
                parsed.PowerW = pw;

            var etaMatch = Regex.Match(item.Characteristics, @"КПД:\s*([0-9.,]+)");
            if (etaMatch.Success && double.TryParse(etaMatch.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var eta))
                parsed.Efficiency = eta;

            var comp = compList.FirstOrDefault(c => c.Name == item.Name);
            if (comp is not null)
            {
                parsed.Efficiency = comp.Efficiency > 0 ? comp.Efficiency : parsed.Efficiency;
                parsed.PowerW = comp.PowerW > 0 ? comp.PowerW : parsed.PowerW;
                parsed.LocalResistance = comp.LocalResistance > 0 ? comp.LocalResistance : 0.5;
            }

            result.Add(parsed);
        }

        return result;
    }
}