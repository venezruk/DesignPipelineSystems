using DesignPipelineSystems.Data;
using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Services;

public sealed class EfUserRepository : IUserRepository
{
    public IReadOnlyList<User> GetAll()
    {
        using var db = new AppDbContext();
        return db.Users.AsNoTracking().ToList();
    }

    public User? FindByLogin(string login)
    {
        using var db = new AppDbContext();
        return db.Users.AsNoTracking()
            .FirstOrDefault(u => u.Login.ToLower() == login.ToLower());
    }

    public void Add(User user)
    {
        using var db = new AppDbContext();
        db.Users.Add(user);
        db.SaveChanges();
    }

    public void Update(User user)
    {
        using var db = new AppDbContext();
        db.Users.Update(user);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new AppDbContext();
        var user = db.Users.Find(id);
        if (user is null) return;

        var results = db.DesignResults.Where(d => d.UserId == id).ToList();
        foreach (var r in results)
            r.UserId = null;

        db.Users.Remove(user);
        db.SaveChanges();
    }
}