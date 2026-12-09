using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalAnalysisResultTests
    {
        private static SingleChannelSignal SampleSignal() =>
            new SingleChannelSignal(new float[] { 0, 1, 2, 3 }, 10f);

        [Fact]
        public void Constructor_NullSignal_Throws()
        {
            Assert.Throws<ArgumentNullException>("signal",
                () => new SignalAnalysisResult(null, new SignalMarker[0]));
        }

        [Fact]
        public void Constructor_NullMarkers_Throws()
        {
            Assert.Throws<ArgumentNullException>("markers",
                () => new SignalAnalysisResult(SampleSignal(), null));
        }

        [Fact]
        public void Constructor_IndexOutOfRange_Throws()
        {
            var signal = SampleSignal();
            var markers = new[] { new SignalMarker(4, CrossingDirection.Up) };
            Assert.Throws<ArgumentOutOfRangeException>("markers",
                () => new SignalAnalysisResult(signal, markers));
        }

        [Fact]
        public void Constructor_CopiesMarkers_IndependentOfSourceList()
        {
            var signal = SampleSignal();
            var source = new List<SignalMarker>
            {
                new SignalMarker(1, CrossingDirection.Up)
            };
            var result = new SignalAnalysisResult(signal, source);
            source.Add(new SignalMarker(2, CrossingDirection.Down));

            Assert.Equal(1, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.IsNotType<List<SignalMarker>>(result.Markers);
        }
    }
}
