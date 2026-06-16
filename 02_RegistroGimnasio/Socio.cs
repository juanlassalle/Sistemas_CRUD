using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_RegistroGimnasio
{
    internal class Socio
    {
        public int NumeroSocio { get; set; }
        public string NombreCompleto { get; set; }
        public int DiasDisponibles { get; set; }

        public Socio(int _numeroSocio, string _nombreCompleto, int _diasDisponibles)
        {
            NumeroSocio = _numeroSocio;
            NombreCompleto = _nombreCompleto;
            DiasDisponibles = _diasDisponibles;
        }

        public override string ToString()
        {
            return $"{NumeroSocio} | {NombreCompleto} | {DiasDisponibles}";
        }
    }
}
