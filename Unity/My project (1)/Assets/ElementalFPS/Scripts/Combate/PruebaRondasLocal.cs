using System;
using ElementalFPS.Datos;
using ElementalFPS.Red;
using Unity.Netcode;
using UnityEngine;

namespace ElementalFPS.Combate
{
    public sealed class PruebaRondasLocal : MonoBehaviour
    {
        [SerializeField] private Catalogo catalogo;
        private NetworkManager red;
        private FaseRonda fase = FaseRonda.Espera;
        private int ronda, puntosA, puntosB, ganador;
        private int atacante = 1;
        private double vence;
        private float preparacion, combate, cierre;
        private int paraGanar, cambioDeLado, maxRondas;

        private void Awake()
        {
            red = GetComponent<NetworkManager>();
            preparacion = Parametro("Compra", "duracion");
            combate = Parametro("Combate", "duracion_antes_del_plantado");
            cierre = Parametro("Cierre", "duracion");
            paraGanar = (int)Parametro("Partida", "rondas_para_ganar");
            cambioDeLado = (int)Parametro("Partida", "cambio_de_lado_despues_de");
            maxRondas = (int)Parametro("Partida", "rondas_maximas");
        }

        private float Parametro(string entidad, string clave)
        {
            var dato = Array.Find(catalogo.partida, p => p.entidad == entidad && p.clave == clave);
            if (dato == null) throw new InvalidOperationException($"Falta el parámetro {entidad}/{clave}.");
            return dato.valor;
        }

        private void Update()
        {
            if (!red.IsServer)
            {
                if (ronda != 0) ReiniciarMarcador();
                return;
            }

            SaludRed a = null, b = null;
            foreach (var cliente in red.ConnectedClientsList)
            {
                if (!cliente.PlayerObject || !cliente.PlayerObject.TryGetComponent<SaludRed>(out var salud) || !salud.Perfil) continue;
                if (cliente.ClientId == NetworkManager.ServerClientId) a = salud;
                else b = salud;
            }

            var ahora = red.ServerTime.Time;
            if (!a || !b)
                ReiniciarMarcador();
            else
                Avanzar(a, b, ahora);

            foreach (var cliente in red.ConnectedClientsList)
            {
                if (!cliente.PlayerObject || !cliente.PlayerObject.TryGetComponent<RondaJugadorRed>(out var jugador)) continue;
                int equipo = cliente.ClientId == NetworkManager.ServerClientId ? 1 : 2;
                jugador.Publicar(new EstadoRonda
                {
                    Fase = fase, Numero = ronda, EquipoA = puntosA, EquipoB = puntosB,
                    Ganador = ganador, Ataca = equipo == atacante, Hasta = vence
                });
            }
        }

        private void Avanzar(SaludRed a, SaludRed b, double ahora)
        {
            switch (fase)
            {
                case FaseRonda.Espera:
                    NuevaRonda(a, b, ahora);
                    break;
                case FaseRonda.Preparacion when ahora >= vence:
                    fase = FaseRonda.Combate;
                    vence = ahora + combate;
                    break;
                case FaseRonda.Combate:
                    int defensor = 3 - atacante;
                    if (ahora >= vence || (atacante == 1 ? a.Muerto : b.Muerto))
                        TerminarRonda(defensor, ahora);
                    else if (defensor == 1 ? a.Muerto : b.Muerto)
                        TerminarRonda(atacante, ahora);
                    break;
                case FaseRonda.Cierre when ahora >= vence:
                    if (puntosA >= paraGanar || puntosB >= paraGanar || ronda >= maxRondas)
                        fase = FaseRonda.Final;
                    else
                        NuevaRonda(a, b, ahora);
                    break;
            }
        }

        private void NuevaRonda(SaludRed a, SaludRed b, double ahora)
        {
            ronda++;
            if (ronda == cambioDeLado + 1) atacante = 3 - atacante;
            if (ronda == maxRondas && puntosA == puntosB) atacante = UnityEngine.Random.Range(1, 3);

            ganador = 0;
            fase = FaseRonda.Preparacion;
            vence = ahora + preparacion;
            RestaurarJugador(a, atacante == 1);
            RestaurarJugador(b, atacante == 2);
        }

        private static void RestaurarJugador(SaludRed jugador, bool ataca)
        {
            jugador.RestaurarPrueba();
            jugador.GetComponent<ArmaPruebaRed>().Restaurar();
            jugador.GetComponent<JugadorRedLocal>().ColocarParaRonda(
                new Vector3(ataca ? -2f : 2f, 0f, ataca ? -3f : 3f),
                ataca ? 25f : 205f);
        }

        private void TerminarRonda(int equipo, double ahora)
        {
            ganador = equipo;
            if (equipo == 1) puntosA++;
            else puntosB++;
            fase = FaseRonda.Cierre;
            vence = ahora + cierre;
        }

        private void ReiniciarMarcador()
        {
            fase = FaseRonda.Espera;
            ronda = puntosA = puntosB = ganador = 0;
            vence = 0;
            atacante = 1;
        }

        private void OnGUI()
        {
            if (!red.IsListening) return;
            var objeto = red.LocalClient?.PlayerObject;
            if (!objeto || !objeto.TryGetComponent<RondaJugadorRed>(out var jugador)) return;
            var estado = jugador.Estado;
            GUILayout.BeginArea(new Rect(12, 150, 360, 140), GUI.skin.box);
            GUILayout.Label($"Prisma {estado.EquipoA} — {estado.EquipoB} Ignio");
            if (estado.Fase <= FaseRonda.Espera)
                GUILayout.Label("Esperando a los dos jugadores");
            else
            {
                GUILayout.Label($"Ronda {estado.Numero} · {(estado.Ataca ? "Ataque" : "Defensa")} · {estado.Fase}");
                if (estado.Fase != FaseRonda.Final)
                    GUILayout.Label($"{Math.Max(0, Math.Ceiling(estado.Hasta - red.ServerTime.Time))} s");
                if (estado.Ganador != 0)
                    GUILayout.Label($"Gana {(estado.Ganador == 1 ? "Prisma" : "Ignio")}");
                var salud = objeto.GetComponent<SaludRed>();
                GUILayout.Label($"PV: {salud.Vida:0.##}/{salud.VidaMaxima:0.##}");
                GUILayout.Label(objeto.GetComponent<ArmaPruebaRed>().Estado);
            }
            GUILayout.EndArea();
        }
    }
}
