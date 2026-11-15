using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class NoiseGeneratorTests
    {
        [Fact]
        public void Generate_WithFixedSeed_ValuesInRangeAndReproducible()
        {
            const float R = 0.5f;
            Func<Random> factory = () => new Random(42);
            var sampling = new SamplingParameters(100f, 1f);

            var a = new NoiseGenerator(R, factory).Generate(sampling);
            var b = new NoiseGenerator(R, factory).Generate(sampling);

            AssertSignal.Equal(a.Data, b.Data);
            foreach (float v in a.Data)
                Assert.InRange(v, -R, R);
        }

        [Fact]
        public void Constructor_NegativeRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>("range",
                () => new NoiseGenerator(-0.1f));
        }
    }
}
