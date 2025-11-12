using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio01
{
    internal class Program
    {
        static int promedio = 15;
        static void saludar()
        {
            Console.WriteLine("Hola como estas");

        }

        static void saludo2()
        {
            Console.WriteLine("Bienvenido al curso");
        }

         static int operacion1()
            {
                int a = 4;
                int b = 5;
                return a + b;


            }

        static int suma(int n1, int n2)
            {
                return n1 + n2;
            }

        static void presentar(string nombre = "Invitado")
        {
            Console.WriteLine("Con uds: " +nombre);
        }


        static void calcular()
        {
            int numero = 10;
            int suma = numero + promedio;
  
        }


        static void Main(string[] arg)
            {
                saludar();
                saludo2();
                saludar();
                int r = operacion1();
                Console.WriteLine("Respuesta: " + r);

                Console.WriteLine("Suma01: "+suma(8, 4));

                presentar("Jorge");
                presentar();
                calcular();

            }



        
    }
}
