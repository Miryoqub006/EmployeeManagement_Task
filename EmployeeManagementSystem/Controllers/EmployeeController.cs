using EmployeeManagementSystem.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            return View(employees);
        }

        [HttpPost]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Iltimos, CSV faylni tanlang.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                int processedRows = await _employeeService.ImportEmployeesFromCsvAsync(file);

                TempData["Success"] = $"{processedRows} ta xodim muvaffaqiyatli import qilindi.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Xatolik yuz berdi: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}