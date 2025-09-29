using Emplo_Task_1.Models;
using EmploDomain.Abstractions;
using EmploDomain.Interfaces;

namespace Emplo_Task_1
{
    public class EmployeesStructure : IStructure, IStructureOperations
    {
        private Employee EmployeeInfo;
        private int Row = default;
        private List<EmployeesStructure> Subordinates;
        private List<EmployeesStructure> Superioros;

        public int? GetSupieriorRowOfEmployee(int employeeId, int superiorId)
        {
            var employeeStructure = GetEmployeeById(employeeId);
            if (employeeStructure is null)
            {
                return null;
            }

            var superiorStructure = employeeStructure.Superioros?.FirstOrDefault(x => x.EmployeeInfo.Id == superiorId);

            if (superiorStructure is null)
            {
                return null;
            }

            return employeeStructure.Row - superiorStructure.Row;
        }

        public Result<IStructureOperations> FillEmployeeStructure(List<Employee> employees)
        {
            Employee ceo;

            try
            {
                ceo = employees.Single(x => !x.SuperiorId.HasValue);
                EmployeeInfo = ceo;
            }
            catch (Exception ex)
            {
                return Result<IStructureOperations>.Failure(new Error("EmployeesStructure.ToMuchCEOs", "There should be exactly one employee without a SuperiorId."));
            }

            var copyEmployees = employees.Where(x => x.SuperiorId.HasValue).ToList();

            var anyEmployeeOutOfStructure = copyEmployees.Any(x => !employees.Select(y => y.Id).Contains(x.SuperiorId!.Value));

            if (anyEmployeeOutOfStructure)
            {
                return Result<IStructureOperations>.Failure(new Error("EmployeesStructure.EmployeeOutOfStructure", "There are employees with SuperiorId that does not exist in the employees list."));
            }

            var anyEmployeeIsSuperiorForHimself = copyEmployees.Any(x => x.Id == x.SuperiorId);

            if (anyEmployeeIsSuperiorForHimself)
            {
                return Result<IStructureOperations>.Failure(new Error("EmployeesStructure.EmployeeIsSuperiorForHimSelf", "There are employees with SuperiorId assigned to itself"));
            }

            while (copyEmployees.Count > 0)
            {
                foreach (var employee in copyEmployees.ToList())
                {
                    var superiorStructure = GetEmployeeById(employee.SuperiorId!.Value);

                    if (superiorStructure is null)
                    {
                        continue;
                    }

                    AddEmployeeAndDefineHisSuperior(employee, superiorStructure);
                    copyEmployees.Remove(employee);
                }
            }

            return Result<IStructureOperations>.Success(this);
        }

        private void AddEmployeeAndDefineHisSuperior(Employee employee, EmployeesStructure superiorStructure)
        {
            if (superiorStructure.Subordinates == null)
            {
                superiorStructure.Subordinates = new List<EmployeesStructure>();
            }

            superiorStructure.Subordinates.Add(new EmployeesStructure()
            {
                EmployeeInfo = employee,
                Row = superiorStructure.Row + 1,
                Superioros = superiorStructure.Superioros is null
                    ? new List<EmployeesStructure>() { superiorStructure! }
                    : new List<EmployeesStructure>(superiorStructure!.Superioros) { superiorStructure }
            });
        }

        private EmployeesStructure? GetEmployeeById(int employeeId)
        {
            if (EmployeeInfo?.Id == employeeId)
            {
                return this;
            }

            return SeekEmployeesStructureInSubordinates(employeeId);
        }

        private EmployeesStructure? SeekEmployeesStructureInSubordinates(int employeeId)
        {
            if (Subordinates is not null)
            {
                foreach (var subordinate in Subordinates)
                {
                    if (subordinate.EmployeeInfo.Id == employeeId)
                    {
                        return subordinate;
                    }

                    var nextSubordinate = subordinate.SeekEmployeesStructureInSubordinates(employeeId);
                    if (nextSubordinate != null && nextSubordinate.EmployeeInfo.Id == employeeId)
                    {
                        return nextSubordinate;
                    }
                }
            }

            return null;
        }
    }
}
