using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Данные события обнаружения маркера пересечения порога.
    /// </summary>
    public sealed class MarkerDetectedEventArgs : EventArgs
    {
        /// <summary>
        /// Создаёт аргументы события.
        /// </summary>
        /// <param name="signal">Сигнал, в котором найден маркер.</param>
        /// <param name="marker">Найденный маркер.</param>
        /// <exception cref="ArgumentNullException">
        /// Если <paramref name="signal"/> или <paramref name="marker"/> равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если индекс маркера не меньше длины <c>Signal.Data</c>.
        /// </exception>
        public MarkerDetectedEventArgs(SingleChannelSignal signal, SignalMarker marker)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (marker == null)
                throw new ArgumentNullException(nameof(marker));
            if (marker.SampleIndex >= signal.Data.Length)
                throw new ArgumentOutOfRangeException(nameof(marker),
                    "Индекс маркера выходит за пределы сигнала.");

            Signal = signal;
            Marker = marker;
            Time = marker.SampleIndex / signal.Frequency;
            Value = signal.Data[marker.SampleIndex];
        }

        /// <summary>Сигнал, в котором найден маркер.</summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>Найденный маркер.</summary>
        public SignalMarker Marker { get; }

        /// <summary>Момент времени отсчёта, с.</summary>
        public float Time { get; }

        /// <summary>Значение сигнала в отсчёте маркера.</summary>
        public float Value { get; }
    }
}
