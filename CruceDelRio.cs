using System;
using System.Collections.Generic;

public class Program
{
    static readonly string[] Nombres = { "Arriero", "Puma", "Oveja", "Lechuga" };
    const int Inicio = 0;  
    const int Meta = 15;   

    static int Lado(int estado, int i) => (estado >> i) & 1;

    static bool EsValido(int e)
    {
        int arriero = Lado(e, 0), puma = Lado(e, 1), oveja = Lado(e, 2), lechuga = Lado(e, 3);

        if (puma == oveja && puma != arriero) return false;
        if (oveja == lechuga && oveja != arriero) return false;
        return true;
    }

    static string Orilla(int estado, int lado)
    {
        List<string> lista = new List<string>();
        for (int i = 0; i < 4; i++)
            if (Lado(estado, i) == lado) lista.Add(Nombres[i]);
        return lista.Count == 0 ? "(vacía)" : string.Join(", ", lista);
    }

    public static void Main(string[] args)
    {
        Queue<int> cola = new Queue<int>();
        Dictionary<int, int> padre = new Dictionary<int, int>();
        Dictionary<int, string> accion = new Dictionary<int, string>();

        cola.Enqueue(Inicio);
        padre[Inicio] = -1;

        while (cola.Count > 0)
        {
            int actual = cola.Dequeue();
            if (actual == Meta) break;

            for (int item = 0; item <= 3; item++)
            {
                int nuevo = actual ^ 1;

                if (item > 0)
                {
                    if (Lado(actual, item) != Lado(actual, 0)) continue;
                    nuevo ^= 1 << item;
                }

                if (!EsValido(nuevo) || padre.ContainsKey(nuevo)) continue;

                string destino = Lado(actual, 0) == 0 ? "cruza a la derecha" : "regresa a la izquierda";
                string compania = item == 0 ? "solo" : "con " + Nombres[item].ToLower();
                accion[nuevo] = $"El arriero {destino} {compania}";

                padre[nuevo] = actual;
                cola.Enqueue(nuevo);
            }
        }

        if (!padre.ContainsKey(Meta))
        {
            Console.WriteLine("No hay solución.");
            return;
        }

        List<int> camino = new List<int>();
        for (int e = Meta; e != -1; e = padre[e]) camino.Insert(0, e);

        Console.WriteLine("=== SOLUCIÓN (mínimo de cruces) ===\n");
        Console.WriteLine($"Inicio");
        Console.WriteLine($"  Izquierda: {Orilla(Inicio, 0)}");
        Console.WriteLine($"  Derecha  : {Orilla(Inicio, 1)}\n");

        for (int i = 1; i < camino.Count; i++)
        {
            Console.WriteLine($"Paso {i}: {accion[camino[i]]}");
            Console.WriteLine($"  Izquierda: {Orilla(camino[i], 0)}");
            Console.WriteLine($"  Derecha  : {Orilla(camino[i], 1)}\n");
        }

        Console.WriteLine($"Resuelto en {camino.Count - 1} cruces.");
    }
}
