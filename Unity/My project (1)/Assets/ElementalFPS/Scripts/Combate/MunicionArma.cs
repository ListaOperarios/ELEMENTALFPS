using System;

namespace ElementalFPS.Combate
{
    // Tiempo y munición pertenecen al host. La entrada remota solo pide acciones.
    internal sealed class MunicionArma
    {
        private readonly int capacidad;
        private readonly double intervaloDisparo;
        private readonly double duracionRecarga;
        private double siguienteDisparo;
        private double finRecarga;

        internal int Cargador { get; private set; }
        internal int Reserva { get; private set; }
        internal bool Recargando { get; private set; }

        internal MunicionArma(int capacidad, int reserva, double cadencia, double duracionRecarga)
        {
            if (capacidad <= 0) throw new ArgumentOutOfRangeException(nameof(capacidad));
            if (reserva < 0) throw new ArgumentOutOfRangeException(nameof(reserva));
            if (!(cadencia > 0) || double.IsInfinity(cadencia))
                throw new ArgumentOutOfRangeException(nameof(cadencia));
            if (!(duracionRecarga > 0) || double.IsInfinity(duracionRecarga))
                throw new ArgumentOutOfRangeException(nameof(duracionRecarga));

            this.capacidad = capacidad;
            intervaloDisparo = 1d / cadencia;
            this.duracionRecarga = duracionRecarga;
            Cargador = capacidad;
            Reserva = reserva;
        }

        internal bool IntentarDisparar(double ahora, int consumo)
        {
            Actualizar(ahora);
            if (Recargando || ahora < siguienteDisparo || consumo <= 0 || Cargador < consumo)
                return false;

            Cargador -= consumo;
            siguienteDisparo = ahora + intervaloDisparo;
            return true;
        }

        internal bool IntentarRecargar(double ahora)
        {
            Actualizar(ahora);
            if (Recargando || Cargador == capacidad || Reserva == 0) return false;

            Recargando = true;
            finRecarga = ahora + duracionRecarga;
            return true;
        }

        internal void Actualizar(double ahora)
        {
            if (!Recargando || ahora < finRecarga) return;

            int transferida = Math.Min(capacidad - Cargador, Reserva);
            Cargador += transferida;
            Reserva -= transferida;
            Recargando = false;
        }
    }
}
