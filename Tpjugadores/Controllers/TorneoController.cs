using System;
using System.Collections.Generic;
using System.Text;
using Tpjugadores.Models;

namespace Tpjugadores.Controllers
{
    public class TorneoController
    {
        private Torneo torneo;

        public TorneoController()
        {
            torneo = new Torneo("Liga MVC");
        }

        public void CrearEquipo(string nombre)
        {
            torneo.AgregarEquipo(new Equipo(nombre));
        }
        public void AgregarJugador(string equipoNombre, Jugador jugador)
        {
            Equipo equipo = torneo.BuscarEquipo(equipoNombre);

            if (equipo != null)
            {
                equipo.AgregarJugador(jugador);
            }
        }
        public void RegistrarPartido(string local, string visitante, int gl, int gv)
        {
            Equipo equipoLocal = torneo.BuscarEquipo(local);
            Equipo equipoVisitante = torneo.BuscarEquipo(visitante);

            if (equipoLocal != null && equipoVisitante != null)
            {
                Partido partido = new Partido(equipoLocal, equipoVisitante, DateTime.Now);

                partido.RegistrarResultado(gl, gv);

                torneo.Partidos.Add(partido);
            }
        }
        public void MostrarTabla()
        {
            torneo.MostrarTabla();
        }
    }
}   
