using ConsoleApp2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Grafo
    {
        private int _numeroVertices;
        private List<Arista>[] _listaAdyacencia;

        public Grafo(int vertices)
        {
            _numeroVertices = vertices;
            _listaAdyacencia = new List<Arista>[vertices];
            for (int i = 0; i < vertices; i++)
            {
                _listaAdyacencia[i] = new List<Arista>();
            }
        }
        public void AgregarArista(int origen, int destino, int peso)
        {
            if (origen >= 0 && origen < _numeroVertices && destino >= 0 && destino < _numeroVertices)
            {
                _listaAdyacencia[origen].Add(new Arista(destino, peso));
                
                _listaAdyacencia[destino].Add(new Arista(origen, peso));
            }
            else 
            {
                Console.WriteLine("Error: Los vértices " + origen + " o " + destino + " están fuera de rango.");
            }
        }
        public void ImprimirGrafo()
        {
            Console.WriteLine("--- Lista de Adyacencia (Nodo -> [Destino, Peso]) ---");
            for (int i = 0; i < _numeroVertices; i++)
            {
                Console.Write("Vértice " + i + ": ");
                foreach (var arista in _listaAdyacencia[i])
                {
                    Console.Write("  |Destino: "+arista.Destino + ", Peso: " + arista.Peso);
                }
                Console.WriteLine();
            }
        }

    }
}
