namespace SignalProcessing.Core
{
    /// <summary>
    /// Стратегия генерации одноканального сигнала.
    /// </summary>
    public interface ISignalGenerator
    {
        /// <summary>
        /// Строит сигнал по заданным параметрам дискретизации.
        /// </summary>
        /// <param name="sampling">Общие параметры дискретизации.</param>
        /// <returns>Сгенерированный сигнал.</returns>
        SingleChannelSignal Generate(SamplingParameters sampling);
    }
}
