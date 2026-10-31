using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Офлайн-фильтр скользящего среднего с симметричным окном.
    /// </summary>
    public static class OfflineFilter
    {
        /// <summary>
        /// Сглаживает массив отсчётов.
        /// </summary>
        /// <param name="data">Входной массив амплитуд.</param>
        /// <param name="windowSize">Размер окна (положительное нечётное число), отсчёты.</param>
        /// <returns>Новый массив той же длины.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="data"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если размер окна некорректен.</exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Размер окна должен быть положительным и нечётным.");

            if (data.Length == 0)
                return new float[0];

            int M = (windowSize - 1) / 2;
            float[] extended = new float[data.Length + 2 * M];

            for (int i = 0; i < M; i++)
                extended[i] = data[0];
            Array.Copy(data, 0, extended, M, data.Length);
            for (int i = 0; i < M; i++)
                extended[M + data.Length + i] = data[data.Length - 1];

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
