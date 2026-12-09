using Microsoft.EntityFrameworkCore;
using Cyberwise.Models;

namespace Cyberwise.Data;

public class CyberwiseDbContext : DbContext
{
    public CyberwiseDbContext(DbContextOptions<CyberwiseDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<ModuleProgress> ModuleProgress => Set<ModuleProgress>();
    public DbSet<AssessmentResult> AssessmentResults => Set<AssessmentResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<ModuleProgress>().HasIndex(x => new { x.UserId, x.ModuleId }).IsUnique();
    }
}
