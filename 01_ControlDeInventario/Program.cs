using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_ControlDeInventario
{
    internal class Program
    {
        //Instanciamos el servicio que manejará el CRUD internamente
        private static ProductoServicio servicio = new ProductoServicio();
        static void Main(string[] args)
        {
            MenuPrincipal();
        }
        public static void MenuPrincipal()
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n===== INVENTARIO (Arquitectura de Servicios) =====");
                Console.WriteLine("1. Crear Producto");
                Console.WriteLine("2. Listar Productos");
                Console.WriteLine("3. Actualizar Producto");
                Console.WriteLine("4. Eliminar Producto");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: VistaCrear(); break;
                        case 2: VistaListar(); break;
                        case 3: VistaActualizar(); break;
                        case 4: VistaEliminar(); break;
                    }
                }
            } while (opcion != 5);
        }
        public static void VistaCrear()
        {
            Console.WriteLine("\n--- NUEVO PRODUCTO ---");
            Console.Write("Código: ");
            string codigo = Console.ReadLine();
            Console.Write("Nombre: "); 
            string nombreProducto = Console.ReadLine();
            Console.Write("Precio: "); 
            decimal precioUnitario = decimal.Parse(Console.ReadLine());
            Console.Write("Stock: "); 
            int stock = int.Parse(Console.ReadLine());

            Producto nuevo = new Producto(codigo, nombreProducto, precioUnitario, stock);

            // Le enviamos el objeto al servicio y él decide qué hacer
            if (servicio.Crear(nuevo))
            {

                Console.WriteLine("¡Producto guardado exitosamente!");
            }
            else
            {
                Console.WriteLine("Error: El código ya se encuentra duplicado.");
            }
                
        }
        public static void VistaListar()
        {
            Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
            var productos = servicio.ObtenerTodos();

            if (productos.Count == 0) 
            { 
                Console.WriteLine("No hay registros."); 
                return; 
            }

            foreach (var p in productos)
            {
                Console.WriteLine($"[{p.Codigo}] {p.NombreProducto} - Stock: {p.Stock}");
            }       
        }
        public static void VistaActualizar()
        {
            Console.WriteLine("\n--- MODIFICAR PRODUCTO ---");
            Console.Write("Ingrese código: "); string codigo = Console.ReadLine();

            Producto prod = servicio.BuscarPorCodigo(codigo);
            if (prod == null) { Console.WriteLine("No encontrado."); return; }

            Console.Write($"Nuevo Nombre ({prod.NombreProducto}): ");
            string nom = Console.ReadLine();

            if (!string.IsNullOrEmpty(nom))
            {
                prod.NombreProducto = nom;
            }
            // Le avisamos al servicio que guarde las modificaciones efectuadas
            servicio.Actualizar();
            Console.WriteLine("¡Modificado!");
        }
        public static void VistaEliminar()
        {
            Console.WriteLine("\n--- ELIMINAR PRODUCTO ---");
            Console.Write("Ingrese código: "); string codigo = Console.ReadLine();

            if (servicio.Eliminar(codigo))
            {
                Console.WriteLine("¡Eliminado del archivo!");
            }
            else
            {
                Console.WriteLine("No se encontró el producto.");
            }       
        }
    }
}
