using System;

namespace Tiendaescolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("TIENDA ESCOLAR\n");

            Console.WriteLine("PRIMER PRODUCTO:");

            Console.WriteLine("Ingrese el código:");
            int codigo = int.Parse(Console.ReadLine());

            if (codigo <= 0  || codigo == null)
            {
                Console.WriteLine("El código debe ser mayor que cero.");
                Console.WriteLine("El código no puede estar vacio.");
                return;
            }

            Console.WriteLine("Ingrese el nombre:");
            string nombre = Console.ReadLine();

            if (nombre == "")
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            Console.WriteLine("Ingrese el precio:");
            double precio = double.Parse(Console.ReadLine());

            if (precio <= 0)
            {
                Console.WriteLine("El precio debe ser mayor que cero.");
                return;
            }

            Console.WriteLine("Ingrese la existencia:");
            int existencia = int.Parse(Console.ReadLine());

            if (existencia <= 0)
            {
                Console.WriteLine("La existencia no puede ser negativa. ni nula");
                return;
            }

            Producto producto1 = new Producto(codigo, nombre, precio, existencia);


            Console.WriteLine("\nSEGUNDO PRODUCTO:");

            Console.WriteLine("Ingrese el código:");
            codigo = int.Parse(Console.ReadLine());

            if (codigo <= 0)
            {
                Console.WriteLine("El código debe ser mayor que cero.");
                return;
            }

            Console.WriteLine("Ingrese el nombre:");
            nombre = Console.ReadLine();

            if (nombre == "")
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            Console.WriteLine("Ingrese el precio:");
            precio = double.Parse(Console.ReadLine());

            if (precio <= 0)
            {
                Console.WriteLine("El precio debe ser mayor que cero.");
                return;
            }

            Console.WriteLine("Ingrese la existencia:");
            existencia = int.Parse(Console.ReadLine());

            if (existencia <= 0)
            {
                Console.WriteLine("La existencia no puede ser negativa. ni nulo");
                return;
            }

            Producto producto2 = new Producto(codigo, nombre, precio, existencia);


            Console.WriteLine("\nTERCER PRODUCTO:");

            Console.WriteLine("Ingrese el código:");
            codigo = int.Parse(Console.ReadLine());

            if (codigo <= 0)
            {
                Console.WriteLine("El código debe ser mayor que cero.");
                return;
            }

            Console.WriteLine("Ingrese el nombre:");
            nombre = Console.ReadLine();

            if (nombre == "")
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            Console.WriteLine("Ingrese el precio:");
            precio = double.Parse(Console.ReadLine());

            if (precio <= 0)
            {
                Console.WriteLine("El precio debe ser mayor que cero.");
                return;
            }

            Console.WriteLine("Ingrese la existencia:");
            existencia = int.Parse(Console.ReadLine());

            if (existencia <= 0)
            {
                Console.WriteLine("La existencia no puede ser negativa. ni nulo");
                return;
            }

            Producto producto3 = new Producto(codigo, nombre, precio, existencia);



            producto1.MostrarInfo();
            producto2.MostrarInfo();
            producto3.MostrarInfo();


            Console.WriteLine("\nPRUEBAS:");

            producto1.Vender(5);
            producto2.Reabastecer(10); 
            producto3.Vender(10000);

            producto1.MostrarInfo();
            producto2.MostrarInfo();
            producto3.MostrarInfo();



            Console.ReadKey();
        }
    }
}