using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Простая фабрика генераторов сигналов по типу параметров.
    /// </summary>
    public static class SignalGeneratorFactory
    {
        /// <summary>
        /// Создаёт генератор по объекту индивидуальных параметров.
        /// </summary>
        /// <param name="parameters">Параметры конкретного типа кривой.</param>
        /// <returns>Реализация <see cref="ISignalGenerator"/>.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="parameters"/> равен null.</exception>
        /// <exception cref="NotSupportedException">Если тип параметров не поддерживается.</exception>
        public static ISignalGenerator Create(GeneratorParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            switch (parameters)
            {
                case SineParameters sine:
                    return new SineGenerator(sine.Period, sine.Phase, sine.Amplitude);
                case LineParameters line:
                    return new LineGenerator(line.K, line.B);
                case NoiseParameters noise:
                    return new NoiseGenerator(noise.Range);
                default:
                    throw new NotSupportedException(
                        $"Неподдерживаемый тип: {parameters.GetType().Name}");
            }
        }
    }
}
