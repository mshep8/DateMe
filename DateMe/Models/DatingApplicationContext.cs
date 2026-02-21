using Microsoft.EntityFrameworkCore;

namespace DateMe.Models
{
    public class DatingApplicationContext : DbContext
    {
        public DatingApplicationContext(
            DbContextOptions<DatingApplicationContext> options
        ) : base(options)
        {
        }

        public DbSet<Application> Applications { get; set; } = null!;
        public DbSet<Major> Majors { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Major>().HasData(
                new Major { MajorID = 1, MajorName = "Information Systems" },
                new Major { MajorID = 2, MajorName = "Computer Science" },
                new Major { MajorID = 3, MajorName = "Magic" },
                new Major { MajorID = 4, MajorName = "Accounting" }
            );
        }
    }
}