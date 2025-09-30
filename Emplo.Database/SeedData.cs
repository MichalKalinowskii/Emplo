using Microsoft.EntityFrameworkCore;

namespace Emplo_Task_Database.Database
{
    public class DataSeeder
    {
        private const string inserts = @$"
            INSERT INTO Team (id, name) VALUES
            (1, 'Development'),
            (2, 'HR'),
            (3, 'Marketing'),
            (4, '.NET'),
            (5, 'Support');

            INSERT INTO VacationPackage (id, name, grantedDays, year) VALUES
            (1, 'Standard 2023', 20, 2023),
            (2, 'Premium 2023', 25, 2023),
            (3, 'Standard 2024', 20, 2024),
            (4, 'Standard 2019', 20, 2019),
            (5, 'Premium 2019', 25, 2019),
            (6, 'Standard 2022', 20, 2022);

            INSERT INTO Employee (id, name, teamId, vacationPackageId) VALUES
            (1, 'Jan Kowalski', 1, 1),
            (2, 'Anna Nowak', 2, 2),
            (3, 'Piotr Wiśniewski', 1, 1),
            (4, 'Katarzyna Zielińska', 3, 3),
            (5, 'Michał Lewandowski', 4, 4),
            (6, 'Joanna Kwiatkowska', 4, 5),
            (7, 'Tomasz Piątek', 1, 4),
            (8, 'Ewa Dąbrowska', 5, 6),
            (9, 'Paweł Król', 2, 5),
            (10, 'Agnieszka Mazur', 3, 1);

            INSERT INTO Vacation (id, dateSince, dateUntil, numberOfHours, isPartialVacation, employeeId) VALUES
            (1, '2025-07-01 09:00:00', '2025-07-10 18:00:00', 8, 0, 1),
            (2, '2019-08-05 09:00:00', '2025-08-05 13:00:00', 4, 1, 2),
            (3, '2023-12-20 09:00:00', '2023-12-31 18:00:00', 8, 0, 3),
            (4, '2024-01-15 09:00:00', '2024-01-15 17:00:00', 8, 1, 4),
            (5, '2019-03-10 09:00:00', '2019-03-15 18:00:00', 8, 0, 5),
            (6, '2019-07-01 09:00:00', '2019-07-05 18:00:00', 8, 0, 7),
            (7, '2022-05-10 09:00:00', '2022-05-20 18:00:00', 8, 0, 9),
            (8, '2019-11-01 09:00:00', '2019-11-10 18:00:00', 8, 0, 9),
            (9, '2023-04-15 09:00:00', '2023-04-20 18:00:00', 8, 0, 10); 
        ";

        public static async Task SeedData(EmployeeDbContext context)
        {
            await context.Database.EnsureDeletedAsync();

            await context.Database.EnsureCreatedAsync();

            await context.Database.ExecuteSqlRawAsync(inserts);
        }
    }
}
