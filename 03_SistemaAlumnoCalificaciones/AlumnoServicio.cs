using System;
using System.Collections.Generic;
using System.IO;

namespace _03_SistemaAlumnoCalificaciones
{
    internal class AlumnoServicio
    {
        private string rutaArchivo = "alumnos.txt";
        private List<Alumno> listaAlumnos = new List<Alumno>();

        public AlumnoServicio() 
        { 
            CargarDatos(); 
        }

        private void CargarDatos()
        {
            if (!File.Exists(rutaArchivo)) return;

            foreach (string linea in File.ReadAllLines(rutaArchivo))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] dato = linea.Split('|');
                listaAlumnos.Add(new Alumno(dato[0], dato[1], dato[2], decimal.Parse(dato[3]), decimal.Parse(dato[4])));
            }
        }

        private void GuardarDatos()
        {
            List<string> lineas = new List<string>();
            foreach (var alumno in listaAlumnos) 
            {
                lineas.Add(alumno.ToString());
            }

            File.WriteAllLines(rutaArchivo, lineas);
        }

        public bool Crear(Alumno nuevo)
        {
            if (listaAlumnos.Exists(a => a.Legajo == nuevo.Legajo)) return false;

            listaAlumnos.Add(nuevo);

            GuardarDatos();
            return true;
        }

        public List<Alumno> ObtenerTodos()
        {
            return listaAlumnos;
        } 

        public Alumno BuscarPorLegajo(string legajo) 
        {
            return listaAlumnos.Find(a => a.Legajo == legajo);
        }

        public void Actualizar()
        { 
            GuardarDatos();
        } 

        public bool Eliminar(string legajo)
        {
            Alumno alumno = BuscarPorLegajo(legajo);

            if (alumno == null) return false;

            listaAlumnos.Remove(alumno);
            GuardarDatos();

            return true;
        }
    }
}
