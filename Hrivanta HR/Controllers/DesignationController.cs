using HrivantaHR.Models.Designation;
using HrivantaHR.Services.Designation;
using Microsoft.AspNetCore.Mvc;

namespace HrivantaHR.Controllers
{
    public class DesignationController : Controller
    {
        private readonly DesignationService _designationService;

        public DesignationController(DesignationService designationService)
        {
            _designationService = designationService;
        }

        public IActionResult Index()
        {
            var designations = _designationService.GetAllDesignations();
            return View(designations);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(DesignationModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _designationService.AddDesignation(model);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var designation = _designationService.GetDesignationById(id);

            if (designation == null)
                return NotFound();

            return View(designation);
        }

        [HttpPost]
        public IActionResult Edit(DesignationModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _designationService.UpdateDesignation(model);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            _designationService.DeleteDesignation(id);

            return RedirectToAction(nameof(Index));
        }
    }
}