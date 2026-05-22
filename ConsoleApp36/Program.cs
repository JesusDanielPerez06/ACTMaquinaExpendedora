using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaExpendedora
{
    internal class Program
    {
        internal class Producto
        { 
            private string nombre;
            private double precio;
            private int inventario;

            public Producto(string nombre, double precio, int inventario)
            {
                this.nombre = nombre;
                this.precio = precio;
                this.inventario = inventario;
            }

            public string MostrarProducto()
            {
                return nombre + " | Precio: $" + precio + " | Existencia: " + inventario;
            }

            public string Comprar(int cantidad)
            {
                if (cantidad <= inventario)
                {
                    double total = cantidad * precio;
                    inventario = inventario - cantidad;
                    return "Compra realizada \n Total a pagar: $" + total;
                }
                else
                {
                    return "Insuficientes piezas disponibles.";
                }
            }

            public void Abastecer(int cantidad)
            { 
                inventario = inventario + cantidad;
            }
        }

        static void Main(string[] args)
        {
            Producto producto1 = new Producto("Coca Cola", 20, 10);
            Producto producto2 = new Producto("Sabritas", 18, 8);
            Producto producto3 = new Producto("Chocolate", 15, 5);
            Producto producto4 = new Producto("Agua", 12, 20);

            int opcion = 0;

            while (opcion != 3)
            {
                Console.WriteLine("\n====== MAQUINA EXPENDEDORA ======");
                Console.WriteLine("1. Ver productos");
                Console.WriteLine("2. Comprar producto");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opcion: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                if (opcion == 1)
                {
                    Console.WriteLine("\n Productos Disponibles ");
                    Console.WriteLine("1. " + producto1.MostrarProducto());
                    Console.WriteLine("2. " + producto2.MostrarProducto());
                    Console.WriteLine("3. " + producto3.MostrarProducto());
                    Console.WriteLine("4. " + producto4.MostrarProducto());
                }

                else if (opcion == 2)
                {
                    int productoSeleccionado;
                    int cantidad;

                    Console.WriteLine("\nSeleccione producto:");
                    Console.WriteLine("1. Coca Cola");
                    Console.WriteLine("2. Sabritas");
                    Console.WriteLine("3. Chocolate");
                    Console.WriteLine("4. Agua");

                    productoSeleccionado = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Cantidad a comprar: ");
                    cantidad = Convert.ToInt32(Console.ReadLine());

                    if (productoSeleccionado == 1)
                    {
                        Console.WriteLine(producto1.Comprar(cantidad));
                    }

                    else if (productoSeleccionado == 2)
                    {
                        Console.WriteLine(producto2.Comprar(cantidad));
                    }

                    else if (productoSeleccionado == 3)
                    {
                        Console.WriteLine(producto3.Comprar(cantidad));
                    }

                    else if (productoSeleccionado == 4)
                    {
                        Console.WriteLine(producto4.Comprar(cantidad));
                    }

                    else
                    {
                        Console.WriteLine("Opcion no valida.");

                    }
                }

                else if (opcion == 3)
                {
                    Console.WriteLine("Saliendo del sistema...");
                }

                else
                {
                    Console.WriteLine("Opcion invalida.");
                }

            }
            Console.ReadKey();
        }
    }
}

