using IntegrationApp.Models;

namespace IntegrationApp.Service
{
    // NOTE: Service contract for employee operations
    public interface IEmployeeService
    {
        Task<int> ImportCsvAsync(Stream fileStream);
        Task<List<Employee>> GetEmployeesAsync(string search, string sort);
        Task UpdateEmployeeAsync(Employee employee);
    }
}