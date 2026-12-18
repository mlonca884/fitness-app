using DAL.Models;

namespace DAL.Repositories
{
    public interface IExerciseRepository
    {
        List<Exercise> GetAll();
        Exercise? GetById(int id);

        // Dohvaca vjezbu zajedno s pripadajucim savjetima.
        // Razlikujemo nepostojecu vjezbu od vjezbe bez savjeta.
        Exercise? GetExerciseWithFitnessTips(int id);

        Exercise Add(Exercise exercise);
        bool Update(int id, Exercise exercise);
        bool Delete(int id);
    }
}
