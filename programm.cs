using System;
using System.Collections.Generic;

namespace DiagnosticoRed
{
    public class SistemaMonotono
    {
        private readonly HashSet<string> hechos = new HashSet<string>();

        public void AgregarHecho(string hecho)
        {
            if (hechos.Add(hecho))
                Console.WriteLine("  [+] Hecho agregado: " + hecho);
        }

        public void Inferir()
        {
            bool huboCambios = true;
            while (huboCambios)
            {
                huboCambios = false;

                if (hechos.Contains("latencia_alta") && hechos.Add("posible_falla"))
                    huboCambios = true;

                if ((hechos.Contains("posible_falla") || hechos.Contains("servidor_caido"))
                    && hechos.Add("notificar_admin"))
                    huboCambios = true;
            }
        }

        public void MostrarConclusiones()
        {
            Console.WriteLine("  Hechos y conclusiones actuales:");
            foreach (string h in hechos)
                Console.WriteLine("   - " + h);
            Console.WriteLine("  ¿Se mantiene \"posible_falla\"?   " + (hechos.Contains("posible_falla") ? "SÍ" : "NO"));
            Console.WriteLine("  ¿Se mantiene \"notificar_admin\"? " + (hechos.Contains("notificar_admin") ? "SÍ" : "NO"));
        }
    }
    
    public class SistemaNoMonotono
    {
        private readonly HashSet<string> hechos = new HashSet<string>();
        private string conclusionActual = "(sin conclusion)";

        public void AgregarHecho(string hecho)
        {
            if (hechos.Add(hecho))
                Console.WriteLine("  [+] Hecho agregado: " + hecho);
        }

        public void Evaluar()
        {
            string anterior = conclusionActual;

            if (hechos.Contains("servidor_encendido"))
            {
                conclusionActual = "servidor_OPERATIVO";

                if (hechos.Contains("mantenimiento_programado") || hechos.Contains("disco_lleno"))
                    conclusionActual = "servidor_NO_operativo (excepcion detectada)";
            }
            else
            {
                conclusionActual = "(sin conclusion)";
            }

            Console.WriteLine("  Conclusion: " + conclusionActual);
            if (anterior != conclusionActual && anterior != "(sin conclusion)")
                Console.WriteLine("  >> RETRACCION: \"" + anterior + "\" fue reemplazada por \"" + conclusionActual + "\"");
        }
    }

    public class Program
    {
        static void DemoMonotono()
        {
            Console.WriteLine("\n=== PARTE 1: RAZONAMIENTO MONOTONO ===");
            SistemaMonotono sistema = new SistemaMonotono();

            Console.WriteLine("\nPaso 1: agregar \"latencia_alta\" e inferir");
            sistema.AgregarHecho("latencia_alta");
            sistema.Inferir();
            sistema.MostrarConclusiones();

            Console.WriteLine("\nPaso 2: agregar \"conexion_restablecida\" e inferir de nuevo");
            sistema.AgregarHecho("conexion_restablecida");
            sistema.Inferir();
            sistema.MostrarConclusiones();

            Console.WriteLine("\n>> Resultado: las conclusiones previas se MANTIENEN; el sistema no elimina verdades deducidas.");
        }

        static void DemoNoMonotono()
        {
            Console.WriteLine("\n=== PARTE 2: RAZONAMIENTO NO MONÓTONO ===");
            SistemaNoMonotono sistema = new SistemaNoMonotono();

            Console.WriteLine("\nPaso 1: agregar \"servidor_encendido\" y evaluar");
            sistema.AgregarHecho("servidor_encendido");
            sistema.Evaluar();

            Console.WriteLine("\nPaso 2: agregar \"mantenimiento_programado\" y reevaluar");
            sistema.AgregarHecho("mantenimiento_programado");
            sistema.Evaluar();

            Console.WriteLine("\n>> Resultado: la conclusion anterior CAMBIO al agregar nueva evidencia.");
        }

        public static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n==============================================");
                Console.WriteLine(" DIAGNOSTICO DE SERVIDORES: RM vs RNM");
                Console.WriteLine("==============================================");
                Console.WriteLine(" 1. Razonamiento monotono");
                Console.WriteLine(" 2. Razonamiento no monotono");
                Console.WriteLine(" 3. Ejecutar ambos y comparar");
                Console.WriteLine(" 0. Salir");
                Console.Write(" Opcion: ");

                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        DemoMonotono();
                        break;
                    case "2":
                        DemoNoMonotono();
                        break;
                    case "3":
                        DemoMonotono();
                        DemoNoMonotono();
                        Console.WriteLine("\n=== COMPARACION ===");
                        Console.WriteLine("Monotono:    al agregar evidencia, las conclusiones previas se conservan.");
                        Console.WriteLine("No monotono: al agregar evidencia, una conclusión previa puede retractarse.");
                        break;
                    case "0":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine(" Opcion no valida.");
                        break;
                }
            }
        }
    }
}