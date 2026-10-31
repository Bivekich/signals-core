using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Ресамплинг сигнала линейной интерполяцией.
    /// </summary>
    public static class Resampler
    {
        /// <summary>
        /// Пересчитывает сигнал на новую частоту квантования.
        /// </summary>
        /// <param name="signal">Исходный сигнал.</param>
        /// <param name="newFrequency">Новая частота, Гц.</param>
        /// <returns>Новый сигнал на частоте <paramref name="newFrequency"/>.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="signal"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если <paramref name="newFrequency"/> ≤ 0.</exception>
        public static SingleChannelSignal Resample(SingleChannelSignal signal, float newFrequency)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (newFrequency <= 0)
                throw new ArgumentOutOfRangeException(nameof(newFrequency),
                    "Новая частота должна быть положительной.");

            float[] x = signal.Data;
            float f = signal.Frequency;
            int N = x.Length;

            if (N == 0)
                return new SingleChannelSignal(new float[0], newFrequency);
            if (N == 1)
                return new SingleChannelSignal(new[] { x[0] }, newFrequency);

            int newCount = (int)Math.Floor((N - 1) * (double)newFrequency / f + 1e-6) + 1;
            float[] y = new float[newCount];

            for (int j = 0; j < newCount; j++)
            {
                double p = j * (double)f / newFrequency;
                int k = (int)Math.Floor(p);
                if (k >= N - 1)
                {
                    y[j] = x[N - 1];
                }
                else
                {
                    double alpha = p - k;
                    y[j] = (float)(x[k] + alpha * (x[k + 1] - x[k]));
                }
            }

            return new SingleChannelSignal(y, newFrequency);
        }
    }
}
