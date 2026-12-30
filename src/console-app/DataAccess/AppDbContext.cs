using console_app.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace console_app.DataAccess;

public class AppDbContext : DbContext
{

    public  virtual DbSet<Course> Courses { get; set; }
    public virtual DbSet<Grade> Grades { get; set; }
    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<StudyGroup> StudyGroups { get; set; }
    public virtual DbSet<Teacher> Teachers { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>()
            .HasData(SeedData.Courses);
        
        modelBuilder.Entity<Grade>()
            .HasData(SeedData.Grades);
        
        modelBuilder.Entity<Student>()
            .HasData(SeedData.Students);
        
        modelBuilder.Entity<StudyGroup>()
            .HasData(SeedData.Groups);
        
        modelBuilder.Entity<Teacher>()
            .HasData(SeedData.Teachers);
        
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

        // Раскомментируйте, чтобы видеть SQL, который генерирует EF Core
        // optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        optionsBuilder.UseNpgsql(@"Host=localhost; Port=5432;Username=postgres;Password=postgres;Database=lq_base");
    }
}