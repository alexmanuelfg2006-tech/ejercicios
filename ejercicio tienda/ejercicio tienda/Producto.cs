using System;
using System.Collections.Generic;
using System.Text;

namespace ejercicio_tienda
{
    internal class Producto
    {
        public string Nombre { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int CantidadEnStock { get; set; }

        public Producto(string nombre, decimal precioUnitario, int cantidadEnStock)
        {

            Nombre = nombre;
            PrecioUnitario = precioUnitario;
            CantidadEnStock = cantidadEnStock;
        }

        public decimal CalcularValorTotalEnStock()
        {
            return PrecioUnitario * CantidadEnStock;
        }

    }
}
