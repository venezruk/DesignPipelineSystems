using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface ISystemRepository
{
    IReadOnlyList<PipelineSystem> GetAll();
    void Add(PipelineSystem item);
    void Update(PipelineSystem item);
    void Delete(int id);
}

public sealed class FakeSystemRepository : ISystemRepository
{
    private readonly List<PipelineSystem> _items = new()
    {
        new PipelineSystem { Id = 1, Name = "Трубопроводная система 1", ComponentCount = 5, Diameter = 50, Length = 12.5 }
    };
    public IReadOnlyList<PipelineSystem> GetAll() => _items;
    public void Add(PipelineSystem item) { item.Id = _items.Count + 1; _items.Add(item); }
    public void Update(PipelineSystem item) { var i = _items.FindIndex(x => x.Id == item.Id); if (i >= 0) _items[i] = item; }
    public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
}