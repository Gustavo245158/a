using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso_ABB
{
    internal class Program
    {
        public static arbol abb=new arbol();
        static void Main(string[] args)
        {
            int op = 0;
            do 
            {
                Console.WriteLine("1. Insertar");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Buscar");
                Console.WriteLine("4. Contar");
                Console.WriteLine("5. Salir");
                Console.Write("Opcion: ");
                op =int.Parse(Console.ReadLine());
                switch (op)
                {
                    case 1:abb.Ingresar(); break;
                    case 2:abb.Posto(); break;
                    case 3:abb.Buscar(); break;
                    case 4: break;
                    case 5: break;
                    default: Console.WriteLine("Ingrese un número del 1 al 4"); Console.WriteLine(""); break;
                }
            } while (op != 4);
        }
    }
}
