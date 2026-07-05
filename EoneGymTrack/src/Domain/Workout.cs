using EoneGymTrack.src.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EoneGymTrack.src.Domain
{
    public class Workout : IValidatable
    {
        public User Usuario { get; private set; }
        public DateTime Data { get; private set; }
        private List<WorkoutSet> WorkoutSets = new List<WorkoutSet>();

        public Workout(User usuario, DateTime data, WorkoutSet primeiroSet)
        {
            Usuario = usuario;
            Data = data;
            WorkoutSets.Add(primeiroSet);
            if (!Validar())
            {
                throw new ArgumentException("Argumentos inseridos incorretamente");
            }
        }

        public void AdicionarSet(WorkoutSet workoutSet)
        {
            if (workoutSet == null)
            {
                throw new ArgumentNullException("WorkoutSet invalido");
            }
                
            WorkoutSets.Add(workoutSet);

        }

        public bool Validar()
        {
            return (Usuario != null && Data != default && WorkoutSets.Count > 0);
        }
    }
}
