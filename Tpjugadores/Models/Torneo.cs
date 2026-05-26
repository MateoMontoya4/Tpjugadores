using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tpjugadores.Models
{
    public class Torneo
    {
        public string Nombre { get; set; }

        public List<Equipo> Equipos { get; set; }
        public List<Partido> Partidos { get; set; }

        public Torneo(string nombre)
        {
            Nombre = nombre;
            Equipos = new List<Equipo>();
            Partidos = new List<Partido>();
        }

        public void AgregarEquipo(Equipo equipo)
        {
            Equipos.Add(equipo);
        }
        public Equipo BuscarEquipo(string nombre)
        {
            return Equipos.FirstOrDefault(e => e.Nombre.ToLower() == nombre.ToLower());
        }

        public void MostrarTabla()
        {
            Console.WriteLine("\nTABLA DE POSICIONES");

            foreach (var equipo in Equipos.OrderByDescending(e => e.Puntos))
            {
                Console.WriteLine($"{equipo.Nombre} - {equipo.Puntos} pts");
            }
        }
 
}   }
