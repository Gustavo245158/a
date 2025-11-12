using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso_ABB
{
    internal class arbol
    {
        public Nodo raiz;
        double dato = 0.00;
        int contador = 0;
        public arbol() 
        {
            raiz=null;
        }
        public void Ingresar()
        {
            Nodo nuevo = new Nodo(dato);
            Console.Write("Ingrese dato: ");
            dato = double.Parse(Console.ReadLine());
            nuevo.dato = dato;
            if (raiz == null) { raiz = nuevo; contador++; }
            else
            {
                if (buscar1(dato) != null)
                {
                    Console.WriteLine("No se permiten estaturas repetidas");
                }
                else
                {
                    Nodo reco = raiz;
                    Nodo ante = null;
                    while (reco != null)
                    {
                        ante = reco;
                        if (nuevo.dato < reco.dato)
                        {
                            reco = reco.izq;
                        }
                        else reco = reco.der;
                    }
                    if (nuevo.dato < ante.dato) { ante.izq = nuevo; contador++; }
                    else { ante.der = nuevo; contador++; }
                }
            }
        }

        public void Posto()
        {
            if (contador >= 3)
            {
                Posto(raiz);
                Console.WriteLine("");
            }
            else { Console.WriteLine($"Ingrese mínimo 3 estaturas (Cantidad de estaturas actual : {contador})"); }
        }
        public void Posto(Nodo reco)
        {

            if (reco != null)
            {
                Posto(reco.izq);
                Posto(reco.der);
                Console.Write(reco.dato.ToString("0.00") + " ");
            }
        }
        public void Buscar()
        {
            Console.Write("Ingrese datoa buscar: ");
            dato=double.Parse(Console.ReadLine());
            if (buscar1(dato) == null) Console.WriteLine("No existe");
            else Console.WriteLine("Si existe");
        }
        public Nodo buscar1(double dato)
        {
            Nodo reco = raiz;
            while (reco.dato != dato)
            {
                if(dato<reco.dato) reco=reco.izq;
                else reco=reco.der;
                if (reco==null) return null;
            }
            return reco;
        }
        public void Cantidad()
        {
            Console.Write(contador);
        }
    }
}
