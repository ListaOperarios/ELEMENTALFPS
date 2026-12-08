using System;
using UnityEngine;

namespace ElementalFPS.Datos
{
    [Serializable]
    public sealed class Afinidad
    {
        public string atacante, receptor;
        public float multiplicador;
    }

    public sealed class TablaDeTipos : ScriptableObject
    {
        public Afinidad[] afinidades;
    }
}
