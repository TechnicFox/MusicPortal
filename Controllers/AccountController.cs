using Microsoft.AspNetCore.Mvc;
using MusicPortal.Models;
using MusicPortal.Repository;

namespace MusicPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly IRepository _repo;

        public AccountController(IRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Username and password are required";
                return View();
            }

            var user = await _repo.Authenticate(username, password);
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }

            if (user.UserPermissions == null || user.UserPermissions.Count == 0)
            {
                ViewBag.Error = "Your account has no permissions assigned";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Permissions", string.Join(",", user.UserPermissions.Select(up => up.Permission!.Name)));

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
