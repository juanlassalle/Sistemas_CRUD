using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_SistemaAlumnoCalificaciones
{
    internal class Vista
    {
        private AlumnoServicio servicio = new AlumnoServicio();

        public Vista()
        {
            Menu();
        }
        public void Menu()
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n===== CRUD ALUMNOS =====");
                Console.WriteLine("1. Registrar Alumno (Create)");
                Console.WriteLine("2. Listar Alumnos (Read)");
                Console.WriteLine("3. Modificar Notas (Update)");
                Console.WriteLine("4. Dar de Baja (Delete)");
                Console.WriteLine("5. Salir");
                Console.Write("Opción: ");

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

        public void VistaCrear()
        {
            Console.Write("Legajo: "); 
            string legajo = Console.ReadLine();
            Console.Write("Nombre: "); 
            string nombre = Console.ReadLine();
            Console.Write("Apellido: "); 
            string apellido = Console.ReadLine();
            Console.Write("Nota 1: "); 
            decimal nota1 = decimal.Parse(Console.ReadLine());
            Console.Write("Nota 2: "); 
            decimal nota2 = decimal.Parse(Console.ReadLine());

            if (servicio.Crear(new Alumno(legajo, nombre, apellido, nota1, nota2)))
            {
                Console.WriteLine("Alumno registrado.");
            } 
            else
            {
                Console.WriteLine("Error: El legajo ya existe.");
            }
                
        }

        public void VistaListar()
        {
            Console.WriteLine("\n--- LISTA ---");
            foreach (var alumno in servicio.ObtenerTodos()) 
            {
                Console.WriteLine($"[{alumno.Legajo}] {alumno.ApyNom} - Promedio: {alumno.Promedio} [{alumno.Estado}]");
            }
                
        }

        public void VistaActualizar()
        {
            Console.Write("Legajo del alumno: "); 
            string legajo = Console.ReadLine();

            Alumno alumno = servicio.BuscarPorLegajo(legajo);

            if (alumno == null) 
            { 
                Console.WriteLine("No encontrado."); 
                return; 
            }

            Console.Write($"Nueva Nota 1 ({alumno.Nota1}): "); 
            alumno.Nota1 = decimal.Parse(Console.ReadLine());
            Console.Write($"Nueva Nota 2 ({alumno.Nota2}): "); 
            alumno.Nota2 = decimal.Parse(Console.ReadLine());

            servicio.Actualizar();
            Console.WriteLine("Notas actualizadas.");
        }

        public void VistaEliminar()
        {
            Console.Write("Legajo a eliminar: "); 
            string legajo = Console.ReadLine();
            if (servicio.Eliminar(legajo))
            {
                Console.WriteLine("Baja exitosa.");
            }
            else
            {
                Console.WriteLine("No encontrado.");
            }
        }
    }
}
