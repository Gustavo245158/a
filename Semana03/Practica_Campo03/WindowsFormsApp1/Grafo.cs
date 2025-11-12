using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal class Grafo
    {
        private int numVertices;

        public void imprimirMatriz(RichTextBox rich)
        {


        }
        public void profundidad(TextBox text)

        {
            int nodoInicio = 0;
            bool[] visitado = new bool[numVertices];
            Stack<int> pila= new Stack<int>();

            pila.Push(nodoInicio);

            while (pila.Count() != 0)
            {
                int nodoActual = pila.Pop();

                if(!visitado[nodoActual] )
                {
                    visitado[nodoActual] = true;
                    text.Text += nodoActual + "";

                    for (int i = numVertices-1; i>=0; i--)
                    {
                        if (matrizAdyacencia[nodoActual], i)==int && !visitado[i])
                        {
                        visitado[i] = true;
                        cola.Enqueue(I);
                    }
                    }
                }
            }
        }
    }
}
