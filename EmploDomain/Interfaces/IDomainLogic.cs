using EmploDomain.Abstractions;

namespace EmploDomain.Interfaces
{
    public interface IDomainLogic
    {
        Result<int?> HandleEmployeeStructureLogic();
    }
}