using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Операции над одноканальными сигналами: суммирование и склейка.
    /// </summary>
    public static class SignalOperations
    {
        /// <summary>
        /// Поэлементная сумма сигналов. Длина результата — максимальная;
        /// короткие сигналы за пределами своей длины считаются нулевыми.
        /// </summary>
        /// <param name="signals">Список сигналов с одинаковой частотой.</param>
        /// <returns>Новый суммарный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Если список или элемент равен null.</exception>
        /// <exception cref="ArgumentException">Если список пуст или частоты различаются.</exception>
        public static SingleChannelSignal Sum(IReadOnlyList<SingleChannelSignal> signals)
        {
            Validate(signals, out float frequency, out int maxLen);

            float[] result = new float[maxLen];
            for (int i = 0; i < maxLen; i++)
            {
                float sum = 0;
                for (int j = 0; j < signals.Count; j++)
                {
                    if (i < signals[j].Data.Length)
                        sum += signals[j].Data[i];
                }
                result[i] = sum;
            }

            return new SingleChannelSignal(result, frequency);
        }

        /// <summary>
        /// Последовательная склейка сигналов в порядке следования.
        /// </summary>
        /// <param name="signals">Список сигналов с одинаковой частотой.</param>
        /// <returns>Новый склеенный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Если список или элемент равен null.</exception>
        /// <exception cref="ArgumentException">Если список пуст или частоты различаются.</exception>
        public static SingleChannelSignal Concat(IReadOnlyList<SingleChannelSignal> signals)
        {
            Validate(signals, out float frequency, out _);

            int total = 0;
            for (int i = 0; i < signals.Count; i++)
                total += signals[i].Data.Length;

            float[] result = new float[total];
            int pos = 0;
            for (int i = 0; i < signals.Count; i++)
            {
                Array.Copy(signals[i].Data, 0, result, pos, signals[i].Data.Length);
                pos += signals[i].Data.Length;
            }

            return new SingleChannelSignal(result, frequency);
        }

        private static void Validate(IReadOnlyList<SingleChannelSignal> signals, out float frequency, out int maxLen)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals));
            if (signals.Count == 0)
                throw new ArgumentException("Список сигналов не должен быть пустым.", nameof(signals));

            for (int i = 0; i < signals.Count; i++)
            {
                if (signals[i] == null)
                    throw new ArgumentNullException(nameof(signals), "Список сигналов содержит null.");
            }

            frequency = signals[0].Frequency;
            maxLen = signals[0].Data.Length;
            for (int i = 1; i < signals.Count; i++)
            {
                if (Math.Abs(signals[i].Frequency - frequency) > 1e-5f)
                {
                    throw new ArgumentException(
                        $"Частоты сигналов различаются: {frequency} Гц и {signals[i].Frequency} Гц.",
                        nameof(signals));
                }
                if (signals[i].Data.Length > maxLen)
                    maxLen = signals[i].Data.Length;
            }
        }
    }
}
