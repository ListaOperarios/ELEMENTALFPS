using UnityEngine;

namespace ElementalFPS.Datos
{
    public sealed class Catalogo : ScriptableObject
    {
        public string revision;
        public Elemental[] elementales;
        public Arma[] armas;
        public Habilidad[] habilidades;
        public MejoraTienda[] mejorasTienda;
        public Placa[] placas;
        public TablaDeTipos tablaDeTipos;
        public Estadisticas estadisticas;
        public Parametro[] economia, partida;
    }
}
