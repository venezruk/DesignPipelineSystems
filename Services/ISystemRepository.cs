using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface ISystemRepository
{
    IReadOnlyList<PipelineSystem> GetAll();
    void Add(PipelineSystem item);
    void Update(PipelineSystem item);
    void Delete(int id);
}