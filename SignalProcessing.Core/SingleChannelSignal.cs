using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Одноканальный сигнал: массив отсчётов и частота квантования.
    /// </summary>
    public class SingleChannelSignal
    {
        /// <summary>
        /// Создаёт сигнал.
        /// </summary>
        /// <param name="data">Массив амплитуд (отсчёты). Пустой массив допустим.</param>
        /// <param name="frequency">Частота квантования, Гц. Должна быть положительной.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="data"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если <paramref name="frequency"/> не положительна.</exception>
        public SingleChannelSignal(float[] data, float frequency)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (frequency <= 0)
                throw new ArgumentOutOfRangeException(nameof(frequency),
                    "Частота квантования должна быть положительной.");

            Data = data;
            Frequency = frequency;
        }

        /// <summary>
        /// Значения сигнала (отсчёты амплитуды).
        /// </summary>
        public float[] Data { get; }

        /// <summary>
        /// Частота квантования, Гц.
        /// </summary>
        public float Frequency { get; }

        /// <summary>
        /// Массив времён для каждого отсчёта, с. Вычисляется как индекс / <see cref="Frequency"/>.
        /// </summary>
        public float[] TimeTick
        {
            get
            {
                float[] timeTick = new float[Data.Length];
                for (int i = 0; i < Data.Length; i++)
                    timeTick[i] = i / Frequency;
                return timeTick;
            }
        }
    }
}
