using Emplo.Database.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emplo.Database
{
    internal class EmployeeDbContext : DbContext 
    {
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Team> Teams { get; set; }
        public virtual DbSet<VacationPackage> VacationPackages { get; set; }
        public virtual DbSet<Vacation> Vacations { get; set; }

        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
            
        }
    }
}
