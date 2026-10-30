using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Циклический буфер фиксированной ёмкости: хранит последние добавленные элементы.
    /// </summary>
    /// <typeparam name="T">Тип элементов.</typeparam>
    public sealed class CircularBuffer<T>
    {
        private readonly T[] _items;
        private int _start;
        private int _count;

        /// <summary>
        /// Создаёт буфер заданной ёмкости.
        /// </summary>
        /// <param name="capacity">Ёмкость (должна быть положительной).</param>
        /// <exception cref="ArgumentOutOfRangeException">Если <paramref name="capacity"/> ≤ 0.</exception>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity),
                    "Ёмкость буфера должна быть положительной.");

            _items = new T[capacity];
            _start = 0;
            _count = 0;
        }

        /// <summary>Ёмкость буфера.</summary>
        public int Capacity => _items.Length;

        /// <summary>Число хранимых элементов.</summary>
        public int Count => _count;

        /// <summary>Признак заполненности: <see cref="Count"/> == <see cref="Capacity"/>.</summary>
        public bool IsFull => _count == _items.Length;

        /// <summary>
        /// Добавляет элемент; при заполненном буфере вытесняет самый старый.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Add(T item)
        {
            if (_count < _items.Length)
            {
                int index = (_start + _count) % _items.Length;
                _items[index] = item;
                _count++;
            }
            else
            {
                _items[_start] = item;
                _start = (_start + 1) % _items.Length;
            }
        }

        /// <summary>
        /// Элемент по логическому индексу: 0 — самый старый, Count − 1 — самый новый.
        /// </summary>
        /// <param name="index">Индекс в диапазоне [0, Count).</param>
        /// <exception cref="ArgumentOutOfRangeException">Если индекс вне диапазона.</exception>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _items[(_start + index) % _items.Length];
            }
        }

        /// <summary>
        /// Копия содержимого от старого к новому.
        /// </summary>
        public T[] ToArray()
        {
            T[] result = new T[_count];
            for (int i = 0; i < _count; i++)
                result[i] = _items[(_start + i) % _items.Length];
            return result;
        }

        /// <summary>
        /// Удаляет все элементы; ёмкость сохраняется.
        /// </summary>
        public void Clear()
        {
            _start = 0;
            _count = 0;
            Array.Clear(_items, 0, _items.Length);
        }
    }
}
