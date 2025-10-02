using IntegrationApp.Controllers;
using IntegrationApp.Models;
using IntegrationApp.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Xunit;

namespace IntegrationApp.Tests
{
    public class EmployeeControllerTests
    {
        [Fact]
        public async Task Index_ReturnsViewWithModel()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            mockService.Setup(s => s.GetEmployeesAsync("", "LastName"))
                       .ReturnsAsync(new List<Employee>
                       {
                           new Employee
                           {
                               Id = 1,
                               FirstName = "Rick",
                               LastName = "Sanchez",
                               PayrollNumber = "P001",
                               Email = "rick@example.com"
                           }
                       });

            var controller = new EmployeeController(mockService.Object);

            // Act
            var result = await controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Employee>>(viewResult.Model);
            Assert.Single(model);
        }

        [Fact]
        public async Task Import_WithNoFile_RedirectsToIndex()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            var controller = new EmployeeController(mockService.Object)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
            };
            // Act
            var result = await controller.Import(null);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task Edit_Post_ValidModel_UpdatesAndRedirects()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            mockService.Setup(s => s.UpdateEmployeeAsync(It.IsAny<Employee>()))
                .Returns(Task.CompletedTask);

            var controller = new EmployeeController(mockService.Object)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
            };
            
            var employee = new Employee
            {
                Id = 1,
                FirstName = "Morty",
                LastName = "Smith",
                PayrollNumber = "P002",
                Email = "morty@example.com", // обязательно
                DateOfBirth = DateTime.Now.AddYears(-20), // чтобы не был default
                StartDate = DateTime.Now
            };

            // Act
            var result = await controller.Edit(employee);

            // Assert
            mockService.Verify(s => s.UpdateEmployeeAsync(employee), Times.Once);
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }
    }
}
