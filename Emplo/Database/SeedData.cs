using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emplo.Database
{
    internal class DataSeeder
    {
        private const string inserts = @$"
            INSERT INTO Team (id, name) VALUES
            (1, 'Development'),
            (2, 'HR'),
            (3, 'Marketing');

            INSERT INTO VacationPackage (id, name, grantedDays, year) VALUES
            (1, 'Standard 2023', 20, 2023),
            (2, 'Premium 2023', 25, 2023),
            (3, 'Standard 2024', 20, 2024);

            INSERT INTO Employee (id, name, teamId, vacationPackageId) VALUES
            (1, 'Jan Kowalski', 1, 1),
            (2, 'Anna Nowak', 2, 2),
            (3, 'Piotr Wiśniewski', 1, 1),
            (4, 'Katarzyna Zielińska', 3, 3);

            INSERT INTO Vacation (id, dateSince, dateUntil, numberOfHours, isPartialVacation, employeeId) VALUES
            (1, '2023-07-01 09:00:00', '2023-07-10 18:00:00', 8, 0, 1),
            (2, '2023-08-05 09:00:00', '2023-08-05 13:00:00', 4, 1, 2),
            (3, '2023-12-20 09:00:00', '2023-12-31 18:00:00', 8, 0, 3),
            (4, '2024-01-15 09:00:00', '2024-01-15 17:00:00', 8, 1, 4);
        ";

        internal static async Task SeedData(EmployeeDbContext context)
        {
            await context.Database.EnsureDeletedAsync();

            await context.Database.EnsureCreatedAsync();

            await context.Database.ExecuteSqlRawAsync(inserts);
        }
    }
}
