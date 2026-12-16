using System;
using System.Collections.Generic;
using System.Linq;

class Nodo
{
    public string Ciudad;
    public int G;           
    public int F;          
    public List<string> Camino;
}

class Program
{
    static readonly (string, string, int)[] Carreteras =
    {
        ("Arad", "Zerind", 75), ("Arad", "Sibiu", 140), ("Arad", "Timisoara", 118),
        ("Zerind", "Oradea", 71), ("Oradea", "Sibiu", 151),
        ("Sibiu", "Fagaras", 99), ("Sibiu", "Rimnicu Vilcea", 80),
        ("Timisoara", "Lugoj", 111), ("Lugoj", "Mehadia", 70),
        ("Mehadia", "Dobreta", 75), ("Dobreta", "Craiova", 120),
        ("Craiova", "Rimnicu Vilcea", 146), ("Craiova", "Pitesti", 138),
        ("Rimnicu Vilcea", "Pitesti", 97), ("Fagaras", "Bucharest", 211),
        ("Pitesti", "Bucharest", 101)
    };

    
    static readonly Dictionary<string, int> HBucarest = new Dictionary<string, int>
    {
        {"Arad", 366}, {"Bucharest", 0}, {"Craiova", 160}, {"Dobreta", 242},
        {"Fagaras", 176}, {"Lugoj", 244}, {"Mehadia", 241}, {"Oradea", 380},
        {"Pitesti", 100}, {"Rimnicu Vilcea", 193}, {"Sibiu", 253},
        {"Timisoara", 329}, {"Zerind", 374}
    };

    static Dictionary<string, Dictionary<string, int>> ConstruirGrafo()
    {
        var grafo = new Dictionary<string, Dictionary<string, int>>();
        foreach (var (a, b, d) in Carreteras)
        {
            if (!grafo.ContainsKey(a)) grafo[a] = new Dictionary<string, int>();
            if (!grafo.ContainsKey(b)) grafo[b] = new Dictionary<string, int>();
            grafo[a][b] = d;
            grafo[b][a] = d;
        }
        return grafo;
    }

    
    static int Heuristica(string ciudad)
    {
        return HBucarest[ciudad];
    }

    static Nodo AEstrella(Dictionary<string, Dictionary<string, int>> grafo, string origen, string destino)
    {
        var frontera = new List<Nodo>
        {
            new Nodo { Ciudad = origen, G = 0, F = Heuristica(origen), Camino = new List<string> { origen } }
        };
        var mejorG = new Dictionary<string, int> { { origen, 0 } };

        while (frontera.Count > 0)
        {
            int iMin = 0;
            for (int i = 1; i < frontera.Count; i++)
                if (frontera[i].F < frontera[iMin].F) iMin = i;

            Nodo actual = frontera[iMin];
            frontera.RemoveAt(iMin);

            if (actual.Ciudad == destino) return actual;

            foreach (var vecino in grafo[actual.Ciudad])
            {
                int nuevoG = actual.G + vecino.Value;
                if (!mejorG.ContainsKey(vecino.Key) || nuevoG < mejorG[vecino.Key])
                {
                    mejorG[vecino.Key] = nuevoG;
                    var camino = new List<string>(actual.Camino) { vecino.Key };
                    frontera.Add(new Nodo
                    {
                        Ciudad = vecino.Key,
                        G = nuevoG,
                        F = nuevoG + Heuristica(vecino.Key),
                        Camino = camino
                    });
                }
            }
        }
        return null;
    }

    static void Main()
    {
        var grafo = ConstruirGrafo();

        
        string origen = "Arad";
        string destino = "Bucharest";

        Nodo resultado = AEstrella(grafo, origen, destino);
        if (resultado == null)
        {
            Console.WriteLine("No existe ruta.");
            return;
        }

        Console.WriteLine("Recorrido: " + string.Join(" -> ", resultado.Camino));
        Console.WriteLine("Distancia total: " + resultado.G + " km");
    }
}