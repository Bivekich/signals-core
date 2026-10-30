using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OnlineFilterTests
    {
        [Fact]
        public void Filter_Ramp_Window3_OneCall_MatchesSpec()
        {
            float[] data = { 1, 2, 3, 4, 5 };
            float[] expected = { 1f, 4f / 3f, 2f, 3f, 4f };
            var filter = new OnlineFilter(3);
            AssertSignal.Equal(expected, filter.Filter(data));
        }

        [Fact]
        public void Filter_Ramp_Window3_TwoChunks_SameAsOneCall()
        {
            float[] expected = { 1f, 4f / 3f, 2f, 3f, 4f };
            var filter = new OnlineFilter(3);
            float[] part1 = filter.Filter(new float[] { 1, 2 });
            float[] part2 = filter.Filter(new float[] { 3, 4, 5 });
            float[] combined = new float[part1.Length + part2.Length];
            Array.Copy(part1, 0, combined, 0, part1.Length);
            Array.Copy(part2, 0, combined, part1.Length, part2.Length);
            AssertSignal.Equal(expected, combined);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void Filter_RandomSignal_ChunkSize_IndependentOfSplitting(int chunkSize)
        {
            float[] data = CreateRandom(1000, 42);
            float[] whole = new OnlineFilter(7).Filter(data);
            float[] chunked = FilterInChunks(data, 7, chunkSize);
            AssertSignal.Equal(whole, chunked);
        }

        [Fact]
        public void Filter_RandomSignal_MatchesOfflineWithDelay()
        {
            float[] data = CreateRandom(1000, 42);
            const int window = 7;
            int M = (window - 1) / 2;
            float[] online = new OnlineFilter(window).Filter(data);
            float[] offline = OfflineFilter.Filter(data, window);
            for (int i = M; i < data.Length; i++)
                Assert.Equal(offline[i - M], online[i], 1e-5f);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidWindowSize_Throws(int windowSize)
        {
            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => new OnlineFilter(windowSize));
        }

        [Fact]
        public void Filter_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data", () => new OnlineFilter(3).Filter(null));
        }

        [Fact]
        public void Reset_ThenFilterOtherSignal_MatchesFreshFilter()
        {
            var filter = new OnlineFilter(5);
            filter.Filter(new float[] { 1, 2, 3, 4, 5, 6, 7 });
            filter.Reset();
            float[] second = { 10, 20, 30, 40, 50 };
            float[] actual = filter.Filter(second);
            float[] expected = new OnlineFilter(5).Filter(second);
            AssertSignal.Equal(expected, actual);
        }

        [Fact]
        public void Filter_WindowSize1_ReturnsSameValues()
        {
            float[] data = { 3, 1, 4, 1, 5 };
            AssertSignal.Equal(data, new OnlineFilter(1).Filter(data));
        }

        [Fact]
        public void Filter_LongRandomSignal_MatchesReferenceWithinTolerance()
        {
            var rnd = new Random(42);
            float[] data = new float[200000];
            for (int i = 0; i < data.Length; i++)
                data[i] = 900f + (float)rnd.NextDouble() * 200f;

            const int window = 7;
            float[] actual = new OnlineFilter(window).Filter(data);
            float[] expected = ReferenceOnline(data, window);
            AssertSignal.Equal(expected, actual, 1e-3f);
        }

        private static float[] CreateRandom(int length, int seed)
        {
            var rnd = new Random(seed);
            float[] data = new float[length];
            for (int i = 0; i < length; i++)
                data[i] = (float)rnd.NextDouble();
            return data;
        }

        private static float[] FilterInChunks(float[] data, int windowSize, int chunkSize)
        {
            var filter = new OnlineFilter(windowSize);
            var list = new List<float>();
            for (int i = 0; i < data.Length; i += chunkSize)
            {
                int n = Math.Min(chunkSize, data.Length - i);
                float[] chunk = new float[n];
                Array.Copy(data, i, chunk, 0, n);
                list.AddRange(filter.Filter(chunk));
            }
            return list.ToArray();
        }

        private static float[] ReferenceOnline(float[] data, int windowSize)
        {
            float[] result = new float[data.Length];
            if (data.Length == 0)
                return result;

            for (int i = 0; i < data.Length; i++)
            {
                double sum = 0;
                for (int k = 0; k < windowSize; k++)
                {
                    int idx = i - windowSize + 1 + k;
                    sum += idx < 0 ? data[0] : data[idx];
                }
                result[i] = (float)(sum / windowSize);
            }
            return result;
        }
    }
}
