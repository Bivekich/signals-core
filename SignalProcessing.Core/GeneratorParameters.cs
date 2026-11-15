namespace SignalProcessing.Core
{
    /// <summary>
    /// Базовый тип индивидуальных параметров генератора (для Simple Factory).
    /// </summary>
    public abstract class GeneratorParameters
    {
    }

    /// <summary>Параметры синусоиды.</summary>
    public sealed class SineParameters : GeneratorParameters
    {
        /// <summary>Период, с.</summary>
        public float Period { get; set; }

        /// <summary>Фаза (сдвиг), с.</summary>
        public float Phase { get; set; }

        /// <summary>Масштабирующий коэффициент (амплитуда).</summary>
        public float Amplitude { get; set; }
    }

    /// <summary>Параметры прямой y = k·t + b.</summary>
    public sealed class LineParameters : GeneratorParameters
    {
        /// <summary>Наклон прямой.</summary>
        public float K { get; set; }

        /// <summary>Свободный член.</summary>
        public float B { get; set; }
    }

    /// <summary>Параметры белого шума.</summary>
    public sealed class NoiseParameters : GeneratorParameters
    {
        /// <summary>Размах R: значения на отрезке [−R, R].</summary>
        public float Range { get; set; }
    }
}
