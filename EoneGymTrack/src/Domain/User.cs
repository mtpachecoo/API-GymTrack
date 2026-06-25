using EoneGymTrack.src.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EoneGymTrack.src.Domain
{
    public class User : IValidatable
    {
        public string Nome { get; private set; }
        public int Idade { get; private set; }
        public DateTime DataNascimento { get; private set; }
        public double Peso { get; private set; }
        public double Altura { get; private set; }
        public User(string nome, int idade, DateTime dataNascimento, double peso, double altura)
        {
                Nome = nome;
                Idade = idade;
                DataNascimento = dataNascimento;
                Peso = peso;
                Altura = altura;
                
                if (!Validar())
                {
                throw new ArgumentException("Dados invalidos pra criar user");
                }
        }

        public bool Validar()
        {
            return (!string.IsNullOrEmpty(Nome) && Idade > 0 && Peso > 0 && Altura > 0);
        }
    }
}
