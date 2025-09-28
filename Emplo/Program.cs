using Emplo_Task_1.Models;

namespace Emplo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

            //builder.Services.AddDbContext<EmployeeDbContext>(options =>
            //{
            //    options.UseSqlite("Data Source=employee.db");
            //});

            //using IHost host = builder.Build();
            //using IServiceScope scope = host.Services.CreateScope();
            //IServiceProvider serviceProvider = scope.ServiceProvider;

            //host.RunAsync();

            var employees = new List<Emplo_Task_1.Models.Employee>
            {
                new Emplo_Task_1.Models.Employee { Id = 1, Name = "John Doe"},
                new Emplo_Task_1.Models.Employee { Id = 2, Name = "Jane Smith", SuperiorId = 1 },
                new Emplo_Task_1.Models.Employee { Id = 3, Name = "Alice Johnson", SuperiorId = 2 },
                new Emplo_Task_1.Models.Employee { Id = 4, Name = "TEST", SuperiorId = 1 }
            };
            var test = new EmployeesStructure(2);
            var test2 = test.FillEmployeeStructure(employees);
            var test3 = test2.GetSupieriorRowOfEmployee(3, 1);

            //var employeeStructures = new EmployeesStructure(employees);
            //employeeStructures.AddSubordinate(employees[1]);
            //employeeStructures.GetEmployee(employees[1].Id).AddSubordinate(employees[2]);
            //employeeStructures.AddSubordinate(employees[3]);

            Console.ReadLine();
        }
    }
}
