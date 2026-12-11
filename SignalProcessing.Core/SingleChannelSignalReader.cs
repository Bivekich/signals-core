using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Чтение одноканального сигнала из текстового CSV-файла.
    /// Формат: первая строка — частота (Гц), далее по одному отсчёту на строку.
    /// </summary>
    public static class SingleChannelSignalReader
    {
        /// <summary>
        /// Загружает сигнал из файла.
        /// </summary>
        /// <param name="filePath">Полный путь к CSV-файлу.</param>
        /// <returns>Прочитанный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Если путь равен null.</exception>
        /// <exception cref="ArgumentException">Если файл пуст или данные некорректны.</exception>
        /// <exception cref="FormatException">Если строка не является числом.</exception>
        /// <exception cref="FileNotFoundException">Если файл не найден.</exception>
        public static SingleChannelSignal SignalReader(string filePath)
        {
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            using (StreamReader reader = new StreamReader(filePath))
            {
                string freqLine = reader.ReadLine();
                if (freqLine == null)
                    throw new ArgumentException("Файл сигнала пуст.", nameof(filePath));

                float freq = float.Parse(freqLine, CultureInfo.InvariantCulture);
                List<float> signal = new List<float>();

                while (true)
                {
                    string line = reader.ReadLine();
                    if (line == null)
                        break;
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    signal.Add(float.Parse(line, CultureInfo.InvariantCulture));
                }

                return new SingleChannelSignal(freq, signal.ToArray());
            }
        }
    }
}
