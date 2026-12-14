using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Общие параметры дискретизации сигнала.
    /// </summary>
    public sealed class SamplingParameters
    {
        /// <summary>
        /// Создаёт параметры дискретизации.
        /// </summary>
        /// <param name="samplingRate">Частота квантования, Гц.</param>
        /// <param name="duration">Длительность сигнала, с.</param>
        /// <exception cref="ArgumentOutOfRangeException">Если частота или длительность не положительны.</exception>
        public SamplingParameters(float samplingRate, float duration)
        {
            if (samplingRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(samplingRate),
                    "Частота квантования должна быть положительной.");
            if (duration <= 0)
                throw new ArgumentOutOfRangeException(nameof(duration),
                    "Длительность должна быть положительной.");

            SamplingRate = samplingRate;
            Duration = duration;
        }

        /// <summary>Частота квантования, Гц.</summary>
        public float SamplingRate { get; }

        /// <summary>Длительность сигнала, с.</summary>
        public float Duration { get; }

        /// <summary>Число отсчётов: <c>SamplingRate * Duration</c> с округлением.</summary>
        public int SampleCount => (int)(SamplingRate * Duration + 0.5f);

        /// <summary>
        /// Момент времени отсчёта, с.
        /// </summary>
        /// <param name="index">Индекс отсчёта (начиная с 0).</param>
        public float TimeAt(int index) => index / SamplingRate;
    }
}
