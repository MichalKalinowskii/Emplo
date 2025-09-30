using Emplo_Task_1;
using Emplo_Task_Database;
using Emplo_Task_Database.Database;
using EmploDomain;
using EmploDomain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Emplo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

            builder.Services.AddDbContext<EmployeeDbContext>(options =>
            {
                options.UseSqlite("Data Source=employee.db");
            });

            builder.Services.AddScoped<IStructure, EmployeesStructure>();
            builder.Services.AddScoped<IDomainLogic, DomainLogic>();
            builder.Services.AddScoped<IQueryDataHandler, QueryDataHandler>();

            using IHost host = builder.Build();
            using IServiceScope scope = host.Services.CreateScope();
            IServiceProvider serviceProvider = scope.ServiceProvider;
            await DataSeeder.SeedData(serviceProvider.GetRequiredService<EmployeeDbContext>());

            #region Task 1

            var logic = serviceProvider.GetRequiredService<IDomainLogic>();
            var rowResult = logic.HandleEmployeeStructureLogic();

            if (rowResult.IsFailure)
            {
                Console.WriteLine(rowResult.Error);
            }
            else
            {
                Console.WriteLine(rowResult.Value);
            }

            #endregion

            var queryHandler = serviceProvider.GetRequiredService<IQueryDataHandler>();

            #region Task 2

            var dotNetTeamEmployeesThatTakenVacationIn2019 = await queryHandler.GetDotNetTeamEmployeesThatTakenVacationIn2019();
            var employeesAndQuanityOfUsedVacationThisYear = await queryHandler.GetEmployeesAndQuanityOfUsedVacationThisYear();
            var teamsWithoutTakenVacationsIn2019 = await queryHandler.GetTeamsWithoutTakenVacantionsIn2019();

            Console.WriteLine($".Net team employess that took vacation in 2019 {string.Join(", ", dotNetTeamEmployeesThatTakenVacationIn2019.Select(x => x.Name))}");
            foreach (var (employee, usedDays) in employeesAndQuanityOfUsedVacationThisYear)
            {
                Console.WriteLine($"Employee: {employee.Name}, used days this year of vacation: {usedDays}");
            }
            Console.WriteLine($"Teams without taken vacation in 2019: {string.Join(", ", teamsWithoutTakenVacationsIn2019.Select(x => x.Name))}");
            

            #endregion

            var employees = await queryHandler.GetEmployees();

            #region Task 3

            foreach (var employee in employees)
            {
                var usedDays = queryHandler.CountFreeDaysForEmployee(employee, employee.Vacations.ToList(), employee.VacationPackage);
                Console.WriteLine($"Employee: {employee.Name}, have {usedDays} remaing days this year of vacation");
            }

            #endregion

            #region Task 4 

            foreach (var employee in employees)
            {
                var employeeCanRequestVacation = queryHandler.IfEmployeeCanRequestVacation(employee, employee.Vacations.ToList(), employee.VacationPackage);

                if (employeeCanRequestVacation)
                {
                    Console.WriteLine($"Employee: {employee.Name}, can request vacation");
                    continue;
                }
                else
                {
                    Console.WriteLine($"Employee: {employee.Name}, can not request vacation");
                }
            }

            #endregion

            #region Task 5

            //Dodany osobny projekt XUnitTests

            #endregion


            #region Task 6

            //1. Zamiast pobierać każdy parametr z osobna można użyć JOIN-a w zapytaniu SQL i pobrać wszystko za jednym razem
            //2. Można pobrać wszystkich pracowników poprzez INCLUDE w EF Core
            //3. Można użyć cache-owania wyników zapytań do bazy danych, aby uniknąć wielokrotnych zapytań o te same dane
            //4. Można przygotować specjalny widok w bazie danych, który będzie zawierał już przetworzone dane

            #endregion

            await host.RunAsync();
        }
    }
}
