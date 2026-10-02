using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Аргументы события обнаружения выхода сигнала за допустимый диапазон.
    /// </summary>
    public class OutOfRangeEventArgs : EventArgs
    {
        /// <summary>
        /// Индекс первой точки участка, вышедшей за диапазон (отсчёт, безразмерный).
        /// </summary>
        public int StartIndex { get; }

        /// <summary>
        /// Индекс последней точки участка, вышедшей за диапазон (отсчёт, безразмерный).
        /// </summary>
        public int EndIndex { get; }

        /// <summary>
        /// Создаёт аргументы события с границами участка.
        /// </summary>
        /// <param name="startIndex">Индекс начала участка, отсчёт.</param>
        /// <param name="endIndex">Индекс конца участка, отсчёт.</param>
        public OutOfRangeEventArgs(int startIndex, int endIndex)
        {
            StartIndex = startIndex;
            EndIndex = endIndex;
        }
    }
}
