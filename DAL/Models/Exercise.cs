using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string MuscleGroup { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // M:N: ista vježba može biti u više treninga, a trening može imati više vježbi.
        // WorkoutExercise povezuje vježbu i trening te čuva serije, ponavljanja i redoslijed.
        public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();

        // 1:M - jedna vježba može imati više savjeta.
        public ICollection<FitnessTip> FitnessTips { get; set; } = new List<FitnessTip>();

    }
}
