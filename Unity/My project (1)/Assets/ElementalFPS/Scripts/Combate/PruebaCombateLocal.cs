using System;
using ElementalFPS.Datos;
using Unity.Netcode;
using UnityEngine;

namespace ElementalFPS.Combate
{
    public sealed class PruebaCombateLocal : MonoBehaviour
    {
        [SerializeField] private Catalogo catalogo;
        private NetworkManager red;
        private CalculoCombate calculo;
        private Elemental prisma, ignio;
        private Placa aislante;
        private float escudoArbol;
        private float danioPrueba;

        private void Awake()
        {
            red = GetComponent<NetworkManager>();
            if (!catalogo) return;

            calculo = new CalculoCombate(catalogo);
            prisma = Array.Find(catalogo.elementales, e => e.datos.nombre == "Prisma");
            ignio = Array.Find(catalogo.elementales, e => e.datos.nombre == "Ignio");
            aislante = Array.Find(catalogo.placas, p => p.datos.nombre == "Aislante");
            var arbol = Array.Find(catalogo.habilidades, h => h.datos.nombre == "Árbol de Sol");
            escudoArbol = Array.Find(arbol.datos.parametros, p => p.clave == "escudo_vida_maxima").valor;
            danioPrueba = prisma.armaIncorporada.datos.danioBasePV;
        }

        private void Update()
        {
            if (!red || !red.IsServer || !prisma || !ignio) return;

            foreach (var cliente in red.ConnectedClientsList)
            {
                if (!cliente.PlayerObject || !cliente.PlayerObject.TryGetComponent<SaludRed>(out var salud) || salud.Perfil) continue;
                salud.Inicializar(cliente.ClientId == NetworkManager.ServerClientId ? prisma : ignio, calculo);
                if (salud.TryGetComponent<ArmaPruebaRed>(out var arma)) arma.Inicializar(salud, calculo);
            }
        }

        private void OnGUI()
        {
            if (!red || !red.IsListening) return;
            if (TryGetComponent<PruebaRondasLocal>(out var rondas) && rondas.enabled) return;
            GUILayout.BeginArea(new Rect(12, 150, 390, 310), GUI.skin.box);
            var jugador = red.LocalClient?.PlayerObject;
            if (jugador && jugador.TryGetComponent<SaludRed>(out var local))
            {
                Mostrar(red.IsHost ? "Prisma · Agua" : "Ignio · Fuego", local);
                if (jugador.TryGetComponent<ArmaPruebaRed>(out var arma))
                    GUILayout.Label("Clic izquierdo · R · " + arma.Estado);
            }

            if (red.IsHost)
            {
                SaludRed remoto = null;
                foreach (var cliente in red.ConnectedClientsList)
                    if (cliente.ClientId != NetworkManager.ServerClientId && cliente.PlayerObject)
                        remoto = cliente.PlayerObject.GetComponent<SaludRed>();

                if (remoto && remoto.VidaMaxima > 0f) ControlesHost(remoto);
                else GUILayout.Label("Esperando a Ignio (Player 2).");
            }
            GUILayout.EndArea();
        }

        private void ControlesHost(SaludRed remoto)
        {
            Mostrar("Ignio · Fuego", remoto);
            GUILayout.Label($"Impacto de prueba: {danioPrueba:0.##} PV de base");
            if (GUILayout.Button("Agua → Fuego")) remoto.RecibirImpacto(calculo, danioPrueba, "Agua", false);
            if (GUILayout.Button("Tierra → Fuego (neutro)")) remoto.RecibirImpacto(calculo, danioPrueba, "Tierra", false);
            if (GUILayout.Button("Naturaleza → Fuego")) remoto.RecibirImpacto(calculo, danioPrueba, "Naturaleza", false);
            if (GUILayout.Button("Agua → Fuego (crítico forzado)")) remoto.RecibirImpacto(calculo, danioPrueba, "Agua", true);
            if (GUILayout.Button("Equipar placa aislante y escudo")) remoto.PrepararProteccion(aislante, escudoArbol);
            if (GUILayout.Button("Restaurar vida y munición de ambos"))
            {
                foreach (var cliente in red.ConnectedClientsList)
                {
                    if (!cliente.PlayerObject) continue;
                    if (cliente.PlayerObject.TryGetComponent<SaludRed>(out var vida)) vida.RestaurarPrueba();
                    if (cliente.PlayerObject.TryGetComponent<ArmaPruebaRed>(out var arma)) arma.Restaurar();
                }
            }
        }

        private static void Mostrar(string nombre, SaludRed salud) =>
            GUILayout.Label($"{nombre} · PV {salud.Vida:0.##}/{salud.VidaMaxima:0.##} · Placa {salud.PlacaActual:0.##} · Escudo {salud.EscudoActual:0.##}");
    }
}
