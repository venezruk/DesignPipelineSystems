using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IRuleRepository
{
    IReadOnlyList<DesignRule> GetAll();
    void Add(DesignRule item);
    void Update(DesignRule item);
    void Delete(int id);
}

public sealed class FakeRuleRepository : IRuleRepository
{
    private readonly List<DesignRule> _items = new()
    {
        new DesignRule { Id = 1, Name = "Минимальный диаметр", Expression = "D >= 25", Description = "Заглушка" }
    };
    public IReadOnlyList<DesignRule> GetAll() => _items;
    public void Add(DesignRule item) { item.Id = _items.Count + 1; _items.Add(item); }
    public void Update(DesignRule item) { var i = _items.FindIndex(x => x.Id == item.Id); if (i >= 0) _items[i] = item; }
    public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
}