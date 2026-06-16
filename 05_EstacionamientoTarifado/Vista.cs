using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_EstacionamientoTarifado
{
    internal class Vista
    {
        private TicketServicio servicio = new TicketServicio();

        public Vista()
        {
            Menu();
        }
        public void Menu()
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n===== PARKING CONTROL (CRUD) =====");
                Console.WriteLine("1. Registrar Entrada de Vehículo (Create)");
                Console.WriteLine("2. Listar Vehículos en Cochera (Read)");
                Console.WriteLine("3. Registrar Salida y Liquidar Ticket (Delete/Calculo)");
                Console.WriteLine("4. Salir");
                Console.Write("Opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: VistaEntrada(); break;
                        case 2: VistaListar(); break;
                        case 3: VistaSalida(); break;
                    }
                }
            } while (opcion != 4);
        }

        public void VistaEntrada()
        {
            Console.Write("Patente: "); 
            string patente = Console.ReadLine();
            Console.Write("Precio tarifa por minuto: $"); 
            decimal tarifa = decimal.Parse(Console.ReadLine());

            // Capturamos el tiempo real de este instante
            DateTime horaIngreso = DateTime.Now;

            if (servicio.RegistrarEntrada(new TicketEstacionamiento(patente, horaIngreso, tarifa)))
            {
                Console.WriteLine($"Vehículo ingresado de manera correcta a las: {horaIngreso.ToLongTimeString()}");
            }
            else
            {
                Console.WriteLine("Error: Ese vehículo ya se encuentra registrado dentro de la cochera.");
            }
               
        }

        public void VistaListar()
        {
            Console.WriteLine("\n--- COCHES ESTACIONADOS ---");

            var activos = servicio.ObtenerCocheraActiva();

            if (activos.Count == 0) 
            { 
                Console.WriteLine("Cochera vacía."); 
                return; 
            }

            foreach (var ticket in activos)
            {
                Console.WriteLine($"Patente: [{ticket.Patente}] - Ingresó a las: {ticket.HoraIngreso.ToLongTimeString()} (Tarifa: ${ticket.TarifaPorMinuto}/min)");
            }
                
        }

        public void VistaSalida()
        {
            Console.Write("Ingrese Patente a retirar: ");
            string patente = Console.ReadLine();

            if (servicio.RegistrarSalida(patente, out decimal total, out double minutos))
            {
                Console.WriteLine("\n=====================================");
                Console.WriteLine($"Vehículo [{patente.ToUpper()}] RETIRADO.");
                Console.WriteLine($"Tiempo en cochera: {minutos} minutos.");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"TOTAL NETO A COBRAR: ${total}");
                Console.ResetColor();
                Console.WriteLine("=====================================");
            }
            else
            {
                Console.WriteLine("No se encontró ningún coche con esa patente.");
            }
        }
    }
}
