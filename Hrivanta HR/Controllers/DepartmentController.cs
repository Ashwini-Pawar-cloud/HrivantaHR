using HrivantaHR.Models.Department;
using HrivantaHR.Services.Department;
using Microsoft.AspNetCore.Mvc;

namespace HrivantaHR.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly DepartmentService _departmentService;

        public DepartmentController(DepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments();
            return View(departments);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(DepartmentModel model)
        {
            if (ModelState.IsValid)
            {
                _departmentService.AddDepartment(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var department = _departmentService.GetDepartmentById(id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        public IActionResult Edit(DepartmentModel model)
        {
            if (ModelState.IsValid)
            {
                _departmentService.UpdateDepartment(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public IActionResult Delete(int id)
        {
            _departmentService.DeleteDepartment(id);

            return RedirectToAction("Index");
        }
    }
}