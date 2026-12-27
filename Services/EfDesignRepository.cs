using DesignPipelineSystems.Data;
using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Services;

public sealed class EfDesignRepository : IDesignRepository
{
    public IReadOnlyList<DesignResult> GetAll()
    {
        using var db = new AppDbContext();
        return db.DesignResults
            .Include(d => d.User)
            .Include(d => d.PipelineSystem)
            .Include(d => d.Components).ThenInclude(c => c.Component)
            .Include(d => d.Rules).ThenInclude(r => r.DesignRule)
            .Include(d => d.Constraints).ThenInclude(c => c.TechConstraint)
            .AsNoTracking()
            .ToList();
    }

    public void Add(DesignResult item)
    {
        using var db = new AppDbContext();
        db.DesignResults.Add(item);
        db.SaveChanges();
    }

    public void Update(DesignResult item)
    {
        using var db = new AppDbContext();
        db.DesignResults.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new AppDbContext();
        var item = db.DesignResults
            .Include(d => d.Components)
            .Include(d => d.Rules)
            .Include(d => d.Constraints)
            .FirstOrDefault(d => d.Id == id);

        if (item is null) return;

        db.DesignResultComponents.RemoveRange(item.Components);
        db.DesignResultRules.RemoveRange(item.Rules);
        db.DesignResultConstraints.RemoveRange(item.Constraints);
        db.DesignResults.Remove(item);
        db.SaveChanges();
    }
}