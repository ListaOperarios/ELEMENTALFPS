using System;
using ElementalFPS.Datos;
using UnityEngine;

namespace ElementalFPS.Combate
{
    internal sealed class CalculoCombate
    {
        private readonly Catalogo catalogo;

        internal CalculoCombate(Catalogo catalogo) => this.catalogo = catalogo;

        internal float Parametro(string entidad, string clave)
        {
            foreach (var p in catalogo.estadisticas.parametros)
                if (p.entidad == entidad && p.clave == clave)
                    return p.valor;

            throw new InvalidOperationException($"Falta el parámetro {entidad}/{clave}.");
        }

        internal float VidaMaxima(float vitalidad) =>
            Parametro("Vitalidad", "puntos_base_formula") + vitalidad * Parametro("Vitalidad", "vida_por_punto");

        internal float Velocidad(float baseMovimiento, float versatilidad, float bonoPct = 0f)
        {
            float cambio = (versatilidad - Parametro("Versatilidad", "referencia")) *
                Parametro("Versatilidad", "velocidad_por_punto") + bonoPct;
            return baseMovimiento * (1f + Mathf.Min(cambio, Parametro("Movimiento", "tope_bonificacion_total")) / 100f);
        }

        internal float TiempoRecarga(float segundos, float versatilidad, float reduccionPct = 0f)
        {
            float cambio = (versatilidad - Parametro("Versatilidad", "referencia")) *
                Parametro("Versatilidad", "tiempo_recarga_por_punto") - reduccionPct;
            return segundos * (1f + Mathf.Max(cambio, -Parametro("Recarga", "reduccion_total_maxima")) / 100f);
        }

        // La resolución de cada arma elegirá el factor de distancia/zona y la unidad de tirada.
        internal float Danio(float danioBase, string atacante, string receptor, float fuerzaPct = 0f,
            float distanciaYZona = 1f, bool critico = false, float elementalAtacante = 0f,
            float elementalReceptor = 0f, float defensaPct = 0f, float aislamientoPP = 0f)
        {
            var cruce = Array.Find(catalogo.tablaDeTipos.afinidades,
                a => a.atacante == atacante && a.receptor == receptor);
            if (cruce == null) throw new InvalidOperationException($"Falta afinidad {atacante}/{receptor}.");

            float afinidad = cruce.multiplicador;
            if (afinidad > 1f) afinidad += elementalAtacante / 100f;
            if (cruce.multiplicador != 1f) afinidad -= (elementalReceptor + aislamientoPP) / 100f;
            afinidad = Mathf.Max(Parametro("Afinidad", "multiplicador_minimo"), afinidad);
            float defensa = Mathf.Min(defensaPct, Parametro("Defensa", "reduccion_maxima"));
            float factorCritico = critico ? 1f + Parametro("Crítico", "daño_adicional") / 100f : 1f;

            return Mathf.Max(0f, danioBase * (1f + fuerzaPct / 100f) * distanciaYZona *
                factorCritico * afinidad * (1f - defensa / 100f));
        }

        internal bool EsCritico(float probabilidadPct, float tiradaUnitaria) =>
            tiradaUnitaria < Mathf.Clamp(probabilidadPct, 0f, Parametro("Crítico", "tope_compras_normales")) / 100f;

        internal float FactorDistanciaArmaDeBala(float distancia, float alcanceOptimo)
        {
            float finCaida = alcanceOptimo * Parametro("Armas de bala", "caida_lineal_hasta_multiplo_alcance_optimo");
            float minimo = Parametro("Armas de bala", "daño_minimo_por_distancia") / 100f;
            return Mathf.Lerp(1f, minimo, Mathf.InverseLerp(alcanceOptimo, finCaida, distancia));
        }
    }
}
