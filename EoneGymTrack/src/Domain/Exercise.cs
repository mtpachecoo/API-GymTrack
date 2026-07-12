using EoneGymTrack.src.Domain;
using EoneGymTrack.src.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EoneGymTrack.src.Domain
{
    public class Exercise : IValidatable
    {
        public string Nome { get; private set; }
        public MuscleGroup MuscleeGroup { get; private set; }

        public Exercise(string nome, MuscleGroup muscleeGroup)
        {
            Nome = nome;
            MuscleeGroup = muscleeGroup;

            if (!Validar())
            {
                throw new ArgumentException("Dados inseridos incorretamente");
            }
        }

        public bool Validar()
        {
            return (!string.IsNullOrEmpty(Nome) && Enum.IsDefined(typeof(MuscleGroup), MuscleeGroup));
        }
    }
}
