using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_RegistroGimnasio
{
    internal class SocioServicio
    {
        private string rutaArchivo = "socios.txt";
        private List<Socio> listaSocios = new List<Socio>();

        public SocioServicio()
        {
            CargarDatos();
        }
        private void CargarDatos()
        {
            if (!File.Exists(rutaArchivo)) return;

            foreach (string linea in File.ReadAllLines(rutaArchivo))
            {
                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }
                string[] dato = linea.Split('|');
                listaSocios.Add(new Socio(int.Parse(dato[0]), dato[1],int.Parse(dato[2])));
            }
        }
        private void GuardarDatos()
        {
            List<string> lineas = new List<string>();
            foreach (var socio in listaSocios)
            {
                lineas.Add(socio.ToString());
            }
            File.WriteAllLines(rutaArchivo, lineas);
        }
        public bool Crear(Socio nuevo)
        {
            if (listaSocios.Exists(s => s.NumeroSocio == nuevo.NumeroSocio)) return false;

            listaSocios.Add(nuevo);

            GuardarDatos();

            return true;
        }
        public List<Socio> ObtenerTodos()
        {
            return listaSocios;
        }
        public Socio BuscarPorNumero(int numero)
        {
            return listaSocios.Find(s => s.NumeroSocio == numero);
        }
        public void Actualizar()
        {
            GuardarDatos();
        }
        public bool Eliminar(int numero)
        {
            Socio socio = BuscarPorNumero(numero);

            if (socio == null) return false;

            listaSocios.Remove(socio);

            GuardarDatos();

            return true;
        }
    }
}
