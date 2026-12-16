using System;
using System.Linq;

public class Bayes
{
    // P(B) = suma de P(Ai) * P(B|Ai)
    public static double ProbTotal(double[] pA, double[] pBdadoA)
    {
        return pA.Zip(pBdadoA, (a, b) => a * b).Sum();
    }

    // P(Ai|B) = P(Ai) * P(B|Ai) / P(B)
    public static double[] Posteriores(double[] pA, double[] pBdadoA)
    {
        double total = ProbTotal(pA, pBdadoA);
        return pA.Zip(pBdadoA, (a, b) => a * b / total).ToArray();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Ejercicio1();
        Ejercicio2();
        Ejercicio3();
    }

    // Tres máquinas A, B, C y piezas defectuosas
    static void Ejercicio1()
    {
        Console.WriteLine("=== EJERCICIO 1: Máquinas y piezas defectuosas ===");

        string[] maquinas = { "A", "B", "C" };
        double[] pMaquina = { 0.45, 0.30, 0.25 };
        double[] pDefectuosa = { 0.03, 0.04, 0.05 };

        double pD = Bayes.ProbTotal(pMaquina, pDefectuosa);
        double[] post = Bayes.Posteriores(pMaquina, pDefectuosa);

        Console.WriteLine($"a) P(D) = {pD:F4}");
        Console.WriteLine($"b) P(B|D) = {post[1]:F4}");

        Console.WriteLine("c) Probabilidades posteriores:");
        for (int i = 0; i < maquinas.Length; i++)
            Console.WriteLine($"   P({maquinas[i]}|D) = {post[i]:F4}");

        int mayor = Array.IndexOf(post, post.Max());
        Console.WriteLine($"   Mayor probabilidad: máquina {maquinas[mayor]}\n");
    }

    // Tres urnas y bola roja
    static void Ejercicio2()
    {
        Console.WriteLine("=== EJERCICIO 2: Urnas y bola roja ===");

        string[] urnas = { "A", "B", "C" };
        double[] pUrna = { 1.0 / 3, 1.0 / 3, 1.0 / 3 };
        double[] pRoja = { 3.0 / 8, 2.0 / 3, 2.0 / 5 };

        double pR = Bayes.ProbTotal(pUrna, pRoja);
        double[] post = Bayes.Posteriores(pUrna, pRoja);

        Console.WriteLine($"P(R) = {pR:F4}");
        for (int i = 0; i < urnas.Length; i++)
            Console.WriteLine($"P({urnas[i]}|R) = {post[i]:F4}");

        Console.WriteLine($"\nRespuesta: P(A|R) = {post[0]:F4}");
    }

    // Máquinas con 40%, 25% y 35% de producción; ¿cuál produjo la pieza defectuosa?
    static void Ejercicio3()
    {
        Console.WriteLine("\n=== EJERCICIO 3: ¿Qué máquina produjo la pieza defectuosa? ===");

        string[] maquinas = { "A", "B", "C" };
        double[] pMaquina = { 0.40, 0.25, 0.35 };
        double[] pDefectuosa = { 0.03, 0.04, 0.05 };

        double pD = Bayes.ProbTotal(pMaquina, pDefectuosa);
        double[] post = Bayes.Posteriores(pMaquina, pDefectuosa);

        Console.WriteLine($"P(D) = {pD:F4}");
        for (int i = 0; i < maquinas.Length; i++)
            Console.WriteLine($"P({maquinas[i]}|D) = {post[i]:F4}");

        int mayor = Array.IndexOf(post, post.Max());
        Console.WriteLine($"\nRespuesta: la máquina {maquinas[mayor]} ({post[mayor]:F4})");
    }
}
