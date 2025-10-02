using CsvHelper;
using System.Globalization;
using IntegrationApp.Models;
using IntegrationApp.CsvMaps;
using IntegrationApp.Data;
using Microsoft.EntityFrameworkCore;

namespace IntegrationApp.Service
{
    // NOTE: Employee service implements business logic for employees
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        //  Import employees from CSV file
        public async Task<int> ImportCsvAsync(Stream fileStream)
        {
            using var reader = new StreamReader(fileStream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            csv.Context.RegisterClassMap<EmployeeMap>();

            var records = csv.GetRecords<Employee>().ToList();

            var existingEmails = await _context.Employees
                .Select(e => e.Email)
                .ToListAsync();

            var newRecords = records
                .Where(r => !string.IsNullOrWhiteSpace(r.Email) && !existingEmails.Contains(r.Email))
                .ToList();

            _context.Employees.AddRange(newRecords);
            await _context.SaveChangesAsync();

            return newRecords.Count;
        }


        // Get employees with optional search and sorting
        public async Task<List<Employee>> GetEmployeesAsync(string search, string sort)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.FirstName.Contains(search) ||
                    e.LastName.Contains(search) ||
                    e.Email.Contains(search) ||
                    e.PayrollNumber.Contains(search));
            }

            query = sort switch
            {
                "FirstName" => query.OrderBy(e => e.FirstName),
                "Email"     => query.OrderBy(e => e.Email),
                "StartDate" => query.OrderBy(e => e.StartDate),
                _           => query.OrderBy(e => e.LastName) // Default: by surname
            };

            return await query.ToListAsync();
        }

        //  Update an employee
        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }
    }
}
