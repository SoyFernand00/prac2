using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Arista
    {
        public int Destino { get; set; }
        public int Peso { get; set; }

        public Arista(int destino, int peso)
        {
            Destino = destino;
            Peso = peso;
        }
    }
}
