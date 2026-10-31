using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalOperationsTests
    {
        [Fact]
        public void Sum_DifferentLengths_PadsShorterWithZeros()
        {
            var a = new SingleChannelSignal(new float[] { 1, 2, 3 }, 100f);
            var b = new SingleChannelSignal(new float[] { 10, 20 }, 100f);
            var result = SignalOperations.Sum(new List<SingleChannelSignal> { a, b });
            Assert.Equal(100f, result.Frequency);
            AssertSignal.Equal(new float[] { 11, 22, 3 }, result.Data);
        }

        [Fact]
        public void Concat_JoinsInOrder()
        {
            var a = new SingleChannelSignal(new float[] { 1, 2 }, 50f);
            var b = new SingleChannelSignal(new float[] { 3 }, 50f);
            var result = SignalOperations.Concat(new List<SingleChannelSignal> { a, b });
            AssertSignal.Equal(new float[] { 1, 2, 3 }, result.Data);
            Assert.Equal(50f, result.Frequency);
        }

        [Fact]
        public void Sum_DifferentFrequencies_ThrowsArgumentException()
        {
            var a = new SingleChannelSignal(new float[] { 1 }, 100f);
            var b = new SingleChannelSignal(new float[] { 1 }, 200f);
            Assert.Throws<ArgumentException>(() =>
                SignalOperations.Sum(new List<SingleChannelSignal> { a, b }));
        }

        [Fact]
        public void Concat_DifferentFrequencies_ThrowsArgumentException()
        {
            var a = new SingleChannelSignal(new float[] { 1 }, 100f);
            var b = new SingleChannelSignal(new float[] { 1 }, 200f);
            Assert.Throws<ArgumentException>(() =>
                SignalOperations.Concat(new List<SingleChannelSignal> { a, b }));
        }

        [Fact]
        public void Sum_EmptyList_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                SignalOperations.Sum(new List<SingleChannelSignal>()));
        }

        [Fact]
        public void Sum_NullList_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => SignalOperations.Sum(null));
        }

        [Fact]
        public void Sum_ListContainingNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                SignalOperations.Sum(new List<SingleChannelSignal> { null }));
        }

        [Fact]
        public void Sum_DoesNotModifyInputs()
        {
            float[] data = { 1, 2, 3 };
            float[] copy = (float[])data.Clone();
            var signal = new SingleChannelSignal(data, 100f);
            SignalOperations.Sum(new List<SingleChannelSignal> { signal, signal });
            AssertSignal.Equal(copy, signal.Data);
        }
    }
}
