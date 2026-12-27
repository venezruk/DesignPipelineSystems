using DesignPipelineSystems.Data;
using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Services;

public sealed class EfConstraintRepository : IConstraintRepository
{
    public IReadOnlyList<TechConstraint> GetAll()
    {
        using var db = new AppDbContext();
        return db.TechConstraints.AsNoTracking().ToList();
    }

    public void Add(TechConstraint item)
    {
        using var db = new AppDbContext();
        db.TechConstraints.Add(item);
        db.SaveChanges();
    }

    public void Update(TechConstraint item)
    {
        using var db = new AppDbContext();
        db.TechConstraints.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new AppDbContext();
        var item = db.TechConstraints.Find(id);
        if (item is null) return;

        var links = db.DesignResultConstraints.Where(x => x.TechConstraintId == id).ToList();
        if (links.Count > 0)
            db.DesignResultConstraints.RemoveRange(links);

        db.TechConstraints.Remove(item);
        db.SaveChanges();
    }
}