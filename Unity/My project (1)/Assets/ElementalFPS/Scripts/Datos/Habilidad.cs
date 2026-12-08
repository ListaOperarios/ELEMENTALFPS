using System;
using UnityEngine;

namespace ElementalFPS.Datos
{
    [Serializable]
    public sealed class FichaHabilidad : Ficha
    {
        public string elemental, clase;
        public int cargasRonda, costeDefinitivaPuntos;
        [TextArea] public string comportamiento;
        public Parametro[] parametros;
        public Pendiente[] pendientes;
    }

    public sealed class Habilidad : ScriptableObject
    {
        public FichaHabilidad datos;
    }
}
