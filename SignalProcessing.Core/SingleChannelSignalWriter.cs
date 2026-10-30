using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Запись одноканального сигнала в текстовый файл.
    /// Формат: первая строка — частота (Гц), далее по одному отсчёту на строку (InvariantCulture).
    /// </summary>
    public static class SingleChannelSignalWriter
    {
        /// <summary>
        /// Сохраняет сигнал в файл.
        /// </summary>
        /// <param name="signal">Сигнал для записи.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <exception cref="ArgumentNullException">Если аргумент равен null.</exception>
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));
                foreach (float value in signal.Data)
                    writer.WriteLine(value.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }
}
