using System;

namespace Tiendaescolar
{
    internal class Producto
    {
        private int codigo { get; set; }
        private string nombre { get; set; }
        private double precio { get; set; }
        private int existencia { get; set; }

        // Constructor
        public Producto(int codigo, string nombre, double precio, int existencia)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;
        }

 

     

        public void Vender(int unidades)
        {
            if (unidades <= existencia) 
            {
                Console.WriteLine("La cantidad debe ser mayor que cero.");
            }
            else if (unidades > existencia)
            {
                Console.WriteLine("Venta fallida. No hay suficiente existencia.");
            }
            else
            {
                existencia -= unidades;
                Console.WriteLine("Venta exitosa.");
            }
        }

        public void Reabastecer(int unidades)
        {
            if (unidades <= existencia)
            {
                Console.WriteLine("La cantidad debe ser mayor que cero.");
            }
            else
            {
                existencia += unidades;
                Console.WriteLine("Reabastecimiento exitoso.");
            }
        }


        public void MostrarInfo()
        {
            Console.WriteLine($"Codigo {codigo} Nombre {nombre} precio {precio} Existencia {existencia}");
            return;
        }
    }
}
