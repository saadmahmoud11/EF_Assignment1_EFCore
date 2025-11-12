using EF_Assignment1_EFCore.Entities;
using Microsoft.EntityFrameworkCore;

namespace EF_Assignment1_EFCore.DbContexts;

public class UniversityDbContext : DbContext
{
    public UniversityDbContext() : base()
    {

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=DESKTOP-B0U6UIT\\SQLEXPRESS; Database=UniversityDb; Trusted_Connection=True; TrustServerCertificate=True");
    }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Course_Inst> Course_Insts { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Stud_Course> Stud_Courses { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Topic> Topics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course_Inst>().HasNoKey();
        modelBuilder.Entity<Stud_Course>().HasNoKey();
    }
}
