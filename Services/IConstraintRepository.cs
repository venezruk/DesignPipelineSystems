using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IConstraintRepository
{
    IReadOnlyList<TechConstraint> GetAll();
    void Add(TechConstraint item);
    void Update(TechConstraint item);
    void Delete(int id);
}

public sealed class FakeConstraintRepository : IConstraintRepository
{
    private readonly List<TechConstraint> _items = new()
    {
        new TechConstraint { Id = 1, Name = "Макс. энергопотребление", MinValue = 0, MaxValue = 100, Unit = "кВт" }
    };
    public IReadOnlyList<TechConstraint> GetAll() => _items;
    public void Add(TechConstraint item) { item.Id = _items.Count + 1; _items.Add(item); }
    public void Update(TechConstraint item) { var i = _items.FindIndex(x => x.Id == item.Id); if (i >= 0) _items[i] = item; }
    public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
}