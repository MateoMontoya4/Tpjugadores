using System;
using System.Collections.Generic;
using System.Text;

namespace Tpjugadores.Models
{
    public abstract class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Persona(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"Nombre: {Nombre} - Edad: {Edad}");
        }
    }
}
