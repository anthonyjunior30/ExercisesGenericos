using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExercisesGenericos
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Ejercicios: Tipos genéricos y colecciones modernas");
                Console.WriteLine("1) Repositorio genérico");
                Console.WriteLine("2) Método genérico Intercambiar");
                Console.WriteLine("3) Dictionary<int,string> con LINQ");
                Console.WriteLine("4) Contar vocales con Span<char>");
                Console.WriteLine("5) Lista inmutable de productos");
                Console.WriteLine("0) Salir");
                Console.Write("Opción: ");
                var key = Console.ReadLine();
                switch (key)
                {
                    case "1":
                        RepositorioExample.Run();
                        break;
                    case "2":
                        IntercambiarExample.Run();
                        break;
                    case "3":
                        DictionaryExample.Run();
                        break;
                    case "4":
                        SpanVowelsExample.Run();
                        break;
                    case "5":
                        ImmutableProductsExample.Run();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Enter para continuar.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
