using DesignPipelineSystems.Data;
using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Services;

public sealed class EfCimRepository : ICimRepository
{
    public IReadOnlyList<CimModel> GetAll()
    {
        using var db = new AppDbContext();
        return db.CimModels.AsNoTracking().ToList();
    }

    public void Add(CimModel item)
    {
        using var db = new AppDbContext();
        db.CimModels.Add(item);
        db.SaveChanges();
    }

    public void Update(CimModel item)
    {
        using var db = new AppDbContext();
        db.CimModels.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new AppDbContext();
        var item = db.CimModels.Find(id);
        if (item is null) return;

        var systems = db.PipelineSystems.Where(p => p.CimModelId == id).ToList();
        foreach (var s in systems)
            s.CimModelId = null;

        db.CimModels.Remove(item);
        db.SaveChanges();
    }
}