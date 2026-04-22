using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace EmployeeManagementSystem.Tests
{
    public class EmployeeServiceTests
    {
        private AppDbContext GetDatabaseContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task ImportEmployees_ShouldReturnZero_WhenFileIsEmpty()
        {
            var context = GetDatabaseContext();
            var service = new EmployeeService(context);
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(_ => _.Length).Returns(0); // Fayl bo'sh deb simulyatsiya qilamiz

            var result = await service.ImportEmployeesFromCsvAsync(fileMock.Object);

            Assert.Equal(0, result);
        }
    }
}