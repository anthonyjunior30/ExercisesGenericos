using System;

namespace ExercisesGenericos
{
    public static class Utils
    {
        public static void Intercambiar<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }

    public static class IntercambiarExample
    {
        public static void Run()
        {
            int x = 10, y = 20;
            Console.WriteLine($"Antes: x = {x}, y = {y}");
            Utils.Intercambiar(ref x, ref y);
            Console.WriteLine($"Después: x = {x}, y = {y}");
            string s1 = "Hola", s2 = "Mundo";
            Console.WriteLine($"\nAntes: s1 = {s1}, s2 = {s2}");
            Utils.Intercambiar(ref s1, ref s2);
            Console.WriteLine($"Después: s1 = {s1}, s2 = {s2}");
            Console.WriteLine("Enter para volver al menú.");
            Console.ReadLine();
        }
    }
}
