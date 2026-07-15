using Microsoft.EntityFrameworkCore;

namespace MusicPortal.Models
{
    public class MusicContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<RegistrationRequest> RegistrationRequests { get; set; }

        public MusicContext(DbContextOptions<MusicContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserPermission>()
                .HasKey(up => new { up.UserId, up.PermissionId });

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserId);

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.Permission)
                .WithMany()
                .HasForeignKey(up => up.PermissionId);

            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Name = "Admin" },
                new Permission { Id = 2, Name = "User" },
                new Permission { Id = 3, Name = "Publisher" },
                new Permission { Id = 4, Name = "SuperAdmin" }
            );

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Rock", Description = "Rock music" },
                new Genre { Id = 2, Name = "Pop", Description = "Pop music" },
                new Genre { Id = 3, Name = "Jazz", Description = "Jazz music" },
                new Genre { Id = 4, Name = "Classical", Description = "Classical music" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@musicportal.com",
                    Password = "admin123",
                    CreatedAt = DateTime.UtcNow
                }
            );

            modelBuilder.Entity<UserPermission>().HasData(
                new UserPermission { UserId = 1, PermissionId = 1 },
                new UserPermission { UserId = 1, PermissionId = 2 },
                new UserPermission { UserId = 1, PermissionId = 3 },
                new UserPermission { UserId = 1, PermissionId = 4 }
            );
        }
    }
}
