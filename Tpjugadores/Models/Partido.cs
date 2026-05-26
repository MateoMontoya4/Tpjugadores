using System;
using System.Collections.Generic;
using System.Text;

namespace Tpjugadores.Models
{
    public class Partido
    {
        public Equipo Local { get; set; }
        public Equipo Visitante { get; set; }

        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }

        public DateTime Fecha { get; set; }

        public Partido(Equipo local, Equipo visitante, DateTime fecha)
        {
            Local = local;
            Visitante = visitante;
            Fecha = fecha;
        }
        public void RegistrarResultado(int golesLocal, int golesVisitante)
        {
            GolesLocal = golesLocal;
            GolesVisitante = golesVisitante;

            if (golesLocal > golesVisitante)
                Local.Puntos += 3;
            else if (golesVisitante > golesLocal)
                Visitante.Puntos += 3;
            else
            {
                Local.Puntos += 1;
                Visitante.Puntos += 1;
            }
        }
    }  
}
