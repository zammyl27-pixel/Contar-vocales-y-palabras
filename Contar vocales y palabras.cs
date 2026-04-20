using System;

class Program2
{
    static void Main()
    {
        Console.WriteLine("Ingrese texto (terminar con $):");
        int vocales = 0, palabras = 0;
        bool enPalabra = false;
        char anterior = ' ';

        while (true)
        {
            char c = (char)Console.Read(); // Leer carácter por carácter

            if (c == '$') break;

            // Contar vocales (mayúsculas y minúsculas)
            if ("aeiouAEIOU".IndexOf(c) != -1)
            {
                vocales++;
            }

            // Contar palabras (espacio o punto = nueva palabra)
            if ((c == ' ' || c == '.') && anterior != ' ' && anterior != '.')
            {
                palabras++;
                enPalabra = false;
            }
            else if (c != ' ' && c != '.')
            {
                enPalabra = true;
            }

            anterior = c;
        }

        Console.WriteLine($"\nNúmero de vocales: {vocales}");
        Console.WriteLine($"Número de palabras: {palabras}");
    }
}