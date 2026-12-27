using DesignPipelineSystems.Data;
using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Services;

public sealed class EfComponentRepository : IComponentRepository
{
    public IReadOnlyList<Component> GetAll()
    {
        using var db = new AppDbContext();
        return db.Components.AsNoTracking().ToList();
    }

    public void Add(Component item)
    {
        using var db = new AppDbContext();
        db.Components.Add(item);
        db.SaveChanges();
    }

    public void Update(Component item)
    {
        using var db = new AppDbContext();
        db.Components.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new AppDbContext();
        var item = db.Components.Find(id);
        if (item is null) return;

        var links = db.DesignResultComponents.Where(x => x.ComponentId == id).ToList();
        if (links.Count > 0)
            db.DesignResultComponents.RemoveRange(links);

        db.Components.Remove(item);
        db.SaveChanges();
    }
}