using Emplo_Task_Database.Database;
using Emplo_Task_Database.Entites;
using Microsoft.EntityFrameworkCore;

namespace Emplo_Task_Database
{
    public class QueryDataHandler : IQueryDataHandler
    {
        private readonly EmployeeDbContext context;

        public QueryDataHandler(EmployeeDbContext context)
        {
            this.context = context;
        }


        public async Task<List<Employee>> GetDotNetTeamEmployeesWithVacationIn2019()
        {
            int year = 2019;

            return await context.Set<Employee>()
                .AsNoTracking()
                .Where(x => x.Team.Name == ".NET")
                .Where(x => x.Vacations.Any(v => v.DateSince.Year <= year 
                    && v.DateUntil.Year >= year))
                .ToListAsync();
        }

        public async Task<Dictionary<Employee, int>> GetEmployeesAndQuanityOfUsedVacationThisYear()
        {
            return await context.Set<Employee>()
                .AsNoTracking()
                .Include(x => x.Vacations)
                .ToDictionaryAsync(e => e, e => e.Vacations.SelectMany(v => Enumerable
                        .Range(0, (v.DateUntil - v.DateSince).Days + 1)
                        .Select(x => v.DateSince.AddDays(x)))
                    .Where(date => date.Year == DateTime.Today.Year)
                    .Where(date => date < DateTime.Today)
                    .Count());
        }

        public async Task<List<Team>> GetTeamsWithoutVacantionsIn2019()
        {
            int year = 2019;

            return await context.Set<Team>()
                .AsNoTracking()
                .Where(x => x.Employees
                    .All(e => e.Vacations
                        .All(v => v.DateSince.Year > year || v.DateUntil.Year < year)))
                .ToListAsync();
        }

    }
}
