using Emplo_Task_1.Models;

namespace EmploDomain.Interfaces
{
    public interface IStructure
    {
        IStructureOperations FillEmployeeStructure(List<Employee> employees);
    }
}
