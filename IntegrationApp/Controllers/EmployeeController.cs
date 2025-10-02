using IntegrationApp.Models;
using IntegrationApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace IntegrationApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        //  Index page with employees table
        public async Task<IActionResult> Index(string search = "", string sort = "LastName")
        {
            var employees = await _employeeService.GetEmployeesAsync(search, sort);
            return View(employees);
        }

        //  Import employees from CSV
        [HttpPost]
        public async Task<IActionResult> Import(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a valid CSV file.";
                return RedirectToAction("Index");
            }

            using var stream = file.OpenReadStream();
            int importedCount = await _employeeService.ImportCsvAsync(stream);
            TempData["Success"] = $"{importedCount} employees successfully imported.";
            return RedirectToAction("Index");
        }


        //  Edit employee (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employees = await _employeeService.GetEmployeesAsync("", "LastName");
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        //  Edit employee (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (!ModelState.IsValid) return View(employee);

            await _employeeService.UpdateEmployeeAsync(employee);
            TempData["Success"] = "Employee updated successfully!";
            return RedirectToAction("Index");
        }
    }
}