using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    // Samostalan katalog opreme, bez relacija prema drugim entitetima.
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Instructions { get; set; } = string.Empty;
    }
}
