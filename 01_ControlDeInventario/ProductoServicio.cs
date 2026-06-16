using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_ControlDeInventario
{
    internal class ProductoServicio
    {
        private string rutaArchivo = "productos.txt";
        private List<Producto> listaProductos = new List<Producto>();

        public ProductoServicio()
        {
            CargarDatosDesdeArchivo();
        }
        private void CargarDatosDesdeArchivo()
        {
            if (!File.Exists(rutaArchivo)) return;
            string[] lineas = File.ReadAllLines(rutaArchivo);
            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                string[] datos = linea.Split('|');
                listaProductos.Add(new Producto(datos[0], datos[1], decimal.Parse(datos[2]), int.Parse(datos[3])));
            }
        }
        private void GuardarDatosEnArchivo()
        {
            List<string> lineas = new List<string>();
            foreach (var producto in listaProductos) lineas.Add(producto.ToString());
            File.WriteAllLines(rutaArchivo, lineas);
        }

        // --- MÉTODOS DEL CRUD ---
        public bool Crear(Producto nuevoProducto)
        {
            // Validación: verificar si ya existe el código
            if (listaProductos.Exists(p => p.Codigo == nuevoProducto.Codigo)) return false;

            listaProductos.Add(nuevoProducto);
            GuardarDatosEnArchivo();
            return true;
        }
        public List<Producto> ObtenerTodos()
        {
            return listaProductos;
        }
        public Producto BuscarPorCodigo(string codigo)
        {
            return listaProductos.Find(p => p.Codigo == codigo);
        }
        public void Actualizar()
        {
            // Al modificar el objeto que se obtuvo por referencia, 
            // solo hace falta impactar los cambios en el archivo de texto
            GuardarDatosEnArchivo();
        }
        public bool Eliminar(string codigo)
        {
            Producto prod = BuscarPorCodigo(codigo);
            if (prod == null) return false;

            listaProductos.Remove(prod);
            GuardarDatosEnArchivo();
            return true;
        }
    }
}
