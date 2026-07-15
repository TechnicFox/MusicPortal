using System.ComponentModel.DataAnnotations;

namespace MusicPortal.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Genre name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Genre name must be between 2 and 100 characters")]
        [Display(Name = "Genre Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
    }
}
