using GymTrack.Api.src.Domain;

namespace GymTrack.Api.src.Repositories
{
    public interface IExerciseRepository
    {
        IEnumerable<Exercise> GetAll();
    }
}
