using System;
using System.Collections.Generic;
using System.Linq;
using ElementalFPS.Datos;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ElementalFPS.Editor
{
    internal static class ValidacionDatosGDD
    {
        private static readonly string[] Tipos = { "Agua", "Fuego", "Naturaleza", "Tierra", "Rayo" };

        [MenuItem("ElementalFPS/Validar datos del GDD")]
        private static void ValidarDesdeMenu()
        {
            Validar(AssetDatabase.LoadAssetAtPath<Catalogo>(GeneradorDatosGDD.RutaCatalogo));
        }

        internal static void Validar(Catalogo c)
        {
            if (!c)
            {
                Debug.LogError("ElementalFPS: catálogo ausente. Usa Generar datos desde GDD.");
                return;
            }

            var errores = new List<string>();
            var armas = Revisar(c.armas, a => a.datos, "Armas", errores);
            var habilidades = Revisar(c.habilidades, a => a.datos, "Habilidades", errores);
            var elementales = Revisar(c.elementales, a => a.datos, "Elementales", errores);
            var mejoras = Revisar(c.mejorasTienda, a => a.datos, "Mejoras", errores);
            var placas = Revisar(c.placas, a => a.datos, "Placas", errores);
            var parametros = c.estadisticas ? c.estadisticas.parametros : null;
            Parametros(parametros, "Estadísticas", errores, true);
            Parametros(c.economia, "Economía", errores, true);
            Parametros(c.partida, "Partida", errores, true);

            var vidaBase = Buscar(parametros, "Vitalidad", "puntos_base_formula");
            var vidaPunto = Buscar(parametros, "Vitalidad", "vida_por_punto");
            var vitalidadMin = Buscar(parametros, "Vitalidad", "minimo_base_de_prueba");
            var vitalidadMax = Buscar(parametros, "Vitalidad", "maximo_base_de_prueba");
            var criticoMin = Buscar(parametros, "Crítico", "probabilidad_base_minima");
            var criticoMax = Buscar(parametros, "Crítico", "probabilidad_base_maxima");
            if (new[] { vidaBase, vidaPunto, vitalidadMin, vitalidadMax, criticoMin, criticoMax }.Any(float.IsNaN))
                errores.Add("Faltan parámetros de Vitalidad o Crítico.");

            foreach (var a in armas)
            {
                var d = a.datos;
                if (!Positivo(d.danioBasePV) || !Positivo(d.cadenciaDisparosS) || !Positivo(d.recargaS) ||
                    !Positivo(d.alcanceOptimoM) || !NoNegativo(d.apuntadoS) || d.cargadorDisparos <= 0 ||
                    d.reservaDisparos < 0 || (d.tieneMultiplicadorCabeza && !Positivo(d.multiplicadorCabeza)))
                    errores.Add(d.nombre + ": valores de arma fuera de rango.");
                Parametros(d.parametros, d.nombre, errores);
            }

            foreach (var h in habilidades)
            {
                var d = h.datos;
                var normal = d.clase == "Normal" && d.cargasRonda > 0 && d.costeDefinitivaPuntos == 0;
                var definitiva = d.clase == "Definitiva" && d.cargasRonda == 0 && d.costeDefinitivaPuntos > 0;
                if (!normal && !definitiva) errores.Add(d.nombre + ": clase, cargas o coste inválidos.");
                if (string.IsNullOrWhiteSpace(d.comportamiento)) errores.Add(d.nombre + ": comportamiento vacío.");
                Parametros(d.parametros, d.nombre, errores, true);
            }

            foreach (var e in elementales)
            {
                var d = e.datos;
                if (!Tipos.Contains(d.tipo) || string.IsNullOrWhiteSpace(d.rol) ||
                    d.vitalidad < vitalidadMin || d.vitalidad > vitalidadMax || d.versatilidad < 0 ||
                    !Porcentaje(d.criticoPct) || d.criticoPct < criticoMin || d.criticoPct > criticoMax ||
                    !Mathf.Approximately(d.vidaMaximaReferenciaPV, vidaBase + vidaPunto * d.vitalidad))
                    errores.Add(d.nombre + ": tipo, rol o estadísticas inconsistentes.");

                if (!e.armaIncorporada || !armas.Contains(e.armaIncorporada) ||
                    e.armaIncorporada.datos.nombre != d.arma || e.armaIncorporada.datos.elemental != d.nombre)
                    errores.Add(d.nombre + ": referencia de arma vacía o incoherente.");

                var kit = e.habilidades;
                if (kit == null || kit.Length != 3 || d.habilidades == null ||
                    kit.Any(h => !h || !habilidades.Contains(h)) || kit.Distinct().Count() != kit.Length ||
                    kit.Any(h => h.datos.elemental != d.nombre) ||
                    kit.Count(h => h.datos.clase == "Definitiva") != 1 ||
                    !kit.Select(h => h.datos.nombre).SequenceEqual(d.habilidades))
                    errores.Add(d.nombre + ": referencias del kit vacías o incoherentes.");
            }

            foreach (var a in armas)
                if (elementales.Count(e => e.armaIncorporada == a) != 1)
                    errores.Add(a.datos.nombre + ": arma sin un único Elemental.");
            foreach (var h in habilidades)
                if (elementales.Count(e => e.habilidades != null && e.habilidades.Contains(h)) != 1)
                    errores.Add(h.datos.nombre + ": habilidad sin un único Elemental.");

            foreach (var m in mejoras)
            {
                var d = m.datos;
                if (d.costeCreditos <= 0 || !new[] { "Barata", "Media", "Cara" }.Contains(d.gama))
                    errores.Add(d.nombre + ": precio o gama inválidos.");
                Parametros(new[] { d.modificador }, d.nombre, errores, true);
            }
            foreach (var p in placas)
            {
                var d = p.datos;
                if (d.costeCreditos <= 0 || !Porcentaje(d.absorcionVidaMaximaPct) ||
                    !Porcentaje(d.roturaDanioCapacidadPct) || d.absorcionVidaMaximaPct == 0 ||
                    d.roturaDanioCapacidadPct == 0 || !NoNegativo(d.reduccionElementalRecibidaPP))
                    errores.Add(d.nombre + ": precio o valores de placa fuera de rango.");
            }

            var pares = new HashSet<(string, string)>();
            foreach (var a in (c.tablaDeTipos ? c.tablaDeTipos.afinidades : null) ?? Array.Empty<Afinidad>())
            {
                if (a == null || !Tipos.Contains(a.atacante) || !Tipos.Contains(a.receptor) ||
                    !NoNegativo(a.multiplicador) || !pares.Add((a.atacante, a.receptor)))
                    errores.Add("Tabla de tipos: celda vacía, duplicada o fuera de rango.");
            }
            if (pares.Count != Tipos.Length * Tipos.Length)
                errores.Add("Tabla de tipos: faltan enfrentamientos.");

            foreach (var error in errores) Debug.LogWarning("ElementalFPS: " + error, c);
            if (errores.Count == 0)
                Debug.Log($"ElementalFPS: validación correcta. {elementales.Count} Elementales, {armas.Count} armas, " +
                    $"{habilidades.Count} habilidades, {mejoras.Count} mejoras, {placas.Count} placas y {pares.Count} afinidades. " +
                    "Consulta Docs/PREGUNTAS_PENDIENTES.md para las decisiones abiertas.", c);
            else
                Debug.LogError($"ElementalFPS: validación con {errores.Count} incidencias.", c);
        }

        private static List<T> Revisar<T>(T[] assets, Func<T, Ficha> ficha, string grupo, List<string> errores) where T : Object
        {
            var validos = new List<T>();
            var nombres = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (assets == null || assets.Length == 0) errores.Add(grupo + ": lista vacía.");
            foreach (var asset in assets ?? Array.Empty<T>())
            {
                if (!asset || ficha(asset) == null || string.IsNullOrWhiteSpace(ficha(asset).nombre))
                    errores.Add(grupo + ": referencia o nombre vacío.");
                else if (!nombres.Add(ficha(asset).nombre.Trim()))
                    errores.Add(grupo + ": nombre duplicado " + ficha(asset).nombre);
                else
                    validos.Add(asset);
            }
            return validos;
        }

        private static void Parametros(Parametro[] datos, string contexto, List<string> errores, bool requeridos = false)
        {
            if (requeridos && (datos == null || datos.Length == 0)) errores.Add(contexto + ": parámetros ausentes.");
            var claves = new HashSet<(string, string)>();
            foreach (var p in datos ?? Array.Empty<Parametro>())
            {
                if (p == null || string.IsNullOrWhiteSpace(p.clave) || string.IsNullOrWhiteSpace(p.unidad) ||
                    !claves.Add((p.entidad, p.clave)) || float.IsNaN(p.valor) || float.IsInfinity(p.valor))
                {
                    errores.Add(contexto + ": parámetro vacío, duplicado o no numérico.");
                    continue;
                }

                // Una variación firmada y una reserva del 150 % son valores válidos del GDD.
                var admiteNegativo = p.clave == "tiempo_recarga_por_punto" || p.entidad == "Defensa" && p.clave == "valor_inicial";
                var limitado = p.unidad.StartsWith("%", StringComparison.Ordinal) && !admiteNegativo &&
                    p.clave != "reserva_sobre_vida_maxima" && p.clave != "velocidad_doble_relativa";
                if ((!admiteNegativo && p.valor < 0) || (limitado && p.valor > 100))
                    errores.Add(contexto + ": fuera de rango " + p.clave);
            }
        }

        private static float Buscar(Parametro[] parametros, string entidad, string clave) =>
            parametros?.FirstOrDefault(p => p != null && p.entidad == entidad && p.clave == clave)?.valor ?? float.NaN;

        private static bool NoNegativo(float valor) => valor >= 0 && !float.IsInfinity(valor);
        private static bool Positivo(float valor) => valor > 0 && !float.IsInfinity(valor);
        private static bool Porcentaje(float valor) => valor >= 0 && valor <= 100;
    }
}
