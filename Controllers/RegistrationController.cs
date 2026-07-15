using Microsoft.AspNetCore.Mvc;
using MusicPortal.Models;
using MusicPortal.Repository;

namespace MusicPortal.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IRepository _repo;

        public RegistrationController(IRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistrationRequest request)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _repo.GetUserByUsername(request.Username);
                if (existingUser != null)
                {
                    ViewBag.Error = "Username already exists";
                    return View(request);
                }

                await _repo.CreateRegistrationRequest(request);
                await _repo.Save();
                ViewBag.Success = "Registration request submitted. Please wait for admin approval.";
                return View();
            }
            return View(request);
        }
    }
}
