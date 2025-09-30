using Emplo_Task_Database;
using Emplo_Task_Database.Database;
using Emplo_Task_Database.Entites;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace XUnitTests
{
    public class EmployeeVacationTests
    {
        private readonly IQueryDataHandler queryDataHandler;

        public EmployeeVacationTests()
        {
            var services = new ServiceCollection();
            services.AddDbContext<EmployeeDbContext>();
            services.AddScoped<IQueryDataHandler, QueryDataHandler>();
            var provider = services.BuildServiceProvider();
            queryDataHandler = provider.GetRequiredService<IQueryDataHandler>();
        }

        [Fact]
        public void employee_can_request_vacation()
        {
            var vacations = new List<Vacation>() 
            { 
                new() { DateSince = DateTime.Today.AddDays(-15), DateUntil = DateTime.Today.AddDays(-5)},
                new() { DateSince = DateTime.Today.AddDays(-25), DateUntil = DateTime.Today.AddDays(-20)} 
            };

            var vacationPackage = new VacationPackage() { GrantedDays = 30 };

            var result = queryDataHandler.IfEmployeeCanRequestVacation(null, vacations, vacationPackage);
        
            Assert.True(result);
        }


        [Fact]
        public void employee_cant_request_vacation()
        {
            var vacations = new List<Vacation>()
            {
                new() { DateSince = DateTime.Today.AddDays(-15), DateUntil = DateTime.Today.AddDays(-5)},
                new() { DateSince = DateTime.Today.AddDays(-25), DateUntil = DateTime.Today.AddDays(-20)}
            };

            var vacationPackage = new VacationPackage() { GrantedDays = 20 };

            var result = queryDataHandler.IfEmployeeCanRequestVacation(null, vacations, vacationPackage);

            Assert.True(result);
        }
    }
}
