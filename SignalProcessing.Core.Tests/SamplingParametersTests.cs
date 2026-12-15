using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SamplingParametersTests
    {
        [Fact]
        public void SampleCount_100Hz_2s_Is200()
        {
            var sampling = new SamplingParameters(100f, 2f);
            Assert.Equal(200, sampling.SampleCount);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_NonPositiveSamplingRate_Throws(float rate)
        {
            Assert.Throws<ArgumentOutOfRangeException>("samplingRate",
                () => new SamplingParameters(rate, 1f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_NonPositiveDuration_Throws(float duration)
        {
            Assert.Throws<ArgumentOutOfRangeException>("duration",
                () => new SamplingParameters(100f, duration));
        }

        [Fact]
        public void TimeAt_MatchesIndexOverRate()
        {
            var sampling = new SamplingParameters(100f, 1f);
            Assert.Equal(0.25f, sampling.TimeAt(25), 1e-6f);
        }
    }
}
