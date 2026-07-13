using HrivantaHR.Models.Employee;
using HrivantaHR.Services.Department;
using HrivantaHR.Services.Designation;
using HrivantaHR.Services.Employee;
using Microsoft.AspNetCore.Mvc;

namespace HrivantaHR.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _employeeService;
        private readonly DepartmentService _departmentService;
        private readonly DesignationService _designationService;
        private readonly IWebHostEnvironment _environment;
        public EmployeeController(
            EmployeeService employeeService,
            DepartmentService departmentService,
            DesignationService designationService,
            IWebHostEnvironment environment)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _designationService = designationService;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            LoadDepartments();
            return View(employees);
        }
        [HttpGet]
        public IActionResult Add()
        {
            LoadDepartments();
            LoadDesignations();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(EmployeeModel model)
        {
            LoadDepartments();
            LoadDesignations();

            if (!ModelState.IsValid)
                return View(model);

            if (model.PhotoFile != null)
            {
                string fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(model.PhotoFile.FileName);

                string folder =
                    Path.Combine(
                        _environment.WebRootPath,
                        "images",
                        "employees");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string filePath =
                    Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.PhotoFile.CopyToAsync(stream);
                }

                model.Photo = fileName;
            }

            _employeeService.AddEmployee(model);

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(long id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            LoadDepartments();
            LoadDesignations();
            return View(employee);
        }
        [HttpPost]
        public IActionResult Edit(EmployeeModel model)
        {
            LoadDepartments();
            LoadDesignations();
            if (!ModelState.IsValid)
                return View(model);

            _employeeService.UpdateEmployee(model);

            return RedirectToAction("Index");
        }
        public IActionResult Details(long id)
        {
            var employee = _employeeService.GetEmployeeById(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }
        public IActionResult Delete(long id)
        {
            _employeeService.DeleteEmployee(id);

            return RedirectToAction("Index");
        }
        private void LoadDepartments()
        {
            var departments = _departmentService.GetAllDepartments();

            ViewBag.Departments = departments
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.DepartmentId.ToString(),
                    Text = x.DepartmentName
                })
                .ToList();
        }
        private void LoadDesignations()
        {
            var designations = _designationService.GetAllDesignations();

            ViewBag.Designations = designations
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.DesignationId.ToString(),
                    Text = x.DesignationName
                })
                .ToList();
        }
    }
}
