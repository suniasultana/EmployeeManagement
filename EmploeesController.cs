using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagement.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employees/HighSalary?minSalary=50000
        public async Task<IActionResult> HighSalary(decimal minSalary)
        {
            // SQL parameter to prevent SQL Injection
            var param = new SqlParameter("@MinSalary", minSalary);

            // Call the stored procedure
            var employees = await _context.Employees
                .FromSqlRaw("EXEC GetEmployeesWithSalaryAbove @MinSalary", param)
                .ToListAsync();

            return View(employees);
        }
    }
}