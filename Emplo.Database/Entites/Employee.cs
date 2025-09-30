using System.ComponentModel.DataAnnotations.Schema;

namespace Emplo_Task_Database.Entites
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TeamId { get; set; }

        [ForeignKey("TeamId")]
        public virtual Team Team { get; set; }

        public int VacationPackageId { get; set; }
        [ForeignKey("VacationPackageId")]
        public virtual VacationPackage VacationPackage { get; set; }

        public virtual ICollection<Vacation> Vacations { get; set; }
    }
}
