using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Онлайн-фильтр скользящего среднего на циклическом буфере со скользящей суммой.
    /// Отсчёты с отрицательными индексами равны первому отсчёту сигнала.
    /// </summary>
    public class OnlineFilter
    {
        private readonly int _windowSize;
        private CircularBuffer<float> _buffer;
        private double _sum;
        private bool _started;

        /// <summary>
        /// Создаёт онлайн-фильтр.
        /// </summary>
        /// <param name="windowSize">Размер окна в отсчётах (положительное число).</param>
        /// <exception cref="ArgumentOutOfRangeException">Если размер окна не положителен.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Размер окна должен быть положительным.");

            _windowSize = windowSize;
            _buffer = new CircularBuffer<float>(windowSize);
            _sum = 0;
            _started = false;
        }

        /// <summary>
        /// Сглаживает очередной кусок данных с учётом накопленного состояния.
        /// </summary>
        /// <param name="data">Кусок отсчётов.</param>
        /// <returns>Новый массив той же длины.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="data"/> равен null.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (data.Length == 0)
                return new float[0];

            float[] result = new float[data.Length];
            for (int i = 0; i < data.Length; i++)
                result[i] = ProcessSample(data[i]);
            return result;
        }

        /// <summary>
        /// Сбрасывает состояние: следующий вызов <see cref="Filter"/> начинает новый сигнал.
        /// </summary>
        public void Reset()
        {
            _buffer.Clear();
            _sum = 0;
            _started = false;
        }

        private float ProcessSample(float x)
        {
            if (!_started)
            {
                _started = true;
                for (int k = 0; k < _windowSize - 1; k++)
                    _buffer.Add(x);
                _sum = (_windowSize - 1) * (double)x;
            }

            if (_buffer.IsFull)
                _sum -= _buffer[0];

            _buffer.Add(x);
            _sum += x;

            return (float)(_sum / _windowSize);
        }
    }
}
