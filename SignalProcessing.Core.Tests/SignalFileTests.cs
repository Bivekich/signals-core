using System;
using System.Globalization;
using System.IO;
using System.Threading;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalFileTests : IDisposable
    {
        private readonly string _filePath;

        public SignalFileTests()
        {
            _filePath = Path.GetTempFileName();
        }

        public void Dispose()
        {
            if (File.Exists(_filePath))
                File.Delete(_filePath);
        }

        [Fact]
        public void WriteThenRead_RoundTrip_PreservesFrequencyAndValues()
        {
            var original = new SingleChannelSignal(new float[] { 0.5f, -1.25f, 3f, 0.1f }, 250f);
            SingleChannelSignalWriter.Write(original, _filePath);
            var read = SingleChannelSignalReader.Read(_filePath);
            Assert.Equal(250f, read.Frequency, 1e-5f);
            AssertSignal.Equal(original.Data, read.Data);
        }

        [Fact]
        public void Write_WithRussianCulture_UsesInvariantDecimalPoint()
        {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
            try
            {
                var signal = new SingleChannelSignal(new float[] { 0.5f, -1.25f, 3f }, 250f);
                SingleChannelSignalWriter.Write(signal, _filePath);
                string[] lines = File.ReadAllLines(_filePath);
                Assert.Equal(new[] { "250", "0.5", "-1.25", "3" }, lines);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [Fact]
        public void Read_WithRussianCulture_ParsesInvariantFile()
        {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
            try
            {
                File.WriteAllLines(_filePath, new[] { "100", "0.5", "-1.5" });
                var signal = SingleChannelSignalReader.Read(_filePath);
                Assert.Equal(100f, signal.Frequency, 1e-5f);
                AssertSignal.Equal(new float[] { 0.5f, -1.5f }, signal.Data);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [Fact]
        public void Read_FrequencyOnly_ReturnsEmptyData()
        {
            File.WriteAllLines(_filePath, new[] { "100" });
            var signal = SingleChannelSignalReader.Read(_filePath);
            Assert.Equal(100f, signal.Frequency);
            Assert.Empty(signal.Data);
        }

        [Fact]
        public void Read_EmptyFile_ThrowsInvalidDataException()
        {
            File.WriteAllText(_filePath, string.Empty);
            Assert.Throws<InvalidDataException>(() => SingleChannelSignalReader.Read(_filePath));
        }

        [Fact]
        public void Read_NonNumericValue_ThrowsInvalidDataException()
        {
            File.WriteAllLines(_filePath, new[] { "100", "0.5", "abc", "1" });
            Assert.Throws<InvalidDataException>(() => SingleChannelSignalReader.Read(_filePath));
        }

        [Fact]
        public void Read_ZeroFrequency_ThrowsInvalidDataException()
        {
            File.WriteAllLines(_filePath, new[] { "0", "1" });
            Assert.Throws<InvalidDataException>(() => SingleChannelSignalReader.Read(_filePath));
        }
    }
}
