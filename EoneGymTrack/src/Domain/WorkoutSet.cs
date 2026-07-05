using EoneGymTrack.src.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EoneGymTrack.src.Domain
{
    public class WorkoutSet : IValidatable
    {
        public int SetNumber { get; private set; }
        public Exercise Exercise { get; private set; }
        public int RepNumber { get; private set; }

        public WorkoutSet(int  setNumber, Exercise exercise, int repNumber)
        {
            SetNumber = setNumber;
            RepNumber = repNumber;
            Exercise = exercise;

            if (!Validar())
            {
                throw new ArgumentException("Campos inseridos incorretamente!");
            }
        }

        public bool Validar()
        {
            return (Exercise != null && SetNumber > 0 && RepNumber > 0);
        }
    }
}
