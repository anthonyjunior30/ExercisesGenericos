using System;

namespace ExercisesGenericos
{
    public static class SpanVowelsExample
    {
        public static int ContarVocales(ReadOnlySpan<char> texto)
        {
            int contador = 0;
            foreach (char c in texto)
            {
                if ("aeiouAEIOU".IndexOf(c) >= 0) contador++;
            }
            return contador;
        }

        public static void Run()
        {
            Console.Write("Ingrese una frase: ");
            string? frase = Console.ReadLine() ?? string.Empty;
            int total = ContarVocales(frase.AsSpan());
            Console.WriteLine($"La frase \"{frase}\" contiene {total} vocales.");
            Console.WriteLine("Enter para volver al menú.");
            Console.ReadLine();
        }
    }
}
