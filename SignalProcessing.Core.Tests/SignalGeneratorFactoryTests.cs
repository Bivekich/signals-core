using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalGeneratorFactoryTests
    {
        private sealed class FakeParameters : GeneratorParameters { }

        [Fact]
        public void Create_SineParameters_ReturnsSineGenerator()
        {
            var generator = SignalGeneratorFactory.Create(
                new SineParameters { Period = 1, Phase = 0, Amplitude = 1 });
            Assert.IsType<SineGenerator>(generator);
        }

        [Fact]
        public void Create_LineParameters_ReturnsLineGenerator()
        {
            var generator = SignalGeneratorFactory.Create(
                new LineParameters { K = 1, B = 0 });
            Assert.IsType<LineGenerator>(generator);
        }

        [Fact]
        public void Create_NoiseParameters_ReturnsNoiseGenerator()
        {
            var generator = SignalGeneratorFactory.Create(
                new NoiseParameters { Range = 0.5f });
            Assert.IsType<NoiseGenerator>(generator);
        }

        [Fact]
        public void Create_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("parameters",
                () => SignalGeneratorFactory.Create(null));
        }

        [Fact]
        public void Create_UnsupportedType_ThrowsNotSupportedException()
        {
            var ex = Assert.Throws<NotSupportedException>(
                () => SignalGeneratorFactory.Create(new FakeParameters()));
            Assert.Contains(nameof(FakeParameters), ex.Message);
        }
    }
}
