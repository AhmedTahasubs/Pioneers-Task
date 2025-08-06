using Data_Access;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Pioneer;

namespace Application_Layer.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var employees = _context.Employees
                .Include(e => e.PropertyValues)
                .ThenInclude(pv => pv.CustomProperty)
                .ToList();
            return View(employees);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            // 34an arg3 kol el props bta3o
            var employee = _context.Employees
            .Include(e => e.PropertyValues)
            .ThenInclude(pv => pv.CustomProperty)
            .FirstOrDefault(e => e.Id == id);
            //check lw hwa msh be null 
            if (employee == null)
                return NotFound();

            return View(employee);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var customProperties = _context.CustomProperties
                .Include(e=>e.DropdownValues)
                .ToList();
            foreach (var prop in customProperties)
            {
                if (prop.Type == "Dropdown" && prop.DropdownValues == null)
                {
                    prop.DropdownValues = new List<CustomPropertyDropdownValue>();
                }
            }

            ViewBag.CustomProperties = customProperties;
            return View(new Employee());
        }
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            // Save the basic employee data
            _context.Employees.Add(employee);
            _context.SaveChanges();

            // Get custom properties from the database to know what keys to look for
            var customProperties = _context.CustomProperties.ToList();

            foreach (var prop in customProperties)
            {
                // Read the submitted value from the form using the property name
                var value = Request.Form[prop.Name];

                if (!string.IsNullOrEmpty(value))
                {
                    var employeePropertyValue = new EmployeePropertyValue
                    {
                        EmployeeId = employee.Id,
                        CustomPropertyId = prop.Id,
                        Value = value
                    };

                    _context.EmployeePropertyValues.Add(employeePropertyValue);
                }
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _context.Employees
                .Include(e => e.PropertyValues)
                .FirstOrDefault(e => e.Id == id);

            if (employee != null)
            {
                _context.EmployeePropertyValues.RemoveRange(employee.PropertyValues);
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees
                .Include(e => e.PropertyValues)
                .ThenInclude(p=>p.CustomProperty)
                .ThenInclude(c=>c.DropdownValues)
                .FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound();
            var customProperties = _context.CustomProperties
                .Include(e => e.DropdownValues)
                .ToList();
            foreach (var prop in customProperties)
            {
                if (prop.Type == "Dropdown" && prop.DropdownValues == null)
                {
                    prop.DropdownValues = new List<CustomPropertyDropdownValue>();
                }
            }

            ViewBag.CustomProperties = customProperties;

            return View(employee);
        }
        [HttpPost]
        public IActionResult Edit(int id, Employee employee, Dictionary<int, string> customValues)
        {
            var existingEmployee = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (existingEmployee == null)
                return NotFound();

            existingEmployee.Name = employee.Name;
            _context.SaveChanges();

            foreach (var kvp in customValues)
            {
                var existingValue = _context.EmployeePropertyValues
                    .FirstOrDefault(pv => pv.EmployeeId == id && pv.CustomPropertyId == kvp.Key);

                if (existingValue != null)
                {
                    existingValue.Value = kvp.Value;
                }
                else
                {
                    _context.EmployeePropertyValues.Add(new EmployeePropertyValue
                    {
                        EmployeeId = id,
                        CustomPropertyId = kvp.Key,
                        Value = kvp.Value
                    });
                }
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
