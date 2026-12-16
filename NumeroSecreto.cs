using System;

public class Program
{
    public static void Main(string[] args)
    {
        Random random = new Random();
        int secreto = random.Next(1, 101);
        int intentos = 0;
        int numero = 0;

        Console.WriteLine("Adivina el número secreto (entre 1 y 100)");

        while (numero != secreto)
        {
            Console.Write("Tu número: ");

            if (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Escribe un número válido.");
                continue;
            }

            intentos++;

            if (numero < secreto)
                Console.WriteLine("El número secreto es MAYOR.");
            else if (numero > secreto)
                Console.WriteLine("El número secreto es MENOR.");
        }

        Console.WriteLine($"¡Correcto! Lo adivinaste en {intentos} intentos.");
    }
}
