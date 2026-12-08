using System;
using UnityEngine;

namespace ElementalFPS.Datos
{
    [Serializable]
    public sealed class FichaArma : Ficha
    {
        public string elemental;
        public float danioBasePV, cadenciaDisparosS, apuntadoS, recargaS, alcanceOptimoM;
        public int cargadorDisparos, reservaDisparos;
        public bool tieneMultiplicadorCabeza;
        public float multiplicadorCabeza;
        public Parametro[] parametros;
        public Pendiente[] pendientes;
    }

    public sealed class Arma : ScriptableObject
    {
        public FichaArma datos;
    }
}
