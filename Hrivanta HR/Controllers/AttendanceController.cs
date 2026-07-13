using HrivantaHR.Models.Attendance;
using HrivantaHR.Services.Attendance;
using HrivantaHR.Services.Employee;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HrivantaHR.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly AttendanceService _attendanceService;
        private readonly EmployeeService _employeeService;

        public AttendanceController(
            AttendanceService attendanceService,
            EmployeeService employeeService)
        {
            _attendanceService = attendanceService;
            _employeeService = employeeService;
        }

        public IActionResult Index()
        {
            var attendance = _attendanceService.GetAllAttendance();
            return View(attendance);
        }

        [HttpGet]
        public IActionResult Add()
        {
            LoadEmployees();
            return View();
        }

        [HttpPost]
        public IActionResult Add(AttendanceModel model)
        {
            LoadEmployees();

            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                return View(model);
            }

            if (model.CheckIn.HasValue && model.CheckOut.HasValue)
            {
                model.WorkingHours =
                    (decimal)(model.CheckOut.Value - model.CheckIn.Value).TotalHours;
            }

            _attendanceService.AddAttendance(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(long id)
        {
            var attendance = _attendanceService.GetAttendanceById(id);

            if (attendance == null)
                return NotFound();

            LoadEmployees();

            return View(attendance);
        }

        [HttpPost]
        public IActionResult Edit(AttendanceModel model)
        {
            LoadEmployees();

            if (!ModelState.IsValid)
                return View(model);

            if (model.CheckIn.HasValue && model.CheckOut.HasValue)
            {
                model.WorkingHours =
                    (decimal)(model.CheckOut.Value - model.CheckIn.Value).TotalHours;
            }

            if (!model.CheckIn.HasValue)
            {
                model.Status = "Absent";
            }
            else
            {
                var officeTime = new TimeSpan(9, 0, 0);

                if (model.CheckIn.Value > officeTime)
                    model.Status = "Late";
                else
                    model.Status = "Present";

                if (model.WorkingHours < 4)
                    model.Status = "Half Day";
            }

            _attendanceService.UpdateAttendance(model);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(long id)
        {
            var attendance = _attendanceService.GetAttendanceById(id);

            if (attendance == null)
                return NotFound();

            return View(attendance);
        }

        public IActionResult Delete(long id)
        {
            _attendanceService.DeleteAttendance(id);

            return RedirectToAction(nameof(Index));
        }

        private void LoadEmployees()
        {
            var employees = _employeeService.GetAllEmployees();

            ViewBag.Employees = employees
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.EmployeeCode} - {x.FirstName} {x.LastName}"
                })
                .ToList();
        }
    }
}