#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SbrFallasAutomovil
{
    // ==========================================================================
    // EXPRESIONES LÓGICAS (antecedente: Hecho, Y, O, No)
    // ==========================================================================
    /// <summary>
    /// Antecedente de una regla: árbol de expresión lógica (Hecho, Y, O, No).
    /// </summary>
    public abstract class Expresion
    {
        /// <summary>Evalúa la expresión; esVerdadero decide el valor de cada hecho atómico.</summary>
        public abstract bool Evaluar(Func<string, bool> esVerdadero);
        /// <summary>Notación lógica legible (∧, ∨, ¬).</summary>
        public abstract string Texto();
        /// <summary>Cantidad de hechos atómicos (medida de especificidad).</summary>
        public abstract int Literales();
        public override string ToString() { return Texto(); }
    }

    public class Hecho : Expresion
    {
        public string Nombre { get; private set; }
        public Hecho(string nombre) { Nombre = nombre; }
        public override bool Evaluar(Func<string, bool> esVerdadero) { return esVerdadero(Nombre); }
        public override string Texto() { return Nombre; }
        public override int Literales() { return 1; }
    }

    public class Y : Expresion
    {
        public List<Expresion> Terminos { get; private set; }
        public Y(params Expresion[] terminos) { Terminos = terminos.ToList(); }
        public override bool Evaluar(Func<string, bool> v) { return Terminos.All(t => t.Evaluar(v)); }
        public override string Texto() { return "(" + string.Join(" ∧ ", Terminos.Select(t => t.Texto())) + ")"; }
        public override int Literales() { return Terminos.Sum(t => t.Literales()); }
    }

    public class O : Expresion
    {
        public List<Expresion> Terminos { get; private set; }
        public O(params Expresion[] terminos) { Terminos = terminos.ToList(); }
        public override bool Evaluar(Func<string, bool> v) { return Terminos.Any(t => t.Evaluar(v)); }
        public override string Texto() { return "(" + string.Join(" ∨ ", Terminos.Select(t => t.Texto())) + ")"; }
        public override int Literales() { return Terminos.Sum(t => t.Literales()); }
    }

    public class No : Expresion
    {
        public Expresion Termino { get; private set; }
        public No(Expresion termino) { Termino = termino; }
        public override bool Evaluar(Func<string, bool> v) { return !Termino.Evaluar(v); }
        public override string Texto() { return "¬" + Termino.Texto(); }
        public override int Literales() { return Termino.Literales(); }
    }

    // ==========================================================================
    // BASE DE HECHOS (memoria de trabajo)
    // ==========================================================================
    /// <summary>Base de Hechos (BH): memoria de trabajo con síntomas y conclusiones.</summary>
    public class BaseHechos
    {
        private readonly HashSet<string> _hechos;

        public BaseHechos() { _hechos = new HashSet<string>(); }
        public BaseHechos(IEnumerable<string> iniciales) { _hechos = new HashSet<string>(iniciales); }

        public void Agregar(string hecho) { _hechos.Add(hecho); }

        // Hipótesis de mundo cerrado: lo que no está en la BH se considera falso.
        public bool EsVerdadero(string hecho) { return _hechos.Contains(hecho); }

        public IEnumerable<string> Todos() { return _hechos.OrderBy(h => h); }

        public override string ToString() { return "{" + string.Join(", ", Todos()) + "}"; }
    }

    // ==========================================================================
    // BASE DE CONOCIMIENTOS (reglas SI-ENTONCES)
    // ==========================================================================
    /// <summary>Regla de producción: SI antecedente ENTONCES consecuente.</summary>
    public class Regla
    {
        public string Id { get; private set; }
        public Expresion Antecedente { get; private set; }
        public string Consecuente { get; private set; }
        public int Prioridad { get; private set; }
        public string Descripcion { get; private set; }

        public Regla(string id, Expresion antecedente, string consecuente, int prioridad, string descripcion)
        {
            Id = id; Antecedente = antecedente; Consecuente = consecuente;
            Prioridad = prioridad; Descripcion = descripcion;
        }

        public override string ToString()
        {
            string ant = Antecedente.Texto();
            return Id + ": SI " + ant + " ENTONCES " + Consecuente;
        }
    }

    /// <summary>Base de Conocimientos (BC): reglas permanentes del dominio.</summary>
    public class BaseReglas
    {
        public List<Regla> Reglas { get; private set; }

        private static Expresion H(string n) { return new Hecho(n); }

        public BaseReglas()
        {
            Reglas = new List<Regla>
            {
                // --- Sistema de arranque y encendido ---
                new Regla("R1", new Y(H("no_enciende"), H("sin_luces")), "bateria_descargada", 10,
                    "Sin luces ni encendido: la batería no entrega energía"),
                new Regla("R2", new Y(H("no_enciende"), new No(H("sin_luces")), H("clic_al_girar")),
                    "falla_motor_arranque", 9, "Hay energía pero solo se escucha un clic"),
                new Regla("R3", new Y(H("no_enciende"), new No(H("sin_luces")), new No(H("clic_al_girar")), H("gira_no_enciende")),
                    "falla_bujias_o_bomba", 8, "El motor gira pero no arranca: encendido o combustible"),
                // --- Sistema de enfriamiento ---
                new Regla("R4", new Y(H("sobrecalienta"), H("refrigerante_bajo")), "fuga_refrigerante", 9,
                    "Sobrecalentamiento con nivel bajo de refrigerante"),
                new Regla("R5", new Y(H("sobrecalienta"), new No(H("refrigerante_bajo")), H("ventilador_no_gira")),
                    "falla_ventilador", 8, "Refrigerante normal pero el ventilador no gira"),
                new Regla("R6", new Y(H("sobrecalienta"), H("humo_blanco")), "junta_culata_danada", 10,
                    "Sobrecalentamiento con humo blanco por el escape"),
                // --- Sistema de frenos ---
                new Regla("R7", H("chillido_al_frenar"), "balatas_gastadas", 6,
                    "El chillido indica desgaste del material de fricción"),
                new Regla("R8", H("pedal_blando"), "aire_en_lineas_freno", 9,
                    "Pedal esponjoso: aire o fuga en el circuito hidráulico"),
                new Regla("R9", H("pedal_pulsa"), "discos_deformados", 7,
                    "El pedal pulsa al frenar por discos alabeados"),
                // --- Dirección y suspensión ---
                new Regla("R10", H("jala_a_un_lado"), "desalineacion_llantas", 5,
                    "El vehículo se desvía por mala alineación o presión"),
                new Regla("R11", H("vibra_a_alta_velocidad"), "desbalanceo_llantas", 5,
                    "Vibración del volante a velocidad de carretera"),
                new Regla("R12", H("golpea_en_baches"), "amortiguadores_desgastados", 5,
                    "Golpeteo al pasar baches: amortiguadores sin amortiguar"),
                // --- Reglas de segundo nivel (usan conclusiones previas) ---
                new Regla("R13", new O(H("balatas_gastadas"), H("aire_en_lineas_freno"), H("discos_deformados")),
                    "revision_urgente_frenos", 7, "Cualquier falla de frenos requiere revisión pronta"),
                new Regla("R14", new O(H("junta_culata_danada"), H("fuga_refrigerante")),
                    "detener_motor_inmediatamente", 10, "Seguir conduciendo con estas fallas daña el motor"),
            };
        }

        public List<Regla> ConConsecuente(string hecho)
        {
            return Reglas.Where(r => r.Consecuente == hecho).ToList();
        }
    }

    // ==========================================================================
    // MOTOR DE INFERENCIA (forward y backward chaining)
    // ==========================================================================
    /// <summary>Motor de inferencia: encadenamiento hacia adelante y hacia atrás, con traza.</summary>
    public class MotorInferencia
    {
        private readonly BaseReglas _br;
        public List<string> Traza { get; private set; }

        public MotorInferencia(BaseReglas br) { _br = br; Traza = new List<string>(); }

        private void Log(string texto) { Traza.Add(texto); Console.WriteLine(texto); }

        // ---------- Encadenamiento hacia adelante (guiado por datos) ----------
        public void ForwardChaining(BaseHechos bh)
        {
            Traza = new List<string>();
            Log("=== ENCADENAMIENTO HACIA ADELANTE ===");
            Log("BH inicial: " + bh);
            var disparadas = new HashSet<string>();
            int ciclo = 0;
            while (true)
            {
                ciclo++;
                // Conjunto de conflicto: reglas aplicables que aún no se han disparado
                var conflicto = _br.Reglas
                    .Where(r => !disparadas.Contains(r.Id)
                             && !bh.EsVerdadero(r.Consecuente)
                             && r.Antecedente.Evaluar(bh.EsVerdadero))
                    .ToList();
                if (conflicto.Count == 0)
                {
                    Log("[Ciclo " + ciclo + "] Conjunto de conflicto vacío -> fin de la inferencia");
                    break;
                }
                Log("[Ciclo " + ciclo + "] Conjunto de conflicto: [" + string.Join(", ", conflicto.Select(r => r.Id)) + "]");
                // Resolución de conflictos: 1) mayor prioridad, 2) mayor especificidad, 3) orden en la BC
                var elegida = conflicto
                    .OrderByDescending(r => r.Prioridad)
                    .ThenByDescending(r => r.Antecedente.Literales())
                    .ThenBy(r => _br.Reglas.IndexOf(r))
                    .First();
                Log("   Regla seleccionada: " + elegida.Id + " (prioridad " + elegida.Prioridad + ") -> " + elegida.Descripcion);
                bh.Agregar(elegida.Consecuente);
                disparadas.Add(elegida.Id);
                Log("   DISPARA " + elegida);
                Log("   BH actualizada: " + bh);
            }
        }

        // ---------- Encadenamiento hacia atrás (guiado por objetivos) ----------
        public bool BackwardChaining(string meta, BaseHechos bh)
        {
            Traza = new List<string>();
            Log("=== ENCADENAMIENTO HACIA ATRÁS ===");
            Log("Hipótesis meta: " + meta);
            Log("BH: " + bh);
            bool ok = Probar(meta, bh, 0, new HashSet<string>());
            Log("Resultado: la hipótesis '" + meta + "' es " + (ok ? "VERDADERA" : "FALSA"));
            return ok;
        }

        private bool Probar(string hecho, BaseHechos bh, int nivel, HashSet<string> enProceso)
        {
            string sangria = new string(' ', nivel * 3);
            if (bh.EsVerdadero(hecho))
            {
                Log(sangria + "- '" + hecho + "' ya está en la BH -> verdadero");
                return true;
            }
            var reglas = _br.ConConsecuente(hecho);
            if (reglas.Count == 0)
            {
                Log(sangria + "- '" + hecho + "' es un hecho observable y no está en la BH -> falso");
                return false;
            }
            if (enProceso.Contains(hecho)) return false;   // evita ciclos infinitos
            enProceso.Add(hecho);
            foreach (var r in reglas.OrderByDescending(x => x.Prioridad))
            {
                Log(sangria + "- Para probar '" + hecho + "' se intenta " + r.Id + ": " + r.Antecedente.Texto());
                if (r.Antecedente.Evaluar(h => Probar(h, bh, nivel + 1, enProceso)))
                {
                    Log(sangria + "  " + r.Id + " se cumple -> '" + hecho + "' verdadero");
                    bh.Agregar(hecho);
                    enProceso.Remove(hecho);
                    return true;
                }
            }
            enProceso.Remove(hecho);
            Log(sangria + "  Ninguna regla respalda '" + hecho + "' -> falso");
            return false;
        }
    }

    // ==========================================================================
    // INTERFAZ (preguntas y diagnóstico)
    // ==========================================================================
    /// <summary>Interfaz: captura de síntomas y presentación del diagnóstico.</summary>
    public static class Interfaz
    {
        // Orden = orden de las preguntas
        private static readonly List<KeyValuePair<string, string>> Sintomas = new List<KeyValuePair<string, string>>
        {
            P("no_enciende", "¿El auto no enciende?"),
            P("sin_luces", "¿No hay luces ni tablero al girar la llave?"),
            P("clic_al_girar", "¿Solo se escucha un clic al girar la llave?"),
            P("gira_no_enciende", "¿El motor gira pero no arranca?"),
            P("sobrecalienta", "¿El motor se sobrecalienta?"),
            P("refrigerante_bajo", "¿El nivel de refrigerante está bajo?"),
            P("ventilador_no_gira", "¿El ventilador del radiador no gira?"),
            P("humo_blanco", "¿Sale humo blanco por el escape?"),
            P("chillido_al_frenar", "¿Los frenos chillan?"),
            P("pedal_blando", "¿El pedal de freno se siente esponjoso?"),
            P("pedal_pulsa", "¿El pedal pulsa al frenar?"),
            P("jala_a_un_lado", "¿El auto se jala hacia un lado?"),
            P("vibra_a_alta_velocidad", "¿El volante vibra a alta velocidad?"),
            P("golpea_en_baches", "¿Se escuchan golpes al pasar baches?"),
        };

        private static readonly Dictionary<string, string> Diagnosticos = new Dictionary<string, string>
        {
            { "bateria_descargada", "Batería descargada: cargar o reemplazar" },
            { "falla_motor_arranque", "Motor de arranque dañado: revisar marcha y solenoide" },
            { "falla_bujias_o_bomba", "Bujías o bomba de combustible: revisar encendido y presión" },
            { "fuga_refrigerante", "Fuga de refrigerante: revisar mangueras y radiador" },
            { "falla_ventilador", "Ventilador defectuoso: revisar relé y motor del ventilador" },
            { "junta_culata_danada", "Junta de culata dañada: reparación mayor del motor" },
            { "balatas_gastadas", "Balatas gastadas: reemplazar" },
            { "aire_en_lineas_freno", "Aire en las líneas de freno: purgar el sistema" },
            { "discos_deformados", "Discos de freno deformados: rectificar o reemplazar" },
            { "desalineacion_llantas", "Desalineación: alinear y revisar presión de llantas" },
            { "desbalanceo_llantas", "Desbalanceo: balancear llantas" },
            { "amortiguadores_desgastados", "Amortiguadores desgastados: reemplazar" },
            { "revision_urgente_frenos", "ALERTA: llevar a revisión de frenos lo antes posible" },
            { "detener_motor_inmediatamente", "ALERTA: apagar el motor de inmediato" },
        };

        private static KeyValuePair<string, string> P(string k, string v) { return new KeyValuePair<string, string>(k, v); }

        public static BaseHechos PreguntarSintomas()
        {
            var bh = new BaseHechos();
            foreach (var s in Sintomas)
            {
                Console.Write(s.Value + " (s/n): ");
                string r = (Console.ReadLine() ?? "").Trim().ToLower();
                if (r == "s") bh.Agregar(s.Key);
            }
            return bh;
        }

        public static void MostrarDiagnostico(BaseHechos bh)
        {
            Console.WriteLine("\n--- DIAGNÓSTICO ---");
            bool alguno = false;
            foreach (var d in Diagnosticos)
            {
                if (bh.EsVerdadero(d.Key)) { Console.WriteLine(" * " + d.Value); alguno = true; }
            }
            if (!alguno) Console.WriteLine(" No se encontró ninguna falla con los síntomas dados.");
        }
    }
    public static class Program
    {
        private class Caso
        {
            public string Titulo; public string[] Sintomas; public string[] Metas;
        }

        private static readonly Caso[] Casos =
        {
            new Caso { Titulo = "Caso 1: no enciende y sin luces",
                       Sintomas = new[] { "no_enciende", "sin_luces" },
                       Metas = new[] { "bateria_descargada", "falla_motor_arranque" } },
            new Caso { Titulo = "Caso 2: sobrecalienta con refrigerante bajo y humo blanco",
                       Sintomas = new[] { "sobrecalienta", "refrigerante_bajo", "humo_blanco" },
                       Metas = new[] { "detener_motor_inmediatamente" } },
            new Caso { Titulo = "Caso 3: frenos chillan y pedal blando",
                       Sintomas = new[] { "chillido_al_frenar", "pedal_blando" },
                       Metas = new[] { "revision_urgente_frenos" } },
        };

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            var motor = new MotorInferencia(new BaseReglas());

            if (args.Contains("--interactivo"))
            {
                var bh = Interfaz.PreguntarSintomas();
                motor.ForwardChaining(bh);
                Interfaz.MostrarDiagnostico(bh);
                return;
            }

            var registro = new List<string>();
            foreach (var caso in Casos)
            {
                string cab = "\n######## " + caso.Titulo + " ########";
                Console.WriteLine(cab); registro.Add(cab);

                var bhF = new BaseHechos(caso.Sintomas);
                motor.ForwardChaining(bhF);
                registro.AddRange(motor.Traza);
                Interfaz.MostrarDiagnostico(bhF);

                foreach (var meta in caso.Metas)
                {
                    Console.WriteLine();
                    motor.BackwardChaining(meta, new BaseHechos(caso.Sintomas));
                    registro.AddRange(motor.Traza);
                }
            }
            File.WriteAllText("traza_ejecucion.txt", string.Join("\n", registro), new UTF8Encoding(false));
            Console.WriteLine("\nTraza guardada en traza_ejecucion.txt");
        }
    }
}
