using Microsoft.EntityFrameworkCore;
using StudySystem.Entity;
namespace StudySystem.data

{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }

        public DbSet<Course> Courses { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
           .HasMany(s => s.Courses)
           .WithMany(c => c.Students);

        }

    }
}
