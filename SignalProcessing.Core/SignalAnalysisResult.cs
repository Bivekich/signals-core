using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Результат анализа сигнала: исходный сигнал и найденные маркеры.
    /// </summary>
    public sealed class SignalAnalysisResult
    {
        private readonly List<SignalMarker> _markers;

        /// <summary>
        /// Создаёт результат анализа.
        /// </summary>
        /// <param name="signal">Анализируемый сигнал (хранит ссылку, не копию).</param>
        /// <param name="markers">Найденные маркеры; копируются во внутренний список.</param>
        /// <exception cref="ArgumentNullException">
        /// Если <paramref name="signal"/> или <paramref name="markers"/> равен null,
        /// либо коллекция содержит null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если индекс какого-либо маркера не меньше длины <c>Signal.Data</c>.
        /// </exception>
        public SignalAnalysisResult(SingleChannelSignal signal, IEnumerable<SignalMarker> markers)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (markers == null)
                throw new ArgumentNullException(nameof(markers));

            _markers = new List<SignalMarker>();
            foreach (SignalMarker marker in markers)
            {
                if (marker == null)
                    throw new ArgumentNullException(nameof(markers),
                        "Коллекция маркеров не должна содержать null.");
                if (marker.SampleIndex >= signal.Data.Length)
                    throw new ArgumentOutOfRangeException(nameof(markers),
                        "Индекс маркера выходит за пределы сигнала.");
                _markers.Add(marker);
            }

            Signal = signal;
        }

        /// <summary>Сигнал, по которому найдены маркеры.</summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>Только для чтения: копия списка маркеров на момент создания.</summary>
        public IReadOnlyList<SignalMarker> Markers => _markers.AsReadOnly();
    }
}
