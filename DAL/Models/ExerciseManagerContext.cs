using Microsoft.EntityFrameworkCore;

namespace DAL.Models
{
    public class ExerciseManagerContext : DbContext
    {
        public ExerciseManagerContext(DbContextOptions<ExerciseManagerContext> options)
            : base(options)
        {
        }

        public DbSet<Exercise> Exercises { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Exercise>().Ignore(exercise => exercise.WorkoutExercises);
        }
    }
}
