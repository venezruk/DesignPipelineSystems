using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface ICimRepository
{
    IReadOnlyList<CimModel> GetAll();
    void Add(CimModel item);
    void Update(CimModel item);
    void Delete(int id);
}

public sealed class FakeCimRepository : ICimRepository
{
    private readonly List<CimModel> _items = new()
    {
        new CimModel { Id = 1, Name = "ЦИМ-1: Базовый каскад", Description = "Заглушка" },
        new CimModel { Id = 2, Name = "ЦИМ-2: Экстракционный каскад", Description = "Заглушка" }
    };
    public IReadOnlyList<CimModel> GetAll() => _items;
    public void Add(CimModel item) { item.Id = _items.Count + 1; _items.Add(item); }
    public void Update(CimModel item) { var i = _items.FindIndex(x => x.Id == item.Id); if (i >= 0) _items[i] = item; }
    public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
}