using company.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace company.Infrastructure;

public class CompanyDbContext : DbContext
{
    public CompanyDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<OutboxMessage> OutboxMessages { get; set; }
    public DbSet<Skill> Skills { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OutboxMessage>(x =>
        {
            x.ToTable("outbox", "public").HasKey(c => c.Id);
            x.Property(e => e.Data)
            .HasColumnType("jsonb");
        }); 
        modelBuilder.Entity<Skill>(x =>
        {
            x.ToTable("skills", "public").HasKey(c => c.SkillId);
        });
    }
}
