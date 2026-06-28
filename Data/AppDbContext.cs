using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.City).HasMaxLength(50).IsRequired();
            entity.Property(e => e.State).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(50).IsRequired();
            entity.Property(e => e.EmailId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PhoneNo).HasMaxLength(15).IsRequired();
            entity.HasIndex(e => e.City);
            entity.HasIndex(e => e.Country);
            entity.HasIndex(e => new { e.Country, e.State });
        });
    }
}
