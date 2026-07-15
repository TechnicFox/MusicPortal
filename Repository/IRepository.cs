using MusicPortal.Models;

namespace MusicPortal.Repository
{
    public interface IRepository
    {
        Task<List<User>> GetUserList();
        Task<User?> GetUser(int id);
        Task<User?> GetUserByUsername(string username);
        Task<User?> Authenticate(string username, string password);
        Task CreateUser(User user);
        void UpdateUser(User user);
        Task DeleteUser(int id);
        Task<User?> GetUserWithPermissions(int id);
        Task<List<Permission>> GetAllPermissions();
        Task UpdateUserPermissions(int userId, List<int> permissionIds);

        Task<List<Genre>> GetGenreList();
        Task<Genre?> GetGenre(int id);
        Task CreateGenre(Genre genre);
        void UpdateGenre(Genre genre);
        Task DeleteGenre(int id);

        Task<List<Song>> GetSongList();
        Task<List<Song>> GetSongsByGenre(int genreId);
        Task<Song?> GetSong(int id);
        Task CreateSong(Song song);
        void UpdateSong(Song song);
        Task DeleteSong(int id);

        Task<List<RegistrationRequest>> GetRegistrationRequests();
        Task<RegistrationRequest?> GetRegistrationRequest(int id);
        Task CreateRegistrationRequest(RegistrationRequest request);
        Task ApproveRegistrationRequest(int id);
        Task DeleteRegistrationRequest(int id);

        Task Save();
    }
}
