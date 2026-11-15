using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class LineGeneratorTests
    {
        [Fact]
        public void Generate_K2_B1_MatchesLine()
        {
            var generator = new LineGenerator(2f, 1f);
            var sampling = new SamplingParameters(100f, 1f);
            var signal = generator.Generate(sampling);

            for (int i = 0; i < signal.Data.Length; i++)
            {
                float t = sampling.TimeAt(i);
                Assert.Equal(2f * t + 1f, signal.Data[i], 1e-6f);
            }
        }
    }
}
