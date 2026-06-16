using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_EstacionamientoTarifado
{
    internal class TicketEstacionamiento
    {
        public string Patente { get; set; }
        public DateTime HoraIngreso { get; set; }
        public decimal TarifaPorMinuto { get; set; }

        public TicketEstacionamiento(string _patente, DateTime _horaIngreso, decimal _tarifaPorMinuto)
        {
            Patente = _patente.ToUpper();
            HoraIngreso = _horaIngreso;
            TarifaPorMinuto = _tarifaPorMinuto;
        }
        public override string ToString()
        {
            return $"{Patente}|{HoraIngreso:yyyy-MM-dd HH:mm:ss}|{TarifaPorMinuto}";
        }
    }
}
