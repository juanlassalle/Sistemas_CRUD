using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_RegistroGimnasio
{
    internal class Vista
    {
        private SocioServicio servicio = new SocioServicio();

        public Vista()
        {
            Menu();
        }
        public void VistaCrear()
        {
            Console.Write("N° Socio: "); int num = int.Parse(Console.ReadLine());
            Console.Write("Nombre Completo: "); string nom = Console.ReadLine();
            Console.Write("Pases Iniciales: "); int pases = int.Parse(Console.ReadLine());

            if (servicio.Crear(new Socio(num, nom, pases))) Console.WriteLine("Socio creado.");
            else Console.WriteLine("El número de socio ya existe.");
        }
        public void Menu()
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n===== PANEL GIMNASIO =====");
                Console.WriteLine("1. Registrar Socio");
                Console.WriteLine("2. Listar Socios");
                Console.WriteLine("3. Registrar Ingreso (Descontar Pase) u Recargar");
                Console.WriteLine("4. Eliminar Socio");
                Console.WriteLine("5. Salir");
                Console.Write("Opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: VistaCrear(); break;
                        case 2: VistaListar(); break;
                        case 3: VistaOperacionesPase(); break;
                        case 4: VistaEliminar(); break;
                    }
                }
            } while (opcion != 5);
        }
        public void VistaListar()
        {
            foreach (var socio in servicio.ObtenerTodos())
            {
                Console.WriteLine($"N° {socio.NumeroSocio} - {socio.NombreCompleto} | Pases Libres: {socio.DiasDisponibles}");
            }
                
        }
        public void VistaOperacionesPase()
        {
            Console.Write("Ingrese N° Socio: "); 
            int numero = int.Parse(Console.ReadLine());

            Socio socio = servicio.BuscarPorNumero(numero);
            if (socio == null) 
            { 
                Console.WriteLine("Socio no encontrado."); 
                return; 
            }

            Console.WriteLine("1. Registrar Ingreso (-1 Pase) | 2. Recargar Pases");
            int subOp = int.Parse(Console.ReadLine());

            if (subOp == 1)
            {
                if (socio.DiasDisponibles > 0)
                {
                    socio.DiasDisponibles--; Console.WriteLine("¡Acceso Permitido!");
                }
                else
                {
                    Console.WriteLine("Acceso Denegado: No le quedan pases.");
                }
            }
            else if (subOp == 2)
            {
                Console.Write("Cantidad a recargar: ");
                socio.DiasDisponibles += int.Parse(Console.ReadLine());
                Console.WriteLine("Recarga exitosa.");
            }

            servicio.Actualizar();
        }
        public void VistaEliminar()
        {
            Console.Write("N° Socio a eliminar: "); int num = int.Parse(Console.ReadLine());
            if (servicio.Eliminar(num))
            {
                Console.WriteLine("Eliminado.");
            }
            else
            {
                Console.WriteLine("No encontrado.");
            }
        }
    }
}
