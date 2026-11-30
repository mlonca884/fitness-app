using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    // Samostalan katalog ciljeva s preporukama, bez povezivanja s pojedinim korisnikom.
    public class TrainingGoal
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Recommendations { get; set; } = string.Empty;
    }
}
