using ElementalFPS.Datos;
using Unity.Netcode;
using UnityEngine;

namespace ElementalFPS.Combate
{
    public sealed class SaludRed : NetworkBehaviour
    {
        private readonly NetworkVariable<float> vida = new();
        private readonly NetworkVariable<float> vidaMaxima = new();
        private readonly NetworkVariable<float> placa = new();
        private readonly NetworkVariable<float> escudo = new();
        private float aislamientoPP;

        public float Vida => vida.Value;
        public float VidaMaxima => vidaMaxima.Value;
        public float PlacaActual => placa.Value;
        public float EscudoActual => escudo.Value;
        public bool Muerto => vidaMaxima.Value > 0f && vida.Value <= 0f;
        internal Elemental Perfil { get; private set; }

        internal void Inicializar(Elemental perfil, CalculoCombate calculo)
        {
            if (!IsServer) return;
            Perfil = perfil;
            vidaMaxima.Value = calculo.VidaMaxima(perfil.datos.vitalidad);
            RestaurarPrueba();
        }

        internal float RecibirImpacto(CalculoCombate calculo, float baseDanio, string tipoAtacante, bool critico,
            float distanciaYZona = 1f)
        {
            if (!IsServer || !Perfil || Muerto) return 0f;

            float elemental = calculo.Parametro("Daño Elemental", "puntos_iniciales");
            float defensa = calculo.Parametro("Defensa", "valor_inicial");
            float danio = calculo.Danio(baseDanio, tipoAtacante, Perfil.datos.tipo, distanciaYZona: distanciaYZona, critico: critico,
                elementalAtacante: elemental, elementalReceptor: elemental, defensaPct: defensa,
                aislamientoPP: placa.Value > 0f ? aislamientoPP : 0f);

            float calculado = danio;
            danio = Absorber(placa, danio);
            danio = Absorber(escudo, danio);
            float aplicadoAVida = Mathf.Min(vida.Value, danio);
            vida.Value -= aplicadoAVida;
            return calculado - danio + aplicadoAVida;
        }

        internal void PrepararProteccion(Placa proteccion, float porcentajeEscudo)
        {
            if (!IsServer || !Perfil || Muerto) return;
            placa.Value = VidaMaxima * proteccion.datos.absorcionVidaMaximaPct / 100f;
            aislamientoPP = proteccion.datos.reduccionElementalRecibidaPP;
            escudo.Value = VidaMaxima * porcentajeEscudo / 100f;
        }

        internal void RestaurarPrueba()
        {
            if (!IsServer || !Perfil) return;
            vida.Value = VidaMaxima;
            placa.Value = 0f;
            escudo.Value = 0f;
            aislamientoPP = 0f;
        }

        private static float Absorber(NetworkVariable<float> reserva, float danio)
        {
            float absorbido = Mathf.Min(reserva.Value, danio);
            reserva.Value -= absorbido;
            return danio - absorbido;
        }
    }
}
