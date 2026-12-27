using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IRuleRepository
{
    IReadOnlyList<DesignRule> GetAll();
    void Add(DesignRule item);
    void Update(DesignRule item);
    void Delete(int id);
}