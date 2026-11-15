using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор белого шума на отрезке [−range, range].
    /// </summary>
    public sealed class NoiseGenerator : ISignalGenerator
    {
        private readonly float _range;
        private readonly Func<Random> _randomFactory;

        /// <summary>
        /// Создаёт генератор шума.
        /// </summary>
        /// <param name="range">Размах R (≥ 0).</param>
        /// <param name="randomFactory">Фабрика ГПСЧ; null — <c>() => new Random()</c>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Если размах отрицателен.</exception>
        public NoiseGenerator(float range, Func<Random> randomFactory = null)
        {
            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range),
                    "Размах шума не должен быть отрицательным.");

            _range = range;
            _randomFactory = randomFactory ?? (() => new Random());
        }

        /// <inheritdoc />
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            Random random = _randomFactory();
            int n = sampling.SampleCount;
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
                data[i] = (float)(random.NextDouble() * 2 * _range - _range);

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
