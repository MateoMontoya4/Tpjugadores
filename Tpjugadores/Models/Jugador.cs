using System;
using System.Collections.Generic;
using System.Text;

namespace Tpjugadores.Models
{
    public class Jugador : Persona, IRegistrable
    {
        public string Posicion { get; set; }
        public int Numero { get; set; }

        public Jugador(string nombre, int edad, string posicion, int numero)
            : base(nombre, edad)
        {
            Posicion = posicion;
            Numero = numero;
        }

        public string ObtenerInfo()
        {
            return $"{Numero} - {Nombre} ({Posicion})";
        }
    }
}
