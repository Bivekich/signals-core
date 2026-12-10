namespace SignalProcessing.Core
{
    /// <summary>
    /// Направление пересечения порога.
    /// </summary>
    public enum CrossingDirection
    {
        /// <summary>Переход снизу вверх (ниже порога → не ниже).</summary>
        Up,

        /// <summary>Переход сверху вниз (не ниже порога → ниже).</summary>
        Down
    }
}
