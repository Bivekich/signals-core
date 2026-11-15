using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SineGeneratorTests
    {
        [Fact]
        public void Generate_Period1_Phase0_Amplitude1_MatchesKnownPoints()
        {
            var generator = new SineGenerator(1f, 0f, 1f);
            var signal = generator.Generate(new SamplingParameters(100f, 1f));

            Assert.Equal(0f, signal.Data[0], 1e-6f);
            Assert.Equal(1f, signal.Data[25], 1e-6f);
            Assert.Equal(0f, signal.Data[50], 1e-6f);
        }

        [Fact]
        public void Constructor_ZeroPeriod_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>("period",
                () => new SineGenerator(0f, 0f, 1f));
        }
    }
}
