using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana2Paradigmas.modelo
{
    internal class Producto
    {
        public string nombre { get; set; }
        public double precio { get; set; }
        public string codigo { get; set; }
        public double stock { get; set; }

        public Producto(string codigo, string nombre, double precio, double stock)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.precio = precio;
            this.stock = stock;
        }

    }
}
