# signals-core

Библиотека предметной логики для работы с одноканальными сигналами.

## Состав

| Проект | Назначение |
|--------|------------|
| `SignalProcessing.Core` | Класс-библиотека: модель сигнала, чтение/запись CSV, офлайн/онлайн фильтрация, анализ выхода за диапазон |

## Требования

- **.NET Framework 4.8**
- Пакет ScottPlot в эту библиотеку **не** подключается

Библиотека собирается самостоятельно решением `SignalProcessing.Core.sln`, без WPF-приложения.

## Связанные репозитории

Библиотека используется приложением из репозитория
https://github.com/PLACEHOLDER_USER/signals-generator-app

Оба репозитория клонируются в один родительский каталог:

```
<рабочий каталог>/
├── signals-core/
└── signals-generator-app/
```

Решение `SignalGenerator.sln` в приложении ссылается на проект библиотеки
по относительному пути `..\signals-core\SignalProcessing.Core\`,
поэтому имена каталогов и их расположение изменять нельзя.

Библиотека собирается отдельно (`SignalProcessing.Core.sln`) и не зависит от приложения.

## Состав библиотеки

| Класс | Назначение | Исключения |
|-------|------------|------------|
| `SingleChannelSignal` | Модель сигнала: частота (Гц) и массив амплитуд; вычисляет ось времени | `ArgumentOutOfRangeException` — частота ≤ 0; `ArgumentNullException` — массив null |
| `SingleChannelSignalReader` | Чтение сигнала из CSV (частота + отсчёты) | `ArgumentNullException`, `ArgumentException` (пустой файл), `FormatException`, `FileNotFoundException` |
| `SingleChannelSignalWriter` | Запись сигнала в CSV | `ArgumentNullException` |
| `OfflineFilter` | Симметричное скользящее среднее по всему массиву | `ArgumentNullException`; `ArgumentOutOfRangeException` — окно ≤ 0 или чётное |
| `OnlineFilter` | Потоковое скользящее среднее с буфером (только прошлое) | `ArgumentOutOfRangeException` в конструкторе; `ArgumentNullException` в `Filter` |
| `SingleChannelRangeAnalyzer` | Поиск участков выхода за диапазон амплитуд | `ArgumentOutOfRangeException` в конструкторе; `ArgumentNullException` в `Analyze` |
| `OutOfRangeEventArgs` | Индексы начала и конца найденного участка | — |

## Документация

В свойствах проекта включена генерация XML-документации (`DocumentationFile`).
Все публичные типы и члены снабжены XML-комментариями.
