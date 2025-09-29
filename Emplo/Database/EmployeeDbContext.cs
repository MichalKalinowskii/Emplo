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
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<Team> Team { get; set; }
        public virtual DbSet<VacationPackage> VacationPackage { get; set; }
        public virtual DbSet<Vacation> Vacation { get; set; }

        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
            
        }
    }
}
