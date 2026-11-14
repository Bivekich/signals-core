using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор прямой: y = k · t + b.
    /// </summary>
    public sealed class LineGenerator : ISignalGenerator
    {
        private readonly float _k;
        private readonly float _b;

        /// <summary>
        /// Создаёт генератор прямой.
        /// </summary>
        /// <param name="k">Наклон.</param>
        /// <param name="b">Свободный член.</param>
        public LineGenerator(float k, float b)
        {
            _k = k;
            _b = b;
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
                data[i] = _k * t + _b;
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
