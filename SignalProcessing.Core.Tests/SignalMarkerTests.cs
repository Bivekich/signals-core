using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalMarkerTests
    {
        [Fact]
        public void Constructor_ValidArgs_SetsProperties()
        {
            var marker = new SignalMarker(3, CrossingDirection.Up);
            Assert.Equal(3, marker.SampleIndex);
            Assert.Equal(CrossingDirection.Up, marker.Direction);
        }

        [Fact]
        public void Constructor_NegativeIndex_Throws()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => new SignalMarker(-1, CrossingDirection.Up));
            Assert.Equal("sampleIndex", ex.ParamName);
        }

        [Fact]
        public void Constructor_InvalidDirection_Throws()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => new SignalMarker(0, (CrossingDirection)42));
            Assert.Equal("direction", ex.ParamName);
        }
    }
}
