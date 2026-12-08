using System;

namespace ElementalFPS.Datos
{
    [Serializable]
    public class Ficha
    {
        public string nombre;
    }

    [Serializable]
    public sealed class Parametro
    {
        public string entidad, clave, unidad, estado;
        public float valor;
    }

    [Serializable]
    public sealed class Pendiente
    {
        public string clave, estado;
    }
}
