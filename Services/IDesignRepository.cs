using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IDesignRepository
{
    IReadOnlyList<DesignResult> GetAll();
    void Add(DesignResult item);
    void Update(DesignResult item);
    void Delete(int id);
}

public sealed class FakeDesignRepository : IDesignRepository
{
    private readonly List<DesignResult> _items = new()
    {
        new DesignResult { Id = 1, Name = "Проект 1", EF = 120, ES = 45, IsValid = true, Specification = "Спецификация 1" }
    };
    public IReadOnlyList<DesignResult> GetAll() => _items;
    public void Add(DesignResult item) { item.Id = _items.Count + 1; _items.Add(item); }
    public void Update(DesignResult item) { var i = _items.FindIndex(x => x.Id == item.Id); if (i >= 0) _items[i] = item; }
    public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
}