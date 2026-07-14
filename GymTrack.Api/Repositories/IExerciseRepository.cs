using GymTrack.Api.Domain;

namespace GymTrack.Api.Repositories
{
    public interface IExerciseRepository
    {
        IEnumerable<Exercise> GetAll();
    }
}
