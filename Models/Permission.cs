using System.ComponentModel.DataAnnotations;

namespace MusicPortal.Models
{
    public class Permission
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
