using DesignPipelineSystems.Data;
using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Services;

public sealed class EfRuleRepository : IRuleRepository
{
    public IReadOnlyList<DesignRule> GetAll()
    {
        using var db = new AppDbContext();
        return db.DesignRules.AsNoTracking().ToList();
    }

    public void Add(DesignRule item)
    {
        using var db = new AppDbContext();
        db.DesignRules.Add(item);
        db.SaveChanges();
    }

    public void Update(DesignRule item)
    {
        using var db = new AppDbContext();
        db.DesignRules.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new AppDbContext();
        var item = db.DesignRules.Find(id);
        if (item is null) return;

        var links = db.DesignResultRules.Where(x => x.DesignRuleId == id).ToList();
        if (links.Count > 0)
            db.DesignResultRules.RemoveRange(links);

        db.DesignRules.Remove(item);
        db.SaveChanges();
    }
}