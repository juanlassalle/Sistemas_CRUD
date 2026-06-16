using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_EstacionamientoTarifado
{
    internal class TicketServicio
    {
        private string rutaArchivo = "cochera.txt";
        private List<TicketEstacionamiento> listaTickets = new List<TicketEstacionamiento>();

        public TicketServicio() 
        { 
            CargarDatos(); 
        }

        private void CargarDatos()
        {
            if (!File.Exists(rutaArchivo)) return;

            foreach (string linea in File.ReadAllLines(rutaArchivo))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] d = linea.Split('|');
                listaTickets.Add(new TicketEstacionamiento(d[0], DateTime.Parse(d[1]), decimal.Parse(d[2])));
            }
        }

        private void GuardarDatos()
        {
            List<string> lineas = new List<string>();

            foreach (var ticket in listaTickets) 
            {
                lineas.Add(ticket.ToString());
            } 
            File.WriteAllLines(rutaArchivo, lineas);
        }

        public bool RegistrarEntrada(TicketEstacionamiento nuevo)
        {
            if (listaTickets.Exists(t => t.Patente == nuevo.Patente)) return false; // El auto ya está adentro
            listaTickets.Add(nuevo);

            GuardarDatos();

            return true;
        }

        public List<TicketEstacionamiento> ObtenerCocheraActiva() 
        { 
            return listaTickets;
        }

        public TicketEstacionamiento BuscarPorPatente(string patente) 
        { 
            return listaTickets.Find(t => t.Patente == patente.ToUpper());
        }

        // El Delete del CRUD aquí funciona como la liquidación de salida del auto
        public bool RegistrarSalida(string patente, out decimal totalCobrado, out double minutos)
        {
            totalCobrado = 0;
            minutos = 0;
            TicketEstacionamiento ticket = BuscarPorPatente(patente);

            if (ticket == null) return false;

            // Cálculo temporal
            TimeSpan diferencia = DateTime.Now - ticket.HoraIngreso;

            minutos = Math.Ceiling(diferencia.TotalMinutes);

            if (minutos <= 0) 
            {
                minutos = 1; // Margen base mínimo de 1 minuto
            } 

            totalCobrado = (decimal)minutos * ticket.TarifaPorMinuto;

            listaTickets.Remove(ticket);

            GuardarDatos();
            return true;
        }
    }
}
