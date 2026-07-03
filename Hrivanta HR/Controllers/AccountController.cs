using HrivantaHR.Models.Account;
using HrivantaHR.Services.Account;
using Microsoft.AspNetCore.Mvc;

namespace HrivantaHR.Controllers
{
    public class AccountController : Controller
    {
        private readonly LoginService _loginService;

        public AccountController(LoginService loginService)
        {
            _loginService = loginService;
        }

        // Display Login Page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Handle Login Button Click
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _loginService.ValidateUser(model.Username, model.Password);

            if (user == null)
            {
                ViewBag.Message = "Invalid username or password.";
                return View(model);
            }

            return RedirectToAction("Index", "Dashboard");
        }
    }
}