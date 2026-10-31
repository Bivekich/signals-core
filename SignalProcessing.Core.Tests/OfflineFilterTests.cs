using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OfflineFilterTests
    {
        [Fact]
        public void Filter_ConstantSignal_ReturnsSameConstant()
        {
            float[] data = { 5, 5, 5, 5, 5 };
            float[] result = OfflineFilter.Filter(data, 3);
            Assert.Equal(data.Length, result.Length);
            foreach (float value in result)
                Assert.Equal(5f, value, 1e-5f);
        }

        [Fact]
        public void Filter_Ramp_Window3_MatchesManualCalculation()
        {
            float[] data = { 1, 2, 3, 4, 5 };
            float[] expected = { 4f / 3f, 2f, 3f, 4f, 14f / 3f };
            AssertSignal.Equal(expected, OfflineFilter.Filter(data, 3));
        }

        [Fact]
        public void Filter_Impulse_Window3_MatchesManualCalculation()
        {
            float[] data = { 0, 0, 0, 1, 0, 0, 0 };
            float[] expected = { 0, 0, 1f / 3f, 1f / 3f, 1f / 3f, 0, 0 };
            AssertSignal.Equal(expected, OfflineFilter.Filter(data, 3));
        }

        [Fact]
        public void Filter_WindowSize1_ReturnsCopyNotSameReference()
        {
            float[] data = { 1, 2, 3 };
            float[] result = OfflineFilter.Filter(data, 1);
            AssertSignal.Equal(data, result);
            Assert.NotSame(data, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(4)]
        public void Filter_InvalidWindowSize_Throws(int windowSize)
        {
            float[] data = { 1, 2, 3 };
            Assert.Throws<ArgumentOutOfRangeException>("windowSize",
                () => OfflineFilter.Filter(data, windowSize));
        }

        [Fact]
        public void Filter_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data", () => OfflineFilter.Filter(null, 3));
        }

        [Fact]
        public void Filter_EmptyArray_ReturnsEmptyArray()
        {
            float[] result = OfflineFilter.Filter(new float[0], 3);
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void Filter_DoesNotModifyInputArray()
        {
            float[] data = { 1, 2, 3, 4, 5 };
            float[] copy = (float[])data.Clone();
            OfflineFilter.Filter(data, 3);
            AssertSignal.Equal(copy, data);
        }
    }
}
