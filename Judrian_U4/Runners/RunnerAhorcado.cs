using System;
using Judrian_U4.Handlers;

namespace Judrian_U4.Runners
{
    public class RunnerAhorcado
    {
        public RunnerAhorcado()
        {
            Console.WriteLine("=== JUEGO DEL AHORCADO ===\n");

            string palabra_a_adivinar = "Gato";
            LogicaAhorcado logicaAhorcado = new LogicaAhorcado(palabra_a_adivinar);

            Console.WriteLine("Adivina la palabra de " + palabra_a_adivinar.Length + " letras.");
            Console.WriteLine(". . .\n");

            while (!logicaAhorcado.isFinished())
            {
                Console.Write("Ingresa una letra: ");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Entrada inválida, intenta de nuevo.");
                    continue;
                }

                char letra = input[0];
                if (!char.IsLetter(letra))
                {
                    Console.WriteLine("Por favor ingresa solo letras.");
                    continue;
                }

                logicaAhorcado.ProcesarLetra(letra);
                Console.WriteLine();
            }

            Console.WriteLine("\n¡Gracias por jugar!");
        }
    }
}
