using DAL.Models;
using DAL.Repositories;
using FitnessApp.DTO;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Controllers
{
    [ApiController]
    [Route("api/exercises")]
    public class ExercisesController : ControllerBase
    {
        private readonly IExerciseRepository _repository;

        public ExercisesController(IExerciseRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<List<ExerciseDto>> GetAll()
        {
            var exercises = _repository.GetAll();

            var exerciseDtos = exercises.Select(e => new ExerciseDto
            {
                Id = e.Id,
                Name = e.Name,
                MuscleGroup = e.MuscleGroup,
                Description = e.Description
            }).ToList();

            return Ok(exerciseDtos);
        }

        [HttpGet("{id:int}")]
        public ActionResult<ExerciseDto> GetById(int id)
        {
            var exercise = _repository.GetById(id);

            if (exercise is null)
                return NotFound();

            var exerciseDto = new ExerciseDto
            {
                Id = exercise.Id,
                Name = exercise.Name,
                MuscleGroup = exercise.MuscleGroup,
                Description = exercise.Description
            };

            return Ok(exerciseDto);
        }

        [HttpGet("{id:int}/fitness-tips")]
        public ActionResult<List<FitnessTipDto>> GetFitnessTipsByExerciseId(int id)
        {
            var exercise = _repository.GetExerciseWithFitnessTips(id);

            if (exercise is null)
                return NotFound();

            var fitnessTips = exercise.FitnessTips
                .Select(ft => new FitnessTipDto
                {
                    Id = ft.Id,
                    Title = ft.Title,
                    Content = ft.Content
                })
                .ToList();

            return Ok(fitnessTips);
        }

        [HttpPost]
        public ActionResult<Exercise> Add([FromBody] Exercise exercise)
        {
            var createdExercise = _repository.Add(exercise);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdExercise.Id },
                createdExercise);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Exercise exercise)
        {
            var updated = _repository.Update(id, exercise);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var deleted = _repository.Delete(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}