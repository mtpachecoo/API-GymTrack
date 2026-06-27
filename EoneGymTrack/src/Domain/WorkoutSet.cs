using EoneGymTrack.src.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EoneGymTrack.src.Domain
{
    public class WorkoutSet : IValidatable
    {
        public int SetNumber { get; private set; }
        public Exercise Exercisee { get; private set; }
        public int RepNumber { get; private set; }

        public WorkoutSet(int  setNumber, Exercise exercisee, int repNumber)
        {
            SetNumber = setNumber;
            Exercisee = exercisee;
            RepNumber = repNumber;

            if (!Validar())
            {
                throw new ArgumentException("Campos inseridos incorretamente!");
            }
        }

        public bool Validar()
        {
            return (Exercisee != null && SetNumber > 0 && RepNumber > 0);
        }
    }
}
