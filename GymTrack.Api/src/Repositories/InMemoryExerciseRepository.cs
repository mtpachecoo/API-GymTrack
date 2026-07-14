using GymTrack.Api.src.Domain;

namespace GymTrack.Api.src.Repositories
{
    public class InMemoryExerciseRepository : IExerciseRepository
    {
        private readonly List<Exercise> exercises = new List<Exercise>();

        public InMemoryExerciseRepository()
        {
            exercises.Add(new Exercise("Supino reto", MuscleGroup.Peito));
            exercises.Add(new Exercise("Supino inclinado", MuscleGroup.Peito));
            exercises.Add(new Exercise("Peck Deck", MuscleGroup.Peito));
            exercises.Add(new Exercise("Elevação Militar", MuscleGroup.Ombro));
        }

        public IEnumerable<Exercise> GetAll()
        {
          return exercises.AsReadOnly();
        }
    }
}
