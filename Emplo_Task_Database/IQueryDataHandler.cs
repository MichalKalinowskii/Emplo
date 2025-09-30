using Emplo_Task_Database.Entites;

namespace Emplo_Task_Database
{
    public interface IQueryDataHandler
    {
        Task<List<Team>> GetTeamsWithoutVacantionsIn2019();
        Task<Dictionary<Employee, int>> GetEmployeesAndQuanityOfUsedVacationThisYear();
        Task<List<Employee>> GetDotNetTeamEmployeesWithVacationIn2019();
    }
}