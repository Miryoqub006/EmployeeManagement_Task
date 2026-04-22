using CsvHelper;
using CsvHelper.Configuration;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Entities;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Mappings;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> ImportEmployeesFromCsvAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return 0;

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                HeaderValidated = null, 
                MissingFieldFound = null,
                PrepareHeaderForMatch = args => args.Header.Trim() 
            };

            using (var reader = new StreamReader(file.OpenReadStream()))
            using (var csv = new CsvReader(reader, config))
            {
                csv.Context.RegisterClassMap<EmployeeMapping>();

                try
                {
                    var records = csv.GetRecords<Employee>().ToList();

                    if (records.Any())
                    {
                        await _context.Employees.AddRangeAsync(records);
                        await _context.SaveChangesAsync();
                    }

                    return records.Count;
                }
                catch (Exception ex)
                {
                    throw new Exception($"CSV Parsing error: {ex.Message}");
                }
            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
           return await _context.Employees
                .OrderBy(e => e.Surname)
                .ToListAsync();
        }
    }
}