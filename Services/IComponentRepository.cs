using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IComponentRepository
{
    IReadOnlyList<Component> GetAll();
    void Add(Component item);
    void Update(Component item);
    void Delete(int id);
}

public sealed class FakeComponentRepository : IComponentRepository
{
    private readonly List<Component> _items = new()
    {
        new Component { Id = 1, Name = "Труба DN50", Type = "Труба", Diameter = 50, Material = "Нерж. сталь" }
    };
    public IReadOnlyList<Component> GetAll() => _items;
    public void Add(Component item) { item.Id = _items.Count + 1; _items.Add(item); }
    public void Update(Component item) { var i = _items.FindIndex(x => x.Id == item.Id); if (i >= 0) _items[i] = item; }
    public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
}