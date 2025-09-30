using Emplo_Task_Database.Entites;
using Microsoft.EntityFrameworkCore;


namespace Emplo_Task_Database.Database
{
    public class EmployeeDbContext : DbContext 
    {
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<Team> Team { get; set; }
        public virtual DbSet<VacationPackage> VacationPackage { get; set; }
        public virtual DbSet<Vacation> Vacation { get; set; }

        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
            
        }
    }
}
