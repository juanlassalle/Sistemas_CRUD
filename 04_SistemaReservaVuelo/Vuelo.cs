using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_SistemaReservaVuelo
{
    internal class Vuelo
    {
        public string NumeroVuelo { get; set; }
        public string Destino { get; set; }
        public int AsientosTotales { get; set; }
        public int AsientosOcupados { get; set; }
        public decimal PrecioBase { get; set; }

        // Propiedades calculadas dinámicas
        public int AsientosDisponibles => AsientosTotales - AsientosOcupados;
        public decimal PrecioActual => AsientosDisponibles < 5 ? PrecioBase * 1.15m : PrecioBase;

        public Vuelo(string _numeroVuelo, string _destino, int _asientosTotales, int _asientosOcupados, decimal _precioBase)
        {
            NumeroVuelo = _numeroVuelo;
            Destino = _destino;
            AsientosTotales = _asientosTotales;
            AsientosOcupados = _asientosOcupados;
            PrecioBase = _precioBase;
        }
        public override string ToString()
        {
            return $"{NumeroVuelo}|{Destino}|{AsientosTotales}|{AsientosOcupados}|{PrecioBase}";
        }
    }
}
