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

            #region Task 2

            var queryHandler = serviceProvider.GetRequiredService<IQueryDataHandler>();
            var teamsWithoutVacationsIn2019 = await queryHandler.GetTeamsWithoutVacantionsIn2019();
            var employeesAndQuanityOfUsedVacationThisYear = await queryHandler.GetEmployeesAndQuanityOfUsedVacationThisYear();
            var dotNetTeamEmployeesWithVacationIn2019 = await queryHandler.GetDotNetTeamEmployeesWithVacationIn2019();

            #endregion

            await host.RunAsync();
        }
    }
}
