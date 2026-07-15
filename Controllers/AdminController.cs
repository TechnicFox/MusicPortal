using Microsoft.AspNetCore.Mvc;
using MusicPortal.Models;
using MusicPortal.Repository;

namespace MusicPortal.Controllers
{
    public class AdminController : Controller
    {
        private readonly IRepository _repo;

        public AdminController(IRepository repo)
        {
            _repo = repo;
        }

        private bool HasAccess()
        {
            var perms = HttpContext.Session.GetUserPermissions();
            return perms.Contains("Admin") || perms.Contains("SuperAdmin");
        }

        private bool IsSuperAdmin()
        {
            return HttpContext.Session.GetUserPermissions().Contains("SuperAdmin");
        }

        public IActionResult Index()
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            return View();
        }

        public async Task<IActionResult> Users()
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            var users = await _repo.GetUserList();
            return View(users);
        }

        public async Task<IActionResult> Genres()
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            var genres = await _repo.GetGenreList();
            return View(genres);
        }

        [HttpGet]
        public IActionResult CreateGenre()
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGenre(Genre genre)
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                await _repo.CreateGenre(genre);
                await _repo.Save();
                return RedirectToAction(nameof(Genres));
            }
            return View(genre);
        }

        [HttpGet]
        public async Task<IActionResult> EditGenre(int id)
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            var genre = await _repo.GetGenre(id);
            if (genre == null) return NotFound();
            return View(genre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGenre(Genre genre)
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                _repo.UpdateGenre(genre);
                await _repo.Save();
                return RedirectToAction(nameof(Genres));
            }
            return View(genre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            await _repo.DeleteGenre(id);
            await _repo.Save();
            return RedirectToAction(nameof(Genres));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            await _repo.DeleteUser(id);
            await _repo.Save();
            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> RegistrationRequests()
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            var requests = await _repo.GetRegistrationRequests();
            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            await _repo.ApproveRegistrationRequest(id);
            await _repo.Save();
            return RedirectToAction(nameof(RegistrationRequests));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRequest(int id)
        {
            if (!HasAccess()) return RedirectToAction("Login", "Account");
            await _repo.DeleteRegistrationRequest(id);
            await _repo.Save();
            return RedirectToAction(nameof(RegistrationRequests));
        }

        public async Task<IActionResult> ManagePermissions()
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            var users = await _repo.GetUserList();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUserPermissions(int id)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            var user = await _repo.GetUserWithPermissions(id);
            if (user == null) return NotFound();

            ViewBag.AllPermissions = await _repo.GetAllPermissions();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUserPermissions(int id, List<int> permissionIds)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            await _repo.UpdateUserPermissions(id, permissionIds);
            await _repo.Save();
            return RedirectToAction(nameof(ManagePermissions));
        }
    }
}
