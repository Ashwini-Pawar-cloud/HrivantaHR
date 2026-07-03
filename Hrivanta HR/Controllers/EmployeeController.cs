using HrivantaHR.Models.Employee;
using HrivantaHR.Services.Employee;
using Microsoft.AspNetCore.Mvc;

namespace HrivantaHR.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(EmployeeModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _employeeService.AddEmployee(model);

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(long id)
        {
            var employee = _employeeService.GetEmployeeById(id);

            return View(employee);
        }
        [HttpPost]
        public IActionResult Edit(EmployeeModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _employeeService.UpdateEmployee(model);

            return RedirectToAction("Index");
        }
        public IActionResult Delete(long id)
        {
            _employeeService.DeleteEmployee(id);

            return RedirectToAction("Index");
        }
    }
}