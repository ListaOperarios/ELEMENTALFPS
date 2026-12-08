using System;
using UnityEngine;

namespace ElementalFPS.Datos
{
    [Serializable]
    public sealed class FichaMejoraTienda : Ficha
    {
        public string gama, descripcionVisual;
        public int costeCreditos;
        public Parametro modificador;
    }

    public sealed class MejoraTienda : ScriptableObject
    {
        public FichaMejoraTienda datos;
    }
}
