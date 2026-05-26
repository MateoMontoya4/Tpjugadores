using System;
using System.Collections.Generic;
using System.Text;

namespace Tpjugadores.Models
{
    public class Entrenador : Persona
    {
        public int Experiencia { get; set; }

        public Entrenador(string nombre, int edad, int experiencia)
            : base(nombre, edad)
        {
            Experiencia = experiencia;
        }

        public void DirigirEquipo()
        {
            Console.WriteLine($"{Nombre} está dirigiendo el equipo.");
        }
    }
}
