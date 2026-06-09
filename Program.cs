
using ConsoleApp2;
int vertices = 5;
Grafo miGrafo = new Grafo(vertices);

/* A=0, B=1, C=2, D=3, E=4 */
miGrafo.AgregarArista(0, 1, 2); 
miGrafo.AgregarArista(0, 2, 4); 
miGrafo.AgregarArista(1, 3, 4); 
miGrafo.AgregarArista(1, 4, 3); 
miGrafo.AgregarArista(2, 3, 2); 
miGrafo.AgregarArista(3, 4, 3); 
miGrafo.ImprimirGrafo();

Console.ReadLine();