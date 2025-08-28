using Microsoft.EntityFrameworkCore;
using Timesheet_Application_Backend.Models;

namespace Timesheet_Application_Backend.Data
{
   
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

            public DbSet<Employee> Employees => Set<Employee>();
            public DbSet<Timesheet> Timesheets => Set<Timesheet>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Employee>()
                    .HasIndex(e => e.Email)
                    .IsUnique();

                modelBuilder.Entity<Timesheet>()
                    .HasOne(t => t.Employee)
                    .WithMany(e => e.Timesheets)
                    .HasForeignKey(t => t.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
