using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

//namespace EmployeeManagement.Controllers
//{
//    public class EmployeesController : Controller
//    {
//        public IActionResult Index()
//        {
//            var employees = new List<Employee>
//            {
//                new Employee
//                {
//                    Id = 1,
//                    Name = "John Tan",
//                    Email = "john@example.com",
//                    Department = "IT",
//                    Position = "Software Engineer",
//                    JoinDate = new DateTime(2024, 1, 15)
//                },

//                new Employee
//                {
//                    Id = 2,
//                    Name = "Sarah Lim",
//                    Email = "sarah@example.com",
//                    Department = "Finance",
//                    Position = "Financial Analyst",
//                    JoinDate = new DateTime(2023, 6, 20)
//                },

//                new Employee
//                {
//                    Id = 3,
//                    Name = "David Wong",
//                    Email = "david@example.com",
//                    Department = "HR",
//                    Position = "HR Executive",
//                    JoinDate = new DateTime(2022, 9, 10)
//                }
//            };

//            return View(employees);
//        }
//    }
//}

namespace EmployeeManagement.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Basic
        //public async Task<IActionResult> Index()
        //{
        //    var employees = await _context.Employees.ToListAsync();

        //    return View(employees);
        //}

        //Added function Employee Search
        public async Task<IActionResult> Index(string searchString)
        {
            // Used LINQ with Entity Framework Core to filter employee records based on search criteria
            var employees = from e in _context.Employees
                            select e;

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                employees = employees.Where(e =>
                    e.Name.Contains(searchString) ||
                    e.Email.Contains(searchString) ||
                    e.Department.Contains(searchString) ||
                    e.Position.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            return View(await employees.ToListAsync());
        }

        // Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            // Do not save user input if it does not conform to the model's validation rules
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            _context.Employees.Add(employee); // Add a new Employee

            await _context.SaveChangesAsync(); // Store it into DB

            return RedirectToAction(nameof(Index)); // Redirect to Employee List page once done
        }

        // Edit
        // GET for View to display the data
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST for update/save the data when clicked the Save Changes button
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            _context.Update(employee); // Tell Entity Framework: This Employee has been modified

            await _context.SaveChangesAsync(); // Writ into SQLite

            return RedirectToAction(nameof(Index));
        }

        // Delete GET for View to get the selected id and pop up the Confirm Delete's page (Views/Employees/Delete)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}