using System;
using System.Collections.Generic;
using System.Linq;

namespace ExercisesGenericos
{
    public static class DictionaryExample
    {
        public static void Run()
        {
            Dictionary<int, string> usuarios = new()
            {
                {1, "Ana"},
                {2, "Luis"},
                {3, "María"},
                {4, "Pedro"}
            };

            Console.WriteLine("Recorrido con foreach:");
            foreach (var usuario in usuarios)
                Console.WriteLine($"ID: {usuario.Key} - Nombre: {usuario.Value}");

            Console.WriteLine("\nRecorrido con LINQ (nombre con más de 3 letras):");
            var filtrados = usuarios.Where(u => u.Value.Length > 3);
            foreach (var u in filtrados)
                Console.WriteLine($"ID: {u.Key} - Nombre: {u.Value}");

            Console.WriteLine("Enter para volver al menú.");
            Console.ReadLine();
        }
    }
}
