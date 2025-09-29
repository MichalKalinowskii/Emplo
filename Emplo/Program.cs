using Emplo.Database;
using Emplo_Task_1;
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

            using IHost host = builder.Build();
            using IServiceScope scope = host.Services.CreateScope();
            IServiceProvider serviceProvider = scope.ServiceProvider;

            var logic = new DomainLogic(serviceProvider.GetRequiredService<IStructure>());
            logic.HandleEmployeeLogic();

            await host.RunAsync();
        }
    }
}
