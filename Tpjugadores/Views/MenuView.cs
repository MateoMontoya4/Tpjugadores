using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tpjugadores.Controllers;
using Tpjugadores.Models;

namespace Tpjugadores.Views
{
    public class MenuView
    {
        private TorneoController controller;
        public MenuView()
        {
            controller = new TorneoController();
        }
        public void MostrarMenu()
        {
            int opcion;
            
        do
            {
                Console.WriteLine("\n=== SISTEMA DE TORNEO ===");
                Console.WriteLine("1. Crear equipo");
                Console.WriteLine("2. Agregar jugador");
                Console.WriteLine("3. Registrar partido");
                Console.WriteLine("4. Mostrar tabla");
                Console.WriteLine("0. Salir");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del equipo: ");
                        string nombreEquipo = Console.ReadLine();
                        controller.CrearEquipo(nombreEquipo);
                        break;
                    case 2:
                        Console.Write("Equipo: ");
                        string equipo = Console.ReadLine();
                        Console.Write("Nombre jugador: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Edad: ");
                        int edad = int.Parse(Console.ReadLine());
                        Console.Write("Posición: ");
                        string posicion = Console.ReadLine();
                        Console.Write("Número: ");
                        int numero = int.Parse(Console.ReadLine());
                        Jugador jugador = new Jugador(nombre, edad,
                        posicion, numero);
                        controller.AgregarJugador(equipo, jugador);
                        break;
                    case 3:
                        Console.Write("Equipo local: ");
                        string local = Console.ReadLine();
                        Console.Write("Equipo visitante: ");
                        string visitante = Console.ReadLine();
                        Console.Write("Goles local: ");
                        int gl = int.Parse(Console.ReadLine());
                        
                Console.Write("Goles visitante: ");
                        int gv = int.Parse(Console.ReadLine());
                        controller.RegistrarPartido(local, visitante, gl,
                        gv);
                        break;
                    case 4:
                        controller.MostrarTabla();
                        break;
                }
            } while (opcion != 0);
        }
    }

}
