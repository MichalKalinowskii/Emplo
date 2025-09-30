using Emplo.Database.Entites;

namespace Emplo.Emplo_Task_2
{
    public interface IQueryDataHandler
    {
        Task<List<Team>> GetTeamsWithoutVacantionsIn2019();
        Task<Dictionary<Employee, int>> GetEmployeesAndQuanityOfUsedVacationThisYear();
        Task<List<Employee>> GetDotNetTeamEmployeesWithVacationIn2019();
    }
}