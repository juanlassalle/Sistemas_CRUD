using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_SistemaReservaVuelo
{
    internal class VueloServicio
    {
        private string rutaArchivo = "vuelos.txt";
        private List<Vuelo> listaVuelos = new List<Vuelo>();

        public VueloServicio() 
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

                listaVuelos.Add(new Vuelo(dato[0], dato[1], int.Parse(dato[2]), int.Parse(dato[3]), decimal.Parse(dato[4])));
            }
        }

        private void GuardarDatos()
        {
            List<string> lineas = new List<string>();

            foreach (var vuelo in listaVuelos) 
            {
                lineas.Add(vuelo.ToString());
            } 

            File.WriteAllLines(rutaArchivo, lineas);
        }

        public bool Crear(Vuelo nuevo)
        {
            if (listaVuelos.Exists(v => v.NumeroVuelo == nuevo.NumeroVuelo)) return false;

            listaVuelos.Add(nuevo);

            GuardarDatos();

            return true;
        }

        public List<Vuelo> ObtenerTodos() 
        { 
            return listaVuelos;
        }

        public Vuelo BuscarPorNumero(string numero) 
        { 
            return listaVuelos.Find(v => v.NumeroVuelo == numero);
        }

        public void Actualizar()
        {
            GuardarDatos();
        }
        public bool Eliminar(string numero)
        {
            Vuelo vuelo = BuscarPorNumero(numero);

            if (vuelo == null) return false;

            listaVuelos.Remove(vuelo);

            GuardarDatos();

            return true;
        }
    }
}
