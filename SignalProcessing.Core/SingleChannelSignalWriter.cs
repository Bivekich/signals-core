using System;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Запись одноканального сигнала в текстовый CSV-файл.
    /// Формат: первая строка — частота (Гц), далее по одному отсчёту на строку.
    /// </summary>
    public static class SingleChannelSignalWriter
    {
        /// <summary>
        /// Сохраняет сигнал в файл по указанному пути.
        /// </summary>
        /// <param name="obj">Сигнал для записи.</param>
        /// <param name="filepath">Полный путь к файлу на диске.</param>
        /// <exception cref="ArgumentNullException">Если аргумент равен null.</exception>
        public static void SignalWriter(SingleChannelSignal obj, string filepath)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));
            if (filepath == null)
                throw new ArgumentNullException(nameof(filepath));

            using (StreamWriter writer = new StreamWriter(filepath))
            {
                writer.WriteLine(obj.Freq);
                foreach (float el in obj.Value)
                    writer.WriteLine(el);
            }
        }
    }
}
