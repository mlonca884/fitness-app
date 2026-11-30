using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Workout
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // 1:N User -> Workout: ovaj trening pripada jednom korisniku.
        // Više treninga može imati isti UserId, zato korisnik može imati više treninga.
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // M:N Workout <-> Exercise: trening sadrži više vježbi, a vježba se koristi u više treninga.
        // Spojni entitet omogućuje da ista vježba u različitim treninzima ima različit broj serija.
        public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
    }
}
