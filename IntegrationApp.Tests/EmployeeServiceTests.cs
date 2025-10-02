using IntegrationApp.Data;
using IntegrationApp.Models;
using IntegrationApp.Service;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IntegrationApp.Tests
{
    public class EmployeeServiceTests
    {
        private EmployeeService GetService(out AppDbContext context)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // fresh DB
                .Options;

            context = new AppDbContext(options);
            return new EmployeeService(context);
        }

        [Fact]
        public async Task ImportCsvAsync_ShouldReturnCorrectCount()
        {
            // Arrange
            var service = GetService(out var context);
            var csv = "Personnel_Records.Payroll_Number,Personnel_Records.Forenames,Personnel_Records.Surname,Personnel_Records.Date_of_Birth,Personnel_Records.Telephone,Personnel_Records.Mobile,Personnel_Records.Address,Personnel_Records.Address_2,Personnel_Records.Postcode,Personnel_Records.EMail_Home,Personnel_Records.Start_Date\n" +
                      "EMP01,John,Doe,01/01/1990,12345,67890,Street 1,,12345,john@example.com,01/01/2020";

            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv));

            // Act
            int count = await service.ImportCsvAsync(stream);

            // Assert
            Assert.Equal(1, count);
            Assert.Single(context.Employees);
        }

        [Fact]
        public async Task GetEmployeesAsync_ShouldReturnSortedByLastName()
        {
            // Arrange
            var service = GetService(out var context);
            context.Employees.AddRange(
                new Employee { FirstName = "B", LastName = "Smith", Email = "b@example.com" },
                new Employee { FirstName = "A", LastName = "Anderson", Email = "a@example.com" }
            );
            await context.SaveChangesAsync();

            // Act
            var result = await service.GetEmployeesAsync("", "LastName");

            // Assert
            Assert.Equal("Anderson", result.First().LastName);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ShouldUpdateRecord()
        {
            // Arrange
            var service = GetService(out var context);
            var emp = new Employee { FirstName = "Old", LastName = "Name", Email = "emp@example.com" };
            context.Employees.Add(emp);
            await context.SaveChangesAsync();

            // Act
            emp.FirstName = "New";
            await service.UpdateEmployeeAsync(emp);

            // Assert
            var updated = await context.Employees.FindAsync(emp.Id);
            Assert.Equal("New", updated.FirstName);
        }
    }
}
