using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Анализатор выходов одноканального сигнала за допустимый диапазон амплитуд («зашкалы»).
    /// </summary>
    public class SingleChannelRangeAnalyzer
    {
        private readonly float _min;
        private readonly float _max;
        private readonly int _minDuration;

        /// <summary>
        /// Событие: обнаружен участок, где значения выходят за диапазон
        /// [<see cref="_min"/>; <see cref="_max"/>] и длина участка не меньше минимальной.
        /// </summary>
        public event EventHandler<OutOfRangeEventArgs> OutOfRangeDetected;

        /// <summary>
        /// Создаёт анализатор с заданными границами и минимальной длительностью участка.
        /// </summary>
        /// <param name="min">Нижняя граница допустимой амплитуды.</param>
        /// <param name="max">Верхняя граница допустимой амплитуды. Должна быть не меньше <paramref name="min"/>.</param>
        /// <param name="minDurationSamples">Минимальная длина «зашкала» в отсчётах.</param>
        /// <exception cref="ArgumentOutOfRangeException">Если границы или длительность некорректны.</exception>
        public SingleChannelRangeAnalyzer(float min, float max, int minDurationSamples)
        {
            if (max < min)
                throw new ArgumentOutOfRangeException(nameof(max),
                    "Верхняя граница должна быть не меньше нижней.");
            if (minDurationSamples < 1)
                throw new ArgumentOutOfRangeException(nameof(minDurationSamples),
                    "Минимальная длительность участка должна быть не меньше 1 отсчёта.");

            _min = min;
            _max = max;
            _minDuration = minDurationSamples;
        }

        /// <summary>
        /// Просматривает массив отсчётов и вызывает <see cref="OutOfRangeDetected"/>
        /// для каждого найденного участка выхода за диапазон.
        /// </summary>
        /// <param name="data">Массив амплитуд сигнала.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="data"/> равен null.</exception>
        public void Analyze(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            int i = 0;
            while (i < data.Length)
            {
                if (data[i] < _min || data[i] > _max)
                {
                    int start = i;
                    while (i < data.Length && (data[i] < _min || data[i] > _max))
                        i++;

                    int end = i - 1;
                    if (end - start + 1 >= _minDuration)
                        OutOfRangeDetected?.Invoke(this, new OutOfRangeEventArgs(start, end));
                }
                else
                {
                    i++;
                }
            }
        }
    }
}
