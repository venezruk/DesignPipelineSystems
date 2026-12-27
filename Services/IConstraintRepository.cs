using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IConstraintRepository
{
    IReadOnlyList<TechConstraint> GetAll();
    void Add(TechConstraint item);
    void Update(TechConstraint item);
    void Delete(int id);
}