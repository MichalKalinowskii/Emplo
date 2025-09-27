using System.Linq;
using System.Xml.Linq;

namespace Emplo_Task_1.Models
{
    public class EmployeesStructure
    {
        public readonly Employee EmployeeInfo;
        public readonly Employee Superior;
        private int Row = default;
        private List<EmployeesStructure> Subordinates { get; set; }
        private List<EmployeesStructure> Superioros { get; set; }

        public EmployeesStructure(Employee employee, Employee superior = default!)
        {
            if (employee is null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            EmployeeInfo = employee;
            Superior = superior;
        }

        public void AddSubordinate(Employee subordinate)
        {   
            if (Subordinates == null)
            {
                Subordinates = new List<EmployeesStructure>();
            }

            Subordinates.Add(new EmployeesStructure(subordinate, this.EmployeeInfo)
            {
                Row = this.Row + 1,
                Superioros = this.Superioros is null ? new List<EmployeesStructure>() { this } : new List<EmployeesStructure>(this.Superioros) { this }
            });
        }

        public EmployeesStructure GetEmployeeStructure(int employeeId)
        {
            if (EmployeeInfo.Id == employeeId)
            {
                return this;
            }

            var structure = SeekEmployeesStructureInSubordinates(employeeId);

            if (structure is null)
            {
                return this;
            }

            return structure;
        }

        private EmployeesStructure? SeekEmployeesStructureInSubordinates(int structureId)
        {
            if (Subordinates is not null)
            {
                foreach (var subordinate in Subordinates)
                {
                    if (subordinate.EmployeeInfo.Id == structureId)
                    {
                        return subordinate;
                    }

                    var nextSubordinate = subordinate.SeekEmployeesStructureInSubordinates(structureId);
                    if (nextSubordinate != null && nextSubordinate.EmployeeInfo.Id == structureId)
                    {
                        return nextSubordinate;
                    }
                }
            }

            return null;
        }
    }
}
