using System;
using Unity.Netcode;

namespace ElementalFPS.Combate
{
    internal enum FaseRonda : byte { Libre, Espera, Preparacion, Combate, Cierre, Final }

    internal struct EstadoRonda : INetworkSerializable, IEquatable<EstadoRonda>
    {
        public FaseRonda Fase;
        public int Numero, EquipoA, EquipoB, Ganador;
        public bool Ataca;
        public double Hasta;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Fase);
            serializer.SerializeValue(ref Numero);
            serializer.SerializeValue(ref EquipoA);
            serializer.SerializeValue(ref EquipoB);
            serializer.SerializeValue(ref Ganador);
            serializer.SerializeValue(ref Ataca);
            serializer.SerializeValue(ref Hasta);
        }

        public bool Equals(EstadoRonda otro) =>
            Fase == otro.Fase && Numero == otro.Numero && EquipoA == otro.EquipoA &&
            EquipoB == otro.EquipoB && Ganador == otro.Ganador && Ataca == otro.Ataca && Hasta == otro.Hasta;
    }

    public sealed class RondaJugadorRed : NetworkBehaviour
    {
        private readonly NetworkVariable<EstadoRonda> estado = new();
        internal EstadoRonda Estado => estado.Value;
        internal bool PermiteCombate => Estado.Fase == FaseRonda.Libre || Estado.Fase == FaseRonda.Combate;

        internal void Publicar(EstadoRonda nuevo)
        {
            if (IsServer && IsSpawned) estado.Value = nuevo;
        }
    }
}
