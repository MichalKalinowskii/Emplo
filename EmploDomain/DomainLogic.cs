using EmploDomain.Interfaces;

namespace EmploDomain
{
    public class DomainLogic
    {
        private readonly IStructure structure;

        public DomainLogic(IStructure structure)
        {
            this.structure = structure;
        }

        public void HandleEmployeeLogic()
        {
            var employees = new List<Emplo_Task_1.Models.Employee>
            {
                new Emplo_Task_1.Models.Employee { Id = 1, Name = "Root Man"},
                new Emplo_Task_1.Models.Employee { Id = 2, Name = "Jane Smith", SuperiorId = 1 },
                new Emplo_Task_1.Models.Employee { Id = 3, Name = "Alice Johnson", SuperiorId = 2 },
                new Emplo_Task_1.Models.Employee { Id = 4, Name = "John Doe", SuperiorId = 1 },
            };

            var employeeStructure = structure.FillEmployeeStructure(employees);

            var row = employeeStructure.GetSupieriorRowOfEmployee(3, 1);
        } 
    }
}
