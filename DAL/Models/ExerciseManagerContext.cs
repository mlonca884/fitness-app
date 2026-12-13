using Microsoft.EntityFrameworkCore;

namespace DAL.Models
{
    public class ExerciseManagerContext : DbContext
    {
        public ExerciseManagerContext(DbContextOptions<ExerciseManagerContext> options)
            : base(options)
        {
        }/// <summary>
        /// zasto mi ovo trbea skuzit
        /// </summary>

        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<FitnessTip> FitnessTips { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Privremeno ignoriramo WorkoutExercises kako EF Core ne bi
            // automatski ukljuèio M:N relaciju izmeðu Exercise i Workout u bazu.
            // Ukloniti kada doðe na red implementacija te relacije.
            modelBuilder.Entity<Exercise>().Ignore(exercise => exercise.WorkoutExercises);

            modelBuilder.Entity<Exercise>()
                .HasMany(e => e.FitnessTips)
                .WithOne(ft => ft.Exercise)
                .HasForeignKey(ft => ft.ExerciseId);


        }
    }
}
