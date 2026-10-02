using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Онлайн-фильтр скользящего среднего: использует только прошлые отсчёты.
    /// Состояние (буфер) сохраняется между вызовами <see cref="Filter"/>.
    /// </summary>
    public class OnlineFilter
    {
        private readonly int _windowSize;
        private readonly Queue<float> _buffer;

        /// <summary>
        /// Создаёт онлайн-фильтр с заданным размером окна.
        /// </summary>
        /// <param name="windowSize">Размер окна усреднения в отсчётах. Должен быть положительным.</param>
        /// <exception cref="ArgumentOutOfRangeException">Если размер окна не положителен.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize < 1)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Размер окна должен быть положительным.");

            _windowSize = windowSize;
            _buffer = new Queue<float>();
        }

        /// <summary>
        /// Сглаживает очередной кусок данных с учётом накопленного буфера.
        /// </summary>
        /// <param name="data">Кусок входных отсчётов амплитуды.</param>
        /// <returns>Сглаженный кусок той же длины.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="data"/> равен null.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            float[] result = new float[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                _buffer.Enqueue(data[i]);
                if (_buffer.Count > _windowSize)
                    _buffer.Dequeue();

                float sum = 0;
                foreach (float v in _buffer)
                    sum += v;

                result[i] = sum / _windowSize;
            }

            return result;
        }
    }
}
