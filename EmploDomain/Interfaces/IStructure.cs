using Emplo_Task_1.Models;
using EmploDomain.Abstractions;

namespace EmploDomain.Interfaces
{
    public interface IStructure
    {
        Result<IStructureOperations> FillEmployeeStructure(List<Employee> employees);
    }
}
