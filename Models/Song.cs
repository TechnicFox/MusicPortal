using System.ComponentModel.DataAnnotations;

namespace MusicPortal.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Song title is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Song title must be between 1 and 200 characters")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Artist is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Artist name must be between 1 and 200 characters")]
        [Display(Name = "Artist")]
        public string Artist { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required")]
        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        public virtual Genre? Genre { get; set; }

        public string FileName { get; set; } = string.Empty;

        public int UserId { get; set; }

        public virtual User? User { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
