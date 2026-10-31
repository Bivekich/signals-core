using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Чтение одноканального сигнала из текстового файла.
    /// </summary>
    public static class SingleChannelSignalReader
    {
        /// <summary>
        /// Загружает сигнал из файла.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <returns>Прочитанный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Если путь равен null.</exception>
        /// <exception cref="InvalidDataException">Если файл пуст, строка не число или частота не положительна.</exception>
        public static SingleChannelSignal Read(string filePath)
        {
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
                throw new InvalidDataException("Файл пуст (строка 1).");

            if (!float.TryParse(lines[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float frequency)
                || frequency <= 0)
            {
                throw new InvalidDataException(
                    $"Некорректная частота квантования в строке 1: «{lines[0]}».");
            }

            List<float> data = new List<float>();
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                    continue;
                if (!float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                    throw new InvalidDataException($"Строка {i + 1} не является числом: «{lines[i]}».");
                data.Add(value);
            }

            return new SingleChannelSignal(data.ToArray(), frequency);
        }
    }
}
