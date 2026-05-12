using System;

namespace Judrian_U4.Models
{
    public class Ahorcado
    {
        private string palabra_a_adivinar;
        private char[] letras_encontradas;
        private char[] letras_utilizadas;
        private int vidas;

        public string PalabraAAdivinar { get => palabra_a_adivinar; set => palabra_a_adivinar = value; }
        public char[] LetrasEncontradas  { get => letras_encontradas;  set => letras_encontradas  = value; }
        public char[] LetrasUtilizadas   { get => letras_utilizadas;   set => letras_utilizadas   = value; }
        public int Vidas { get => vidas; set => vidas = value; }
        public Ahorcado(string palabra_a_adivinar, int vidas = 6)
        {
            PalabraAAdivinar  = palabra_a_adivinar.ToUpper();
            Vidas             = vidas;
            LetrasEncontradas = new char[PalabraAAdivinar.Length];
            for (int i = 0; i < LetrasEncontradas.Length; i++)
                LetrasEncontradas[i] = '_';

            LetrasUtilizadas = new char[26]; 
        }
        public bool VerificarPalabraAAdivinar()
        {
            for (int i = 0; i < PalabraAAdivinar.Length; i++)
            {
                if (LetrasEncontradas[i] != PalabraAAdivinar[i])
                    return false;
            }
            return true;
        }
        public bool IntentarLetra(char letra, int indiceUsada)
        {
            letra = char.ToUpper(letra);
            LetrasUtilizadas[indiceUsada] = letra;

            bool acierto = false;
            for (int i = 0; i < PalabraAAdivinar.Length; i++)
            {
                if (PalabraAAdivinar[i] == letra)
                {
                    LetrasEncontradas[i] = letra;
                    acierto = true;
                }
            }
            return acierto;
        }
        public string MostrarPalabra()
        {
            return string.Join(" ", LetrasEncontradas);
        }
    }
}
