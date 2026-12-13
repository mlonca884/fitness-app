using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    // Samostalan savjet o treniranju, bez relacija prema drugim entitetima.
    public class FitnessTip
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public int ExerciseId { get; set; }

        // Navigacijsko svojstvo
        public Exercise Exercise { get; set; } = null;

    }
}
