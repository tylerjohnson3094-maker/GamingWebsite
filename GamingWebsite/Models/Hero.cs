using System.ComponentModel.DataAnnotations;

namespace GamingWebsite.Models
{
    public class Hero
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = string.Empty;   // Tank, Damage, Support

        [Required]
        [StringLength(20)]
        public string SubRole { get; set; } = string.Empty; // Stalwart, Flanker, Tactician, etc.

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Difficulty { get; set; }

        public bool IsMyMain { get; set; }
    }
}