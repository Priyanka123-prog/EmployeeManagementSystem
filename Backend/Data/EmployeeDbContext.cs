using EmployeeApplication.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApplication.Data
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options):base(options) 
        {
            
        }
        public DbSet<EmpInfo> EmpInfos { get; set; }
        public DbSet<EmpPassportInfo> EmpPassportInfos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmpInfo>().ToTable("EMPINFO");

            modelBuilder.Entity<EmpPassportInfo>().ToTable("EMPPASSPORTINFO");

            base.OnModelCreating(modelBuilder);
        }

    }
}
