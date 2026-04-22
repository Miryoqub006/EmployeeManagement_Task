using EmployeeManagementSystem.Entities;
using Microsoft.AspNetCore.Http;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IEmployeeService
    {
        public Task<int> ImportEmployeesFromCsvAsync(IFormFile file);

        public Task<List<Employee>> GetAllEmployeesAsync();
    }
}