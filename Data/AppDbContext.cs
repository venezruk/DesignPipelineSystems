using DesignPipelineSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace DesignPipelineSystems.Data;

public sealed class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<CimModel> CimModels => Set<CimModel>();
    public DbSet<MaterialFlow> MaterialFlows => Set<MaterialFlow>();
    public DbSet<PipelineSystem> PipelineSystems => Set<PipelineSystem>();
    public DbSet<Component> Components => Set<Component>();
    public DbSet<DesignRule> DesignRules => Set<DesignRule>();
    public DbSet<TechConstraint> TechConstraints => Set<TechConstraint>();
    public DbSet<DesignResult> DesignResults => Set<DesignResult>();
    public DbSet<DesignResultComponent> DesignResultComponents => Set<DesignResultComponent>();
    public DbSet<DesignResultRule> DesignResultRules => Set<DesignResultRule>();
    public DbSet<DesignResultConstraint> DesignResultConstraints => Set<DesignResultConstraint>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        string dbPath = Path.Combine(AppContext.BaseDirectory, "Data", "design_pipeline.db");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        options.UseSqlite($"Data Source={dbPath};Foreign Keys=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<CimModel>().ToTable("CimModels");
        modelBuilder.Entity<MaterialFlow>().ToTable("MaterialFlows");
        modelBuilder.Entity<PipelineSystem>().ToTable("PipelineSystems");
        modelBuilder.Entity<Component>().ToTable("Components");
        modelBuilder.Entity<DesignRule>().ToTable("DesignRules");
        modelBuilder.Entity<TechConstraint>().ToTable("TechConstraints");
        modelBuilder.Entity<DesignResult>().ToTable("DesignResults");

        modelBuilder.Entity<DesignResultComponent>()
            .ToTable("DesignResultComponents")
            .HasKey(x => new { x.DesignResultId, x.ComponentId });

        modelBuilder.Entity<DesignResultComponent>()
            .HasOne(x => x.DesignResult)
            .WithMany(r => r.Components)
            .HasForeignKey(x => x.DesignResultId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DesignResultComponent>()
            .HasOne(x => x.Component)
            .WithMany()
            .HasForeignKey(x => x.ComponentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DesignResultRule>()
            .ToTable("DesignResultRules")
            .HasKey(x => new { x.DesignResultId, x.DesignRuleId });

        modelBuilder.Entity<DesignResultRule>()
            .HasOne(x => x.DesignResult)
            .WithMany(r => r.Rules)
            .HasForeignKey(x => x.DesignResultId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DesignResultRule>()
            .HasOne(x => x.DesignRule)
            .WithMany()
            .HasForeignKey(x => x.DesignRuleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DesignResultConstraint>()
            .ToTable("DesignResultConstraints")
            .HasKey(x => new { x.DesignResultId, x.TechConstraintId });

        modelBuilder.Entity<DesignResultConstraint>()
            .HasOne(x => x.DesignResult)
            .WithMany(r => r.Constraints)
            .HasForeignKey(x => x.DesignResultId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DesignResultConstraint>()
            .HasOne(x => x.TechConstraint)
            .WithMany()
            .HasForeignKey(x => x.TechConstraintId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PipelineSystem>()
            .HasOne(p => p.CimModel)
            .WithMany()
            .HasForeignKey(p => p.CimModelId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DesignResult>()
            .HasOne(d => d.User)
            .WithMany()
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DesignResult>()
            .HasOne(d => d.PipelineSystem)
            .WithMany()
            .HasForeignKey(d => d.PipelineSystemId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}