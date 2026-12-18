using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class EfExerciseRepository : IExerciseRepository
    {

        // DbContext preko kojeg repozitorij pristupa bazi podataka.
        // readonly sprjecava naknadnu promjenu reference na kontekst,
        // ali dopusta rad s podacima preko postojeceg konteksta.
        private readonly ExerciseManagerContext _context;


        // Constructor Injection - DI container osigurava
        // konfigurirani DbContext registriran u Program.cs.
        public EfExerciseRepository(ExerciseManagerContext context)
        {
            _context = context;
        }

        public List<Exercise> GetAll()
        {
            return _context.Exercises
                .OrderBy(exercise => exercise.Id)
                .ToList();
        }

        public Exercise? GetById(int id)
        {
            return _context.Exercises.Find(id);
        }

        public Exercise? GetExerciseWithFitnessTips(int id)
        {
            // Odmah uèitavamo povezane savjete uz vježbu, savjeti bi inace izostali jer EF Core po defaultu ne uèitava povezana navigacijska svojstva.
            return _context.Exercises
                .Include(e => e.FitnessTips)
                .FirstOrDefault(e => e.Id == id);
        }

        public Exercise Add(Exercise exercise)
        {
            // SQL Server dodjeljuje Id pri spremanju.
            exercise.Id = 0;
            _context.Exercises.Add(exercise);
            _context.SaveChanges();
            return exercise;
        }

        public bool Update(int id, Exercise exercise)
        {
            var existingExercise = GetById(id);
            if (existingExercise is null)
                return false;

            existingExercise.Name = exercise.Name;
            existingExercise.MuscleGroup = exercise.MuscleGroup;
            existingExercise.Description = exercise.Description;
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var exercise = GetById(id);
            if (exercise is null)
                return false;

            _context.Exercises.Remove(exercise);
            _context.SaveChanges();
            return true;
        }
    }
}
