using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Офлайн-фильтр скользящего среднего: окно симметрично относительно текущей точки
    /// (используются отсчёты и слева, и справа). Края дополняются крайними значениями.
    /// </summary>
    public static class OfflineFilter
    {
        /// <summary>
        /// Сглаживает массив отсчётов скользящим средним.
        /// </summary>
        /// <param name="data">Входной массив амплитуд.</param>
        /// <param name="windowSize">Размер окна усреднения в отсчётах (должен быть положительным нечётным числом).</param>
        /// <returns>Сглаженный массив той же длины, что и <paramref name="data"/>.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="data"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если размер окна некорректен.</exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (windowSize < 1)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Размер окна должен быть положительным.");
            if (windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Размер окна офлайн-фильтра должен быть нечётным.");

            int M = (windowSize - 1) / 2;
            float[] extended = new float[data.Length + 2 * M];

            for (int i = 0; i < M; i++)
                extended[i] = data.Length > 0 ? data[0] : 0;

            if (data.Length > 0)
                Array.Copy(data, 0, extended, M, data.Length);

            for (int i = 0; i < M; i++)
                extended[M + data.Length + i] = data.Length > 0 ? data[data.Length - 1] : 0;

            float[] result = new float[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                float sum = 0;
                for (int j = i; j < i + windowSize; j++)
                    sum += extended[j];
                result[i] = sum / windowSize;
            }

            return result;
        }
    }
}
