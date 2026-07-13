using HrivantaHR.Models.EmployeeType;
using HrivantaHR.Services.EmployeeType;
using Microsoft.AspNetCore.Mvc;

namespace HrivantaHR.Controllers
{
    public class EmployeeTypeController : Controller
    {
        private readonly EmployeeTypeService _employeeTypeService;

        public EmployeeTypeController(EmployeeTypeService employeeTypeService)
        {
            _employeeTypeService = employeeTypeService;
        }

        public IActionResult Index()
        {
            var employeeTypes = _employeeTypeService.GetAllEmployeeTypes();
            return View(employeeTypes);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(EmployeeTypeModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _employeeTypeService.AddEmployeeType(model);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var employeeType = _employeeTypeService.GetEmployeeTypeById(id);

            if (employeeType == null)
                return NotFound();

            return View(employeeType);
        }

        [HttpPost]
        public IActionResult Edit(EmployeeTypeModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _employeeTypeService.UpdateEmployeeType(model);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            _employeeTypeService.DeleteEmployeeType(id);

            return RedirectToAction(nameof(Index));
        }
    }
}