using Emplo_Task_Database.Entites;

namespace Emplo_Task_Database
{
    public interface IQueryDataHandler
    {
        Task<List<Team>> GetTeamsWithoutTakenVacantionsIn2019();
        Task<Dictionary<Employee, int>> GetEmployeesAndQuanityOfUsedVacationThisYear();
        Task<List<Employee>> GetDotNetTeamEmployeesThatTakenVacationIn2019();
        Task<List<Employee>> GetEmployees();
        int CountFreeDaysForEmployee(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage);
        bool IfEmployeeCanRequestVacation(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage);
    }
}