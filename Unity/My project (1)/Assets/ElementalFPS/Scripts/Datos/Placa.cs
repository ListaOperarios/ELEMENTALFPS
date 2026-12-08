using System;
using UnityEngine;

namespace ElementalFPS.Datos
{
    [Serializable]
    public sealed class FichaPlaca : Ficha
    {
        public int costeCreditos;
        public float absorcionVidaMaximaPct, roturaDanioCapacidadPct, reduccionElementalRecibidaPP;
        public string descripcionVisual;
    }

    public sealed class Placa : ScriptableObject
    {
        public FichaPlaca datos;
    }
}
