using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tpjugadores.Models
{
    public class Equipo : IPuntuable
    {
        public string Nombre { get; set; }
        public int Puntos { get; set; }
        public List<Jugador> Jugadores { get; set; }
        public Entrenador Entrenador { get; set; }

        public Equipo(string nombre)
        {
            Nombre = nombre;
            Puntos = 0;
            Jugadores = new List<Jugador>();
        }

        public void AgregarJugador(Jugador jugador)
        {
            Jugadores.Add(jugador);
        }
        public Jugador BuscarJugador(int numero)
        {
            return Jugadores.FirstOrDefault(j => j.Numero == numero);
        }

        public int CalcularPuntos()
        {
            return Puntos;
        }

        public void MostrarJugadores()
        {
            foreach (var jugador in Jugadores)
            {
                Console.WriteLine(jugador.ObtenerInfo());
            }
        }
    }
}