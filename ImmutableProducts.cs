using System;
using System.Collections.Immutable;

namespace ExercisesGenericos
{
    public record Producto(int Id, string Nombre, decimal Precio);

    public static class ImmutableProductsExample
    {
        public static void Run()
        {
            var productos = ImmutableList.Create(
                new Producto(1, "Mouse", 500m),
                new Producto(2, "Teclado", 800m)
            );

            Console.WriteLine("Lista original:");
            foreach (var p in productos)
                Console.WriteLine($"{p.Id} - {p.Nombre} - {p.Precio:C}");

            var nuevaLista = productos.Add(new Producto(3, "Monitor", 15000m));

            Console.WriteLine("\nNueva lista (inmutable):");
            foreach (var p in nuevaLista)
                Console.WriteLine($"{p.Id} - {p.Nombre} - {p.Precio:C}");

            Console.WriteLine("\nLa lista original sigue igual:");
            foreach (var p in productos)
                Console.WriteLine($"{p.Id} - {p.Nombre} - {p.Precio:C}");

            Console.WriteLine("Enter para volver al menú.");
            Console.ReadLine();
        }
    }
}
