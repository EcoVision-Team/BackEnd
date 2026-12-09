using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoVision.DAL.Context;

public class EcoVisionDbContext : DbContext
{
    public EcoVisionDbContext(DbContextOptions<EcoVisionDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<StudentRefreshToken> StudentRefreshTokens => Set<StudentRefreshToken>();
    public DbSet<AdminRefreshToken> AdminRefreshTokens => Set<AdminRefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration in this assembly automatically
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EcoVisionDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
