using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public sealed class SpecificationBuilder
{
    public List<SpecificationItem> Build(DatFileParser.ParsedDat dat, IEnumerable<Component> components)
    {
        var items = new List<SpecificationItem>();
        var compList = components.ToList();

        foreach (var c in compList)
        {
            var qty = 1;
            if (c.Type == "Труба") qty = Math.Max(1, dat.ApparatusCount);
            else if (c.Type == "Насос") qty = Math.Max(1, dat.BaseCount);
            else if (c.Type == "Клапан") qty = Math.Max(1, dat.FormCount);

            items.Add(new SpecificationItem
            {
                Name = c.Name,
                Quantity = qty,
                Characteristics = $"Тип: {c.Type}; Диаметр: {c.Diameter} мм; Материал: {c.Material}"
            });
        }

        return items;
    }
}