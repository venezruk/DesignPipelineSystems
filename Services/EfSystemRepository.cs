using DesignPipelineSystems.Data;
using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Services;

public sealed class EfSystemRepository : ISystemRepository
{
    public IReadOnlyList<PipelineSystem> GetAll()
    {
        using var db = new AppDbContext();
        return db.PipelineSystems.AsNoTracking().ToList();
    }

    public void Add(PipelineSystem item)
    {
        using var db = new AppDbContext();
        db.PipelineSystems.Add(item);
        db.SaveChanges();
    }

    public void Update(PipelineSystem item)
    {
        using var db = new AppDbContext();
        db.PipelineSystems.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new AppDbContext();
        var item = db.PipelineSystems.Find(id);
        if (item is not null)
        {
            db.PipelineSystems.Remove(item);
            db.SaveChanges();
        }
    }
}