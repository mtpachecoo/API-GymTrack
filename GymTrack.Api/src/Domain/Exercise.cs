namespace GymTrack.Api.src.Domain
{
    public class Exercise : IValidatable
    {
        public string Nome { get; private set; }
        public MuscleGroup MuscleGroup { get; private set; }

        public Exercise(string nome, MuscleGroup muscleGroup)
        {
            Nome = nome;
            MuscleGroup = muscleGroup;

            if (!Validar())
            {
                throw new ArgumentException("Dados inseridos incorretamente");
            }
        }

        public bool Validar()
        {
            return (!string.IsNullOrEmpty(Nome) && Enum.IsDefined(typeof(MuscleGroup), MuscleGroup));
        }
    }
}
