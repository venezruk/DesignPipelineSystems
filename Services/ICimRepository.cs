using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface ICimRepository
{
    IReadOnlyList<CimModel> GetAll();
    void Add(CimModel item);
    void Update(CimModel item);
    void Delete(int id);
}