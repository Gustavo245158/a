using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio03
{
    internal class Program
    {
        static int contarVocales(string palabra)
        {
            int contador = 0;
            palabra = palabra.ToLower();
            foreach (char letra in palabra)
            {
                if ("aeiou".Contains(letra))
                {
                    contador++;
                }  
            }
            return contador;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese una palabra: ");
            string palabra = Console.ReadLine();

            int cantidad = contarVocales(palabra);
            Console.WriteLine("La palabra tiene: " + cantidad + " Vocales");
        }


    }
}
