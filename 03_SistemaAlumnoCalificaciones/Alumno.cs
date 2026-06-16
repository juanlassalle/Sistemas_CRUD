using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_SistemaAlumnoCalificaciones
{
    internal class Alumno
    {
        public string Legajo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public decimal Nota1 { get; set; }
        public decimal Nota2 { get; set; }

        // Propiedades calculadas
        public string ApyNom => $"{Apellido}, {Nombre}";
        public decimal Promedio => (Nota1 + Nota2) / 2;
        public string Estado => Promedio >= 6 ? "APROBADO" : "DESAPROBADO";

        public Alumno(string _legajo, string _nombre, string _apellido, decimal _nota1, decimal _nota2)
        {
            Legajo = _legajo;
            Nombre = _nombre;
            Apellido = _apellido;
            Nota1 = _nota1;
            Nota2 = _nota2;
        }
        public override string ToString()
        {
            return $"{Legajo}|{Nombre}|{Apellido}|{Nota1}|{Nota2}";
        }
    }
}
