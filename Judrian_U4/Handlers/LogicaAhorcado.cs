using System;
using Judrian_U4.Models;

namespace Judrian_U4.Handlers
{
    public class LogicaAhorcado
    {
        private Ahorcado juego_ahorcado;
        private int contadorLetrasUsadas = 0;

        public LogicaAhorcado(string palabra_a_adivinar)
        {
            juego_ahorcado = new Ahorcado(palabra_a_adivinar);
        }
        public void ProcesarLetra(char letra)
        {
            letra = char.ToUpper(letra);
            for (int i = 0; i < contadorLetrasUsadas; i++)
            {
                if (juego_ahorcado.LetrasUtilizadas[i] == letra)
                {
                    Console.WriteLine("Ya ingresaste esa letra, intenta otra.");
                    return;
                }
            }

            bool acierto = juego_ahorcado.IntentarLetra(letra, contadorLetrasUsadas);
            contadorLetrasUsadas++;

            if (acierto)
                Console.WriteLine("¡Correcto! La letra '" + letra + "' está en la palabra.");
            else
            {
                juego_ahorcado.Vidas--;
                Console.WriteLine("Incorrecto. Vidas restantes: " + juego_ahorcado.Vidas);
            }

            Console.WriteLine("Palabra: " + juego_ahorcado.MostrarPalabra());
        }
        public bool isFinished()
        {
            if (juego_ahorcado.Vidas == 0)
            {
                Console.WriteLine("\n¡Perdiste! La palabra era: " + juego_ahorcado.PalabraAAdivinar);
                return true;
            }
            if (juego_ahorcado.VerificarPalabraAAdivinar())
            {
                Console.WriteLine("\n¡Ganaste! Adivinaste la palabra: " + juego_ahorcado.PalabraAAdivinar);
                return true;
            }
            return false;
        }
    }
}
