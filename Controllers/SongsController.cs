using Microsoft.AspNetCore.Mvc;
using MusicPortal.Models;
using MusicPortal.Repository;

namespace MusicPortal.Controllers
{
    public class SongsController : Controller
    {
        private readonly IRepository _repo;
        private readonly IWebHostEnvironment _env;

        public SongsController(IRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        private bool CanUpload()
        {
            var perms = HttpContext.Session.GetUserPermissions();
            return perms.Contains("User") || perms.Contains("Admin") || perms.Contains("Publisher") || perms.Contains("SuperAdmin");
        }

        private bool CanEditDelete(Song song)
        {
            var perms = HttpContext.Session.GetUserPermissions();
            if (perms.Contains("Admin") || perms.Contains("SuperAdmin"))
                return true;

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId != null && song.UserId == userId.Value && (perms.Contains("Publisher") || perms.Contains("User")))
                return true;

            return false;
        }

        public async Task<IActionResult> Index(int? genreId)
        {
            List<Song> songs;
            if (genreId.HasValue)
            {
                songs = await _repo.GetSongsByGenre(genreId.Value);
            }
            else
            {
                songs = await _repo.GetSongList();
            }
            ViewBag.Genres = await _repo.GetGenreList();
            ViewBag.SelectedGenre = genreId;
            return View(songs);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var song = await _repo.GetSong((int)id);
            if (song == null) return NotFound();
            return View(song);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!CanUpload()) return RedirectToAction("Login", "Account");

            ViewBag.Genres = await _repo.GetGenreList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Song song, IFormFile? file)
        {
            if (!CanUpload()) return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (file == null || file.Length == 0)
            {
                ViewBag.Error = "Please select a file to upload";
                ViewBag.Genres = await _repo.GetGenreList();
                return View(song);
            }

            if (ModelState.IsValid)
            {
                var uploads = Path.Combine(_env.WebRootPath, "songs");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                song.FileName = fileName;
                song.UserId = userId.Value;
                song.UploadedAt = DateTime.UtcNow;

                await _repo.CreateSong(song);
                await _repo.Save();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Genres = await _repo.GetGenreList();
            return View(song);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var song = await _repo.GetSong((int)id);
            if (song == null) return NotFound();

            if (!CanEditDelete(song)) return RedirectToAction("Login", "Account");

            ViewBag.Genres = await _repo.GetGenreList();
            return View(song);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Song song)
        {
            var existingSong = await _repo.GetSong(song.Id);
            if (existingSong == null) return NotFound();

            if (!CanEditDelete(existingSong)) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                existingSong.Title = song.Title;
                existingSong.Artist = song.Artist;
                existingSong.GenreId = song.GenreId;
                _repo.UpdateSong(existingSong);
                await _repo.Save();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Genres = await _repo.GetGenreList();
            return View(song);
        }

        public async Task<IActionResult> Download(int id)
        {
            var song = await _repo.GetSong(id);
            if (song == null) return NotFound();

            var filePath = Path.Combine(_env.WebRootPath, "songs", song.FileName);
            if (!System.IO.File.Exists(filePath)) return NotFound();

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return File(memory, "application/octet-stream", song.Title + Path.GetExtension(song.FileName));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var song = await _repo.GetSong(id);
            if (song == null) return NotFound();

            if (!CanEditDelete(song)) return RedirectToAction("Login", "Account");

            var filePath = Path.Combine(_env.WebRootPath, "songs", song.FileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            await _repo.DeleteSong(id);
            await _repo.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}
