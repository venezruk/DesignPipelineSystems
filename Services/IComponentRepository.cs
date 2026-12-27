using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IComponentRepository
{
    IReadOnlyList<Component> GetAll();
    void Add(Component item);
    void Update(Component item);
    void Delete(int id);
}