using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IDesignRepository
{
    IReadOnlyList<DesignResult> GetAll();
    void Add(DesignResult item);
    void Update(DesignResult item);
    void Delete(int id);
}