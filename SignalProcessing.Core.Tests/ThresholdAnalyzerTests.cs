using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class ThresholdAnalyzerTests
    {
        public static IEnumerable<object[]> NoCrossingCases()
        {
            yield return new object[] { new float[0] };
            yield return new object[] { new float[] { 1 } };
            yield return new object[] { new float[] { 1, 2, 3 } };
        }

        public static IEnumerable<object[]> InvalidThresholdCases()
        {
            yield return new object[] { float.NaN };
            yield return new object[] { float.PositiveInfinity };
            yield return new object[] { float.NegativeInfinity };
        }

        public static IEnumerable<object[]> InvalidSignalCases()
        {
            yield return new object[] { new float[] { -1, 1, float.NaN } };
            yield return new object[] { new float[] { -1, 1, float.PositiveInfinity } };
            yield return new object[] { new float[] { float.NegativeInfinity, 0 } };
        }

        [Fact]
        public void Analyze_WithoutSubscribers_ReturnsExpectedMarkers()
        {
            float[] data = { -1, 1, 2, -1, -2, 1 };
            float[] copy = (float[])data.Clone();
            var signal = new SingleChannelSignal(data, 10f);
            var analyzer = new ThresholdAnalyzer();

            var result = analyzer.Analyze(signal, 0f);

            Assert.Same(signal, result.Signal);
            Assert.Equal(3, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);
            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
            Assert.Equal(5, result.Markers[2].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[2].Direction);
            AssertSignal.Equal(copy, data);
        }

        [Fact]
        public void Analyze_ThresholdPlateau_ReturnsTwoMarkers()
        {
            var signal = new SingleChannelSignal(new float[] { -1, 0, 0, -1 }, 10f);
            var result = new ThresholdAnalyzer().Analyze(signal, 0f);

            Assert.Equal(2, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);
            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
        }

        [Theory]
        [MemberData(nameof(NoCrossingCases))]
        public void Analyze_NoCrossings_EmptyResultAndNoEvents(float[] data)
        {
            var signal = new SingleChannelSignal(data, 10f);
            var analyzer = new ThresholdAnalyzer();
            int events = 0;
            analyzer.MarkerDetected += (s, e) => events++;

            var result = analyzer.Analyze(signal, 0f);

            Assert.Empty(result.Markers);
            Assert.Equal(0, events);
        }

        [Fact]
        public void Analyze_TwoSubscribers_UnsubscribeStopsSecond()
        {
            var signal = new SingleChannelSignal(new float[] { -1, 1 }, 10f);
            var analyzer = new ThresholdAnalyzer();

            int firstCount = 0;
            int secondCount = 0;
            object firstSender = null;
            MarkerDetectedEventArgs firstArgs = null;

            EventHandler<MarkerDetectedEventArgs> first = (sender, e) =>
            {
                firstCount++;
                firstSender = sender;
                firstArgs = e;
            };
            EventHandler<MarkerDetectedEventArgs> second = (sender, e) => secondCount++;

            analyzer.MarkerDetected += first;
            analyzer.MarkerDetected += second;

            var result1 = analyzer.Analyze(signal, 0f);
            Assert.Equal(1, firstCount);
            Assert.Equal(1, secondCount);
            Assert.Equal(1, result1.Markers.Count);
            Assert.Same(analyzer, firstSender);
            Assert.Same(signal, firstArgs.Signal);
            Assert.Same(result1.Markers[0], firstArgs.Marker);

            analyzer.MarkerDetected -= second;
            var result2 = analyzer.Analyze(signal, 0f);
            Assert.Equal(2, firstCount);
            Assert.Equal(1, secondCount);
            Assert.Equal(1, result2.Markers.Count);
        }

        [Fact]
        public void Analyze_NullSignal_ThrowsAndRaisesNoEvents()
        {
            var analyzer = new ThresholdAnalyzer();
            int events = 0;
            analyzer.MarkerDetected += (s, e) => events++;

            Assert.Throws<ArgumentNullException>("signal",
                () => analyzer.Analyze(null, 0f));
            Assert.Equal(0, events);
        }

        [Theory]
        [MemberData(nameof(InvalidThresholdCases))]
        public void Analyze_InvalidThreshold_ThrowsAndRaisesNoEvents(float threshold)
        {
            var signal = new SingleChannelSignal(new float[] { -1, 1 }, 10f);
            var analyzer = new ThresholdAnalyzer();
            int events = 0;
            analyzer.MarkerDetected += (s, e) => events++;

            Assert.Throws<ArgumentOutOfRangeException>("threshold",
                () => analyzer.Analyze(signal, threshold));
            Assert.Equal(0, events);
        }

        [Theory]
        [MemberData(nameof(InvalidSignalCases))]
        public void Analyze_InvalidSamples_ThrowsArgumentException(float[] data)
        {
            var signal = new SingleChannelSignal(data, 10f);
            var analyzer = new ThresholdAnalyzer();
            int events = 0;
            analyzer.MarkerDetected += (s, e) => events++;

            var ex = Assert.Throws<ArgumentException>(
                () => analyzer.Analyze(signal, 0f));
            Assert.Equal("signal", ex.ParamName);
            Assert.Equal(0, events);
        }
    }
}
