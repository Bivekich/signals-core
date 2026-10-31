using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class ResamplerTests
    {
        [Fact]
        public void Resample_SameFrequency_ReturnsSameSamples()
        {
            var signal = new SingleChannelSignal(new float[] { 1, 2, 3, 4 }, 100f);
            var result = Resampler.Resample(signal, 100f);
            Assert.Equal(100f, result.Frequency);
            AssertSignal.Equal(signal.Data, result.Data);
        }

        [Fact]
        public void Resample_Upsample_MatchesManualValues()
        {
            var signal = new SingleChannelSignal(new float[] { 0, 2, 4, 8 }, 1f);
            var result = Resampler.Resample(signal, 2f);
            Assert.Equal(2f, result.Frequency);
            AssertSignal.Equal(new float[] { 0, 1, 2, 3, 4, 6, 8 }, result.Data);
        }

        [Fact]
        public void Resample_Downsample_MatchesManualValues()
        {
            var signal = new SingleChannelSignal(new float[] { 0, 1, 2, 3, 4 }, 2f);
            var result = Resampler.Resample(signal, 1f);
            AssertSignal.Equal(new float[] { 0, 2, 4 }, result.Data);
            Assert.Equal(1f, result.Frequency);
        }

        [Fact]
        public void Resample_NonIntegerRatio_MatchesManualValues()
        {
            var signal = new SingleChannelSignal(new float[] { 0, 3, 6, 9 }, 3f);
            var result = Resampler.Resample(signal, 2f);
            AssertSignal.Equal(new float[] { 0, 4.5f, 9 }, result.Data);
            Assert.Equal(2f, result.Frequency);
        }

        [Fact]
        public void Resample_LinearSignal_RemainsExactLine()
        {
            float[] data = new float[100];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / 100f;
                data[i] = 2f * t + 1f;
            }
            var signal = new SingleChannelSignal(data, 100f);
            var result = Resampler.Resample(signal, 37f);
            for (int j = 0; j < result.Data.Length; j++)
            {
                float t = j / 37f;
                Assert.Equal(2f * t + 1f, result.Data[j], 1e-4f);
            }
        }

        [Fact]
        public void Resample_SingleSample_ReturnsSameValue()
        {
            var signal = new SingleChannelSignal(new float[] { 7f }, 50f);
            var result = Resampler.Resample(signal, 25f);
            Assert.Equal(new float[] { 7f }, result.Data);
            Assert.Equal(25f, result.Frequency);
        }

        [Fact]
        public void Resample_EmptySignal_ReturnsEmpty()
        {
            var signal = new SingleChannelSignal(new float[0], 50f);
            var result = Resampler.Resample(signal, 25f);
            Assert.Empty(result.Data);
            Assert.Equal(25f, result.Frequency);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Resample_InvalidFrequency_Throws(float newFrequency)
        {
            var signal = new SingleChannelSignal(new float[] { 1f }, 10f);
            Assert.Throws<ArgumentOutOfRangeException>("newFrequency",
                () => Resampler.Resample(signal, newFrequency));
        }

        [Fact]
        public void Resample_NullSignal_Throws()
        {
            Assert.Throws<ArgumentNullException>("signal", () => Resampler.Resample(null, 10f));
        }
    }
}
