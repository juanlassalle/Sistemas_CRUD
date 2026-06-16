using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_SistemaReservaVuelo
{
    internal class Vista
    {
        private VueloServicio servicio = new VueloServicio();

        public Vista()
        {
            Menu();
        }
        public void Menu()
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n===== AEROLÍNEA (CRUD) =====");
                Console.WriteLine("1. Crear Nuevo Vuelo");
                Console.WriteLine("2. Ver Vuelos y Tarifas Dinámicas");
                Console.WriteLine("3. Gestionar Reserva de Asiento");
                Console.WriteLine("4. Cancelar Vuelo Comercial");
                Console.WriteLine("5. Salir");
                Console.Write("Opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: VistaCrear(); break;
                        case 2: VistaListar(); break;
                        case 3: VistaReserva(); break;
                        case 4: VistaEliminar(); break;
                    }
                }
            } while (opcion != 5);
        }

        public void VistaCrear()
        {
            Console.Write("N° Vuelo: "); 
            string numeroVuelo = Console.ReadLine();
            Console.Write("Destino: "); 
            string destino = Console.ReadLine();
            Console.Write("Asientos Totales: "); 
            int asientosTotales = int.Parse(Console.ReadLine());
            Console.Write("Precio Base Pasaje: "); 
            decimal precioBase = decimal.Parse(Console.ReadLine());

            if (servicio.Crear(new Vuelo(numeroVuelo, destino, asientosTotales, 0, precioBase)))
            {
                Console.WriteLine("Vuelo agendado.");
            }
            else 
            {
                Console.WriteLine("Ese número de vuelo ya se encuentra en uso.");
            } 
        }

        public void VistaListar()
        {
            foreach (var vuelo in servicio.ObtenerTodos())
            {
                Console.WriteLine($"Vuelo: {vuelo.NumeroVuelo} -> Destino: {vuelo.Destino} | Disponibles: {vuelo.AsientosDisponibles}/{vuelo.AsientosTotales} | Precio Boleto: ${vuelo.PrecioActual}");
            }
        }

        public void VistaReserva()
        {
            Console.Write("Ingrese N° Vuelo: ");
            string numero = Console.ReadLine();

            Vuelo vuelo = servicio.BuscarPorNumero(numero);
            if (vuelo == null) 
            { 
                Console.WriteLine("Vuelo no encontrado."); 
                return; 
            }

            Console.WriteLine("1. Vender/Reservar Pasaje | 2. Cancelar Pasaje");
            int op = int.Parse(Console.ReadLine());

            if (op == 1)
            {
                if (vuelo.AsientosDisponibles > 0)
                {
                    Console.WriteLine($"¡Reserva exitosa! Valor cobrado: ${vuelo.PrecioActual}");
                    vuelo.AsientosOcupados++;
                }
                else Console.WriteLine("Imposible vender: El avión está lleno.");
            }
            else if (op == 2)
            {
                if (vuelo.AsientosOcupados > 0)
                {
                    vuelo.AsientosOcupados--; 
                    Console.WriteLine("Reserva devuelta.");
                }
                else 
                {
                    Console.WriteLine("No hay pasajes vendidos en este vuelo.");
                } 
            }
            servicio.Actualizar();
        }

        public void VistaEliminar()
        {
            Console.Write("N° Vuelo a remover de la grilla: "); 
            string numero = Console.ReadLine();

            if (servicio.Eliminar(numero))
            {
                Console.WriteLine("Vuelo cancelado.");
            }
            else 
            {
                Console.WriteLine("No encontrado.");
            }
            
        }
    }
}
