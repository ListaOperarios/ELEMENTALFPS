using System;
using UnityEngine;

namespace ElementalFPS.Datos
{
    [Serializable]
    public sealed class FichaElemental : Ficha
    {
        public string tipo, rol, arma;
        public int vitalidad, vidaMaximaReferenciaPV, versatilidad;
        public float criticoPct;
        public string[] habilidades;
        [TextArea] public string interacciones;
    }

    public sealed class Elemental : ScriptableObject
    {
        public FichaElemental datos;
        public Arma armaIncorporada;
        public Habilidad[] habilidades;
    }
}
