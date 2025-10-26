using System;
using System.Collections.Generic;

namespace ExercisesGenericos
{
    public class Repositorio<T>
    {
        private readonly List<T> elementos = new();

        public void Agregar(T item) => elementos.Add(item);
        public void Eliminar(T item) => elementos.Remove(item);
        public IEnumerable<T> Listar() => elementos;
    }

    public static class RepositorioExample
    {
        public static void Run()
        {
            var repo = new Repositorio<string>();
            repo.Agregar("Manzana");
            repo.Agregar("Pera");
            repo.Agregar("Banana");
            repo.Eliminar("Pera");
            Console.WriteLine("Elementos en el repositorio:");
            foreach (var item in repo.Listar())
                Console.WriteLine(item);
            Console.WriteLine("Enter para volver al menú.");
            Console.ReadLine();
        }
    }
}
