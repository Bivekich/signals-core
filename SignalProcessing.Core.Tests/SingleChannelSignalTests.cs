using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalTests
    {
        [Fact]
        public void Constructor_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data", () => new SingleChannelSignal(null, 100f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_NonPositiveFrequency_ThrowsArgumentOutOfRangeException(float frequency)
        {
            Assert.Throws<ArgumentOutOfRangeException>("frequency",
                () => new SingleChannelSignal(new float[] { 1f }, frequency));
        }

        [Fact]
        public void Constructor_EmptyData_IsAllowed()
        {
            var signal = new SingleChannelSignal(new float[0], 100f);
            Assert.Empty(signal.Data);
            Assert.Equal(100f, signal.Frequency);
        }
    }
}
