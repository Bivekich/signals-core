# signals-core

Библиотека предметной логики для работы с одноканальными сигналами.

## Состав

| Проект | Назначение |
|--------|------------|
| `SignalProcessing.Core` | Класс-библиотека обработки сигналов |
| `SignalProcessing.Core.Tests` | Модульные тесты (xUnit 2.x) |

## Требования

- **.NET Framework 4.8**
- Для тестов: **xunit 2.x**, **xunit.runner.visualstudio**, **Microsoft.NET.Test.Sdk**
- Пакет ScottPlot в библиотеку **не** подключается

## Связанные репозитории

Библиотека используется приложением из репозитория
https://github.com/Bivekich/signals-generator-app

Оба репозитория клонируются в один родительский каталог:

```
<рабочий каталог>/
├── signals-core/
└── signals-generator-app/
```

Решение `SignalGenerator.sln` ссылается на проект библиотеки
по относительному пути `..\signals-core\SignalProcessing.Core\`,
поэтому имена каталогов и их расположение изменять нельзя.

## Состав библиотеки

| Класс | Назначение | Исключения |
|-------|------------|------------|
| `SingleChannelSignal` | Модель сигнала: `Data` и `Frequency` (Гц) | `ArgumentNullException`, `ArgumentOutOfRangeException` |
| `SingleChannelSignalReader` | Чтение CSV (InvariantCulture) | `InvalidDataException`, `ArgumentNullException` |
| `SingleChannelSignalWriter` | Запись CSV (формат `"R"`, InvariantCulture) | `ArgumentNullException` |
| `OfflineFilter` | Симметричное скользящее среднее | `ArgumentNullException`, `ArgumentOutOfRangeException` |
| `OnlineFilter` | Онлайн скользящее среднее на `CircularBuffer` | `ArgumentNullException`, `ArgumentOutOfRangeException` |
| `CircularBuffer<T>` | Циклический буфер фиксированной ёмкости | `ArgumentOutOfRangeException` |
| `SignalOperations` | `Sum` / `Concat` сигналов | `ArgumentNullException`, `ArgumentException` |
| `Resampler` | Ресамплинг линейной интерполяцией | `ArgumentNullException`, `ArgumentOutOfRangeException` |
| `SingleChannelRangeAnalyzer` | Поиск выходов за диапазон амплитуд | `ArgumentOutOfRangeException`, `ArgumentNullException` |
| `OutOfRangeEventArgs` | Индексы участка зашкала | — |
| `CrossingDirection` | Направление пересечения порога (`Up` / `Down`) | — |
| `SignalMarker` | Маркер: индекс отсчёта и направление | `ArgumentOutOfRangeException` |
| `SignalAnalysisResult` | Сигнал + коллекция маркеров | `ArgumentNullException`, `ArgumentOutOfRangeException` |
| `MarkerDetectedEventArgs` | Данные события: время (с) и значение отсчёта | `ArgumentNullException`, `ArgumentOutOfRangeException` |
| `ThresholdAnalyzer` | Поиск пересечений порога (событие `MarkerDetected`) | `ArgumentNullException`, `ArgumentOutOfRangeException`, `ArgumentException` |

## Анализ пересечений порога

`ThresholdAnalyzer.Analyze(signal, threshold)` просматривает соседние отсчёты и
регистрирует пересечения вверх (`data[i-1] < threshold && data[i] >= threshold`)
и вниз (`data[i-1] >= threshold && data[i] < threshold`). На каждое пересечение
сразу вызывается событие `MarkerDetected`; по окончании возвращается
`SignalAnalysisResult`. Подписчики не обязательны: анализ работает и без них.

## Запуск тестов

1. Открыть `SignalProcessing.Core.sln` в Visual Studio.
2. Восстановить NuGet-пакеты (PackageReference).
3. Меню **Test → Test Explorer → Run All Tests**.

Либо из командной строки в каталоге `signals-core`:

```bash
dotnet test SignalProcessing.Core.sln
```
