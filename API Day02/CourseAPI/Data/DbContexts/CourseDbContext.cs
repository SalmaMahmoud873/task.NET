using CourseAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseAPI.Data.DbContexts
{
    public class CourseDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public CourseDbContext(DbContextOptions<CourseDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().Property(c => c.Crs_name)
                .HasMaxLength(50);

            modelBuilder.Entity<Course>().Property(c => c.Crs_desc)
                .HasMaxLength(150);
        }
    }
}