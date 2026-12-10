using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Анализатор пересечений порога (источник события <see cref="MarkerDetected"/>).
    /// </summary>
    public sealed class ThresholdAnalyzer
    {
        /// <summary>
        /// Возникает при обнаружении каждого пересечения порога.
        /// </summary>
        public event EventHandler<MarkerDetectedEventArgs> MarkerDetected;

        /// <summary>
        /// Ищет пересечения порога в сигнале и уведомляет подписчиков.
        /// </summary>
        /// <param name="signal">Анализируемый сигнал.</param>
        /// <param name="threshold">Порог амплитуды.</param>
        /// <returns>Результат анализа с найденными маркерами.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="signal"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если <paramref name="threshold"/> равен NaN или бесконечности.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Если среди отсчётов есть NaN или бесконечность (<c>ParamName</c> = <c>signal</c>).
        /// </exception>
        public SignalAnalysisResult Analyze(SingleChannelSignal signal, float threshold)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (float.IsNaN(threshold) || float.IsInfinity(threshold))
                throw new ArgumentOutOfRangeException(nameof(threshold),
                    "Порог не должен быть NaN или бесконечностью.");

            float[] data = signal.Data;
            for (int i = 0; i < data.Length; i++)
            {
                if (float.IsNaN(data[i]) || float.IsInfinity(data[i]))
                    throw new ArgumentException(
                        "Сигнал содержит NaN или бесконечность среди отсчётов.",
                        nameof(signal));
            }

            var markers = new List<SignalMarker>();
            for (int i = 1; i < data.Length; i++)
            {
                float prev = data[i - 1];
                float curr = data[i];
                CrossingDirection? direction = null;

                if (prev < threshold && curr >= threshold)
                    direction = CrossingDirection.Up;
                else if (prev >= threshold && curr < threshold)
                    direction = CrossingDirection.Down;

                if (direction == null)
                    continue;

                var marker = new SignalMarker(i, direction.Value);
                markers.Add(marker);
                MarkerDetected?.Invoke(this, new MarkerDetectedEventArgs(signal, marker));
            }

            return new SignalAnalysisResult(signal, markers);
        }
    }
}
