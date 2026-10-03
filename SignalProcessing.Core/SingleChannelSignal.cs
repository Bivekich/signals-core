using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Одноканальный сигнал: частота дискретизации и массив отсчётов амплитуды.
    /// </summary>
    public class SingleChannelSignal
    {
        /// <summary>
        /// Создаёт сигнал с заданной частотой дискретизации и массивом значений.
        /// </summary>
        /// <param name="freq">Частота дискретизации, Гц (отсчётов в секунду). Должна быть положительной.</param>
        /// <param name="value">Массив амплитуд сигнала (безразмерные отсчёты).</param>
        /// <exception cref="ArgumentOutOfRangeException">Если <paramref name="freq"/> не положительна.</exception>
        /// <exception cref="ArgumentNullException">Если <paramref name="value"/> равен null.</exception>
        public SingleChannelSignal(float freq, float[] value)
        {
            if (freq <= 0)
                throw new ArgumentOutOfRangeException(nameof(freq),
                    "Частота дискретизации должна быть положительной.");
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            Freq = freq;
            Value = value;
        }

        /// <summary>
        /// Частота дискретизации сигнала, Гц.
        /// </summary>
        public float Freq { get; }

        /// <summary>
        /// Массив амплитуд сигнала (отсчёты).
        /// </summary>
        public float[] Value { get; }

        /// <summary>
        /// Массив времён для каждого отсчёта, с. Вычисляется как индекс / <see cref="Freq"/>.
        /// </summary>
        public float[] TimeTick
        {
            get
            {
                float[] timeTick = new float[Value.Length];
                for (int i = 0; i < Value.Length; i++)
                    timeTick[i] = i / Freq;
                return timeTick;
            }
        }
    }
}
