using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_ControlDeInventario
{
    internal class Producto
    {
        public string Codigo { get; set; }
        public string NombreProducto { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Stock { get; set; }

        public Producto(string _codigo, string _nombreProducto, decimal _precioUnitario, int _stock)
        {
            Codigo = _codigo;
            NombreProducto = _nombreProducto;
            PrecioUnitario = _precioUnitario;
            Stock = _stock;
        }
        public override string ToString()
        {
            return $"{Codigo}|{NombreProducto}|{PrecioUnitario}|{Stock}";
        }
    }
}
