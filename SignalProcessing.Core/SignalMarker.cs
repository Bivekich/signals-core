using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Маркер пересечения порога: индекс отсчёта и направление.
    /// </summary>
    public sealed class SignalMarker
    {
        /// <summary>
        /// Создаёт маркер.
        /// </summary>
        /// <param name="sampleIndex">Индекс отсчёта (начиная с 0).</param>
        /// <param name="direction">Направление пересечения.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если индекс отрицателен или <paramref name="direction"/> не является значением
        /// перечисления <see cref="CrossingDirection"/>.
        /// </exception>
        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex),
                    "Индекс отсчёта не должен быть отрицательным.");
            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction),
                    "Недопустимое направление пересечения.");

            SampleIndex = sampleIndex;
            Direction = direction;
        }

        /// <summary>Индекс отсчёта (начиная с 0).</summary>
        public int SampleIndex { get; }

        /// <summary>Направление пересечения порога.</summary>
        public CrossingDirection Direction { get; }
    }
}
