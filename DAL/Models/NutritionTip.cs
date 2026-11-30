using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    // Samostalan savjet o prehrani, bez relacija prema drugim entitetima.
    public class NutritionTip
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
