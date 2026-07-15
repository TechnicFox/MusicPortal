using Microsoft.EntityFrameworkCore;
using MusicPortal.Models;

namespace MusicPortal.Repository
{
    public class MusicRepository : IRepository
    {
        private readonly MusicContext _context;

        public MusicRepository(MusicContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetUserList()
        {
            return await _context.Users
                .Include(u => u.UserPermissions).ThenInclude(up => up.Permission)
                .ToListAsync();
        }

        public async Task<User?> GetUser(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> Authenticate(string username, string password)
        {
            return await _context.Users
                .Include(u => u.UserPermissions).ThenInclude(up => up.Permission)
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }

        public async Task CreateUser(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public void UpdateUser(User user)
        {
            _context.Entry(user).State = EntityState.Modified;
        }

        public async Task DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
                _context.Users.Remove(user);
        }

        public async Task<User?> GetUserWithPermissions(int id)
        {
            return await _context.Users
                .Include(u => u.UserPermissions).ThenInclude(up => up.Permission)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<Permission>> GetAllPermissions()
        {
            return await _context.Permissions.ToListAsync();
        }

        public async Task UpdateUserPermissions(int userId, List<int> permissionIds)
        {
            var user = await _context.Users
                .Include(u => u.UserPermissions)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return;

            _context.UserPermissions.RemoveRange(user.UserPermissions);

            foreach (var permissionId in permissionIds)
            {
                _context.UserPermissions.Add(new UserPermission
                {
                    UserId = userId,
                    PermissionId = permissionId
                });
            }
        }

        public async Task<List<Genre>> GetGenreList()
        {
            return await _context.Genres.ToListAsync();
        }

        public async Task<Genre?> GetGenre(int id)
        {
            return await _context.Genres.FindAsync(id);
        }

        public async Task CreateGenre(Genre genre)
        {
            await _context.Genres.AddAsync(genre);
        }

        public void UpdateGenre(Genre genre)
        {
            _context.Entry(genre).State = EntityState.Modified;
        }

        public async Task DeleteGenre(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre != null)
                _context.Genres.Remove(genre);
        }

        public async Task<List<Song>> GetSongList()
        {
            return await _context.Songs.Include(s => s.Genre).Include(s => s.User).ToListAsync();
        }

        public async Task<List<Song>> GetSongsByGenre(int genreId)
        {
            return await _context.Songs.Include(s => s.Genre).Include(s => s.User)
                .Where(s => s.GenreId == genreId).ToListAsync();
        }

        public async Task<Song?> GetSong(int id)
        {
            return await _context.Songs.Include(s => s.Genre).Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task CreateSong(Song song)
        {
            await _context.Songs.AddAsync(song);
        }

        public void UpdateSong(Song song)
        {
            _context.Entry(song).State = EntityState.Modified;
        }

        public async Task DeleteSong(int id)
        {
            var song = await _context.Songs.FindAsync(id);
            if (song != null)
                _context.Songs.Remove(song);
        }

        public async Task<List<RegistrationRequest>> GetRegistrationRequests()
        {
            return await _context.RegistrationRequests.ToListAsync();
        }

        public async Task<RegistrationRequest?> GetRegistrationRequest(int id)
        {
            return await _context.RegistrationRequests.FindAsync(id);
        }

        public async Task CreateRegistrationRequest(RegistrationRequest request)
        {
            await _context.RegistrationRequests.AddAsync(request);
        }

        public async Task ApproveRegistrationRequest(int id)
        {
            var request = await _context.RegistrationRequests.FindAsync(id);
            if (request != null)
            {
                request.IsApproved = true;
                _context.Entry(request).State = EntityState.Modified;

                var userPermission = new UserPermission
                {
                    UserId = 0,
                    PermissionId = 2
                };

                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    Password = request.Password,
                    UserPermissions = new List<UserPermission> { new UserPermission { PermissionId = 2 } },
                    CreatedAt = DateTime.UtcNow
                };
                await _context.Users.AddAsync(user);
            }
        }

        public async Task DeleteRegistrationRequest(int id)
        {
            var request = await _context.RegistrationRequests.FindAsync(id);
            if (request != null)
                _context.RegistrationRequests.Remove(request);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
