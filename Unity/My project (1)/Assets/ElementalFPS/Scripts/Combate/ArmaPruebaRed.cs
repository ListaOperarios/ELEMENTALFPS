using System;
using Unity.Netcode;
using UnityEngine;

namespace ElementalFPS.Combate
{
    public sealed class ArmaPruebaRed : NetworkBehaviour
    {
        [SerializeField, Range(0f, 10f)] private float dispersionEscopeta = 3f;
        private readonly NetworkVariable<int> cargador = new();
        private readonly NetworkVariable<int> reserva = new();
        private readonly NetworkVariable<int> impactos = new();
        private readonly NetworkVariable<bool> recargando = new();
        private readonly NetworkVariable<bool> automatica = new();
        private float danoVisible;
        private bool criticoVisible;
        private float ocultarDanoEn;
        private SaludRed salud;
        private RondaJugadorRed ronda;
        private CalculoCombate calculo;
        private MunicionArma municion;
        private Datos.FichaArma arma;
        private int proyectiles;
        private float dispersion;
        internal bool Automatica => automatica.Value;

        internal string Estado => $"{cargador.Value}/{reserva.Value} · Impactos: {impactos.Value}" +
            (recargando.Value ? " · Recargando" : "");

        internal void Inicializar(SaludRed jugador, CalculoCombate reglas)
        {
            if (!IsServer) return;
            salud = jugador;
            ronda = GetComponent<RondaJugadorRed>();
            calculo = reglas;
            arma = salud.Perfil.armaIncorporada.datos;
            automatica.Value = arma.nombre == "Ametralladora pesada";
            var perdigones = Array.Find(arma.parametros ?? Array.Empty<Datos.Parametro>(), p => p.clave == "perdigones");
            proyectiles = perdigones == null ? 1 : (int)perdigones.valor;
            dispersion = proyectiles > 1 ? Mathf.Tan(dispersionEscopeta * Mathf.Deg2Rad) : 0f;
            Restaurar();
        }

        internal void Restaurar()
        {
            if (!IsServer || arma == null) return;
            municion = new MunicionArma(arma.cargadorDisparos, arma.reservaDisparos, arma.cadenciaDisparosS,
                calculo.TiempoRecarga(arma.recargaS, salud.Perfil.datos.versatilidad));
            impactos.Value = 0;
            PublicarMunicion();
        }

        private void Update()
        {
            if (!IsSpawned || !IsServer || municion == null || !municion.Recargando || salud.Muerto) return;
            municion.Actualizar(Time.timeAsDouble);
            PublicarMunicion();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        internal void PedirRecargaRpc()
        {
            if (!IsServer || municion == null || salud.Muerto || (ronda && !ronda.PermiteCombate)) return;
            municion.IntentarRecargar(Time.timeAsDouble);
            PublicarMunicion();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        internal void PedirDisparoRpc(float giro, float inclinacion)
        {
            if (!IsServer || municion == null || salud.Muerto || (ronda && !ronda.PermiteCombate) ||
                !float.IsFinite(giro) || !float.IsFinite(inclinacion)) return;
            bool disparado = municion.IntentarDisparar(Time.timeAsDouble, 1);
            PublicarMunicion();
            if (!disparado) return;

            var orientacion = Quaternion.Euler(Mathf.Clamp(inclinacion, -85f, 85f), Mathf.Repeat(giro, 360f), 0f);
            Vector3 origen = transform.position + Vector3.up * 1.65f;
            bool criticoCorporal = calculo.EsCritico(salud.Perfil.datos.criticoPct, UnityEngine.Random.value);
            int total = 0;
            float danoTotal = 0f;
            bool algunCritico = false;
            for (int i = 0; i < proyectiles; i++)
            {
                var variacion = UnityEngine.Random.insideUnitCircle * dispersion;
                var direccion = orientacion * new Vector3(variacion.x, variacion.y, 1f).normalized;
                if (!ResolverImpacto(origen, direccion, criticoCorporal, out float dano, out bool critico)) continue;
                total++;
                danoTotal += dano;
                algunCritico |= critico && dano > 0f;
            }
            impactos.Value = total;
            if (total > 0) MostrarDanoRpc(danoTotal, algunCritico);
        }

        [Rpc(SendTo.Owner)]
        private void MostrarDanoRpc(float dano, bool critico)
        {
            danoVisible = dano;
            criticoVisible = critico;
            ocultarDanoEn = Time.unscaledTime + 0.8f;
        }

        private void OnGUI()
        {
            if (!IsSpawned || !IsOwner || Time.unscaledTime >= ocultarDanoEn) return;
            var estilo = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = criticoVisible ? 25 : 21,
                fontStyle = criticoVisible ? FontStyle.Bold : FontStyle.Normal
            };
            estilo.normal.textColor = criticoVisible ? new Color(1f, 0.75f, 0.2f) : Color.white;
            var rect = new Rect(Screen.width / 2f - 85f, Screen.height / 2f - 64f, 170f, 36f);
            GUI.Label(rect, Mathf.RoundToInt(danoVisible).ToString(), estilo);
        }

        private bool ResolverImpacto(Vector3 origen, Vector3 direccion, bool criticoCorporal, out float dano, out bool critico)
        {
            dano = 0f;
            critico = false;
            var cruces = Physics.RaycastAll(origen, direccion, Mathf.Infinity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            RaycastHit primero = default;
            float distancia = float.PositiveInfinity;
            foreach (var cruce in cruces)
            {
                if (cruce.collider.transform.IsChildOf(transform) || cruce.distance >= distancia) continue;
                primero = cruce;
                distancia = cruce.distance;
            }

            if (!primero.collider) return false;
            var objetivo = primero.collider.GetComponentInParent<SaludRed>();
            if (!objetivo || !objetivo.Perfil || objetivo.Muerto) return false;
            bool cabeza = arma.tieneMultiplicadorCabeza && primero.point.y - objetivo.transform.position.y >= 1.5f;
            float factor = calculo.FactorDistanciaArmaDeBala(distancia, arma.alcanceOptimoM) *
                (cabeza ? arma.multiplicadorCabeza : 1f);
            critico = !cabeza && criticoCorporal;
            dano = objetivo.RecibirImpacto(calculo, arma.danioBasePV, salud.Perfil.datos.tipo, critico, factor);
            return true;
        }

        private void PublicarMunicion()
        {
            cargador.Value = municion.Cargador;
            reserva.Value = municion.Reserva;
            recargando.Value = municion.Recargando;
        }
    }
}
