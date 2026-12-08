using System;
using System.Collections.Generic;
using System.Linq;
using ElementalFPS.Datos;
using UnityEditor;
using UnityEngine;

namespace ElementalFPS.Editor
{
    internal static class GeneradorDatosGDD
    {
        private const string Raiz = "Assets/ElementalFPS/Datos";
        private const string Salida = Raiz + "/Generados";
        internal const string RutaCatalogo = Salida + "/Catalogo.asset";

        [Serializable]
        private sealed class Fuente
        {
            public string revision;
            public FichaElemental[] elementales;
            public FichaArma[] armas;
            public FichaHabilidad[] habilidades;
            public FichaMejoraTienda[] mejoras;
            public FichaPlaca[] placas;
            public Afinidad[] tipos;
            public Parametro[] estadisticas, economia, partida;
            public Pendiente[] pendientes;
        }

        [MenuItem("ElementalFPS/Generar datos desde GDD")]
        private static void Generar()
        {
            try
            {
                var archivo = AssetDatabase.LoadAssetAtPath<TextAsset>(Raiz + "/Fuente/GDD_v1_1.json");
                if (!archivo) throw new InvalidOperationException("Falta la fuente GDD_v1_1.json.");
                var fuente = JsonUtility.FromJson<Fuente>(archivo.text);
                if (fuente == null) throw new InvalidOperationException("La fuente del GDD está vacía.");

                var armas = Indexar(fuente.armas);
                var habilidades = Indexar(fuente.habilidades);
                var elementales = Indexar(fuente.elementales);
                var mejoras = Indexar(fuente.mejoras);
                var placas = Indexar(fuente.placas);
                foreach (var e in elementales.Values)
                {
                    if (string.IsNullOrWhiteSpace(e.arma) || !armas.ContainsKey(e.arma) ||
                        e.habilidades == null || e.habilidades.Any(h => string.IsNullOrWhiteSpace(h) || !habilidades.ContainsKey(h)))
                        throw new InvalidOperationException("Referencia vacía o desconocida en " + e.nombre);
                }

                CrearCarpeta(Raiz, "Generados");
                var assetsArmas = CrearFichas<Arma, FichaArma>("Armas", armas, (a, ficha) => a.datos = ficha);
                var assetsHabilidades = CrearFichas<Habilidad, FichaHabilidad>("Habilidades", habilidades, (a, ficha) => a.datos = ficha);
                var assetsElementales = CrearFichas<Elemental, FichaElemental>("Elementales", elementales, (a, ficha) =>
                {
                    a.datos = ficha;
                    a.armaIncorporada = assetsArmas[ficha.arma];
                    a.habilidades = ficha.habilidades.Select(h => assetsHabilidades[h]).ToArray();
                });
                var assetsMejoras = CrearFichas<MejoraTienda, FichaMejoraTienda>("MejorasTienda", mejoras, (a, ficha) => a.datos = ficha);
                var assetsPlacas = CrearFichas<Placa, FichaPlaca>("Placas", placas, (a, ficha) => a.datos = ficha);
                var tipos = CrearSiFalta<TablaDeTipos>(Salida + "/TablaDeTipos.asset", a => a.afinidades = fuente.tipos);
                var estadisticas = CrearSiFalta<Estadisticas>(Salida + "/Estadisticas.asset", a =>
                {
                    a.parametros = fuente.estadisticas;
                    a.pendientes = fuente.pendientes;
                });

                var catalogo = CrearSiFalta<Catalogo>(RutaCatalogo, a =>
                {
                    a.revision = fuente.revision;
                    a.armas = assetsArmas.Values.ToArray();
                    a.habilidades = assetsHabilidades.Values.ToArray();
                    a.elementales = assetsElementales.Values.ToArray();
                    a.mejorasTienda = assetsMejoras.Values.ToArray();
                    a.placas = assetsPlacas.Values.ToArray();
                    a.tablaDeTipos = tipos;
                    a.estadisticas = estadisticas;
                    a.economia = fuente.economia;
                    a.partida = fuente.partida;
                });

                Selection.activeObject = catalogo;
                ValidacionDatosGDD.Validar(catalogo);
            }
            catch (Exception error)
            {
                Debug.LogError("ElementalFPS: generación interrumpida. " + error);
            }
        }

        private static Dictionary<string, T> Indexar<T>(T[] fichas) where T : Ficha
        {
            if (fichas == null) throw new InvalidOperationException("Faltan fichas de " + typeof(T).Name);
            var indice = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
            foreach (var ficha in fichas)
            {
                if (ficha == null || string.IsNullOrWhiteSpace(ficha.nombre))
                    throw new InvalidOperationException("Nombre vacío en " + typeof(T).Name);
                if (ficha.nombre.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0 ||
                    ficha.nombre != ficha.nombre.Trim() || ficha.nombre.EndsWith("."))
                    throw new InvalidOperationException("Nombre de archivo inválido: " + ficha.nombre);
                if (!indice.TryAdd(ficha.nombre, ficha))
                    throw new InvalidOperationException("Nombre duplicado: " + ficha.nombre);
            }
            return indice;
        }

        private static Dictionary<string, TAsset> CrearFichas<TAsset, TFicha>(
            string carpeta, Dictionary<string, TFicha> fichas, Action<TAsset, TFicha> asignar)
            where TAsset : ScriptableObject where TFicha : Ficha
        {
            CrearCarpeta(Salida, carpeta);
            return fichas.ToDictionary(p => p.Key,
                p => CrearSiFalta<TAsset>(Salida + "/" + carpeta + "/" + p.Key + ".asset", a => asignar(a, p.Value)),
                StringComparer.OrdinalIgnoreCase);
        }

        private static void CrearCarpeta(string padre, string nombre)
        {
            if (!AssetDatabase.IsValidFolder(padre + "/" + nombre) &&
                string.IsNullOrEmpty(AssetDatabase.CreateFolder(padre, nombre)))
                throw new InvalidOperationException("No se pudo crear " + padre + "/" + nombre);
        }

        private static T CrearSiFalta<T>(string ruta, Action<T> asignar) where T : ScriptableObject
        {
            var anterior = AssetDatabase.LoadAssetAtPath<T>(ruta);
            if (anterior) return anterior;
            if (AssetDatabase.LoadMainAssetAtPath(ruta) || System.IO.File.Exists(ruta) || System.IO.Directory.Exists(ruta))
                throw new InvalidOperationException("La ruta está ocupada: " + ruta);

            var nuevo = ScriptableObject.CreateInstance<T>();
            asignar(nuevo);
            AssetDatabase.CreateAsset(nuevo, ruta);
            if (!AssetDatabase.Contains(nuevo))
                throw new InvalidOperationException("No se pudo guardar " + ruta);
            return nuevo;
        }
    }
}
