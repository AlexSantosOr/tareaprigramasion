using System;
using System.Collections.Generic; // For List<T>
using j.scr.application; // For ConsultarProductosUseCase and CrearProductosUseCase
using j.scr.core.entities; // For Articulo
using j.scr.core.usecases; // For IConsultarProductos and ICrearProductos

namespace j
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Generando y mostrando 25 artículos aleatorios:");
            Console.WriteLine("---------------------------------------------");

            // Instantiate the concrete implementation of the use case for consulting products
            IConsultarProductos consultarProductos = new ConsultarProductosUseCase();

            // Execute the use case to get the list of articles
            List<Articulo> articulos = consultarProductos.Ejecutar();

            // Display the articles
            foreach (var articulo in articulos)
            {
                Console.WriteLine($"Nombre: {articulo.Nombre}, Precio: {articulo.Precio:C}, SKU: {articulo.SKU}, Stock: {articulo.Stock}, Marca: {articulo.Marca}");
            }

            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("\nAdicionando 5 nuevos artículos:");
            Console.WriteLine("---------------------------------------------");

            // Instantiate the concrete implementation of the use case for creating products
            ICrearProductos crearProductos = new CrearProductosUseCase();

            // Define 5 new articles
            List<Articulo> nuevosArticulos = new List<Articulo>
            {
                new Articulo { Nombre = "Monitor Curvo", Precio = 499.99m, SKU = "MONC01", Stock = 15, Marca = "Samsung" },
                new Articulo { Nombre = "Tarjeta Gráfica RTX 4080", Precio = 1199.99m, SKU = "GPU4080", Stock = 5, Marca = "Nvidia" },
                new Articulo { Nombre = "Webcam HD", Precio = 69.99m, SKU = "WEBC02", Stock = 30, Marca = "Logitech" },
                new Articulo { Nombre = "Silla Gamer Ergonómica", Precio = 249.00m, SKU = "GAMEC01", Stock = 10, Marca = "DXRacer" },
                new Articulo { Nombre = "Adaptador USB-C a HDMI", Precio = 19.50m, SKU = "USBC2H", Stock = 100, Marca = "Anker" }
            };

            // Create each new article using the use case
            foreach (var nuevoArticulo in nuevosArticulos)
            {
                crearProductos.Crear(nuevoArticulo);
            }

            Console.WriteLine("\nTodos los nuevos artículos han sido procesados.");
            Console.WriteLine("Presiona cualquier tecla para salir.");
            Console.ReadKey();
        }
    }
}
