namespace DAL.Models
{
    // Spojni entitet za M:N vezu Workout <-> Exercise.
    // Jedan zapis predstavlja jednu vježbu uključenu u jedan trening.
    // U bazi se ta M:N veza ostvaruje kroz dvije 1:N veze prema ovom entitetu:
    // Workout -> WorkoutExercise i Exercise -> WorkoutExercise.
    public class WorkoutExercise
    {
        public int Id { get; set; }

        public int WorkoutId { get; set; }

        public int ExerciseId { get; set; }
        public Workout Workout { get; set; } = null!;
        public Exercise Exercise { get; set; } = null!;

        // Ovi podaci pripadaju vezi: ista vježba može imati drugačiji raspored u drugom treningu.
        public int Order { get; set; } = 1;
        public int Sets { get; set; } = 3;
        public int Reps { get; set; } = 10;
    }
}
