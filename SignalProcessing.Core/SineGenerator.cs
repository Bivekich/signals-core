using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор синусоиды: y = amplitude · sin(2π / period · (t − phase)).
    /// </summary>
    public sealed class SineGenerator : ISignalGenerator
    {
        private readonly float _period;
        private readonly float _phase;
        private readonly float _amplitude;

        /// <summary>
        /// Создаёт генератор синусоиды.
        /// </summary>
        /// <param name="period">Период, с (строго положительный).</param>
        /// <param name="phase">Фаза (сдвиг), с.</param>
        /// <param name="amplitude">Амплитуда (масштабирующий коэффициент).</param>
        /// <exception cref="ArgumentOutOfRangeException">Если период не положителен.</exception>
        public SineGenerator(float period, float phase, float amplitude)
        {
            if (period <= 0)
                throw new ArgumentOutOfRangeException(nameof(period),
                    "Период синусоиды должен быть строго положительным.");

            _period = period;
            _phase = phase;
            _amplitude = amplitude;
        }

        /// <inheritdoc />
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            int n = sampling.SampleCount;
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = sampling.TimeAt(i);
                data[i] = _amplitude * (float)Math.Sin(2 * Math.PI / _period * (t - _phase));
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
