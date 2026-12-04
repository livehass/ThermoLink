using Xunit;
using ThermoLink.Services;

namespace ThermoLink.Tests.Services
{
    public class CpuTemperatureSelectorTests
    {
        [Theory]
        [InlineData("Core (Tctl/Tdie)", 100)]
        [InlineData("Core (Tdie)", 95)]
        [InlineData("CPU Package", 90)]
        [InlineData("Core (Tctl)", 85)]
        [InlineData("Core Max", 80)]
        [InlineData("CCD1 (Tdie)", 70)]
        [InlineData("CCD2 (Tdie)", 70)]
        [InlineData("CPU Core #1", 60)]
        [InlineData("Core #1", 60)]
        [InlineData("CPU Core", 60)]
        [InlineData("Core Average", 50)]
        [InlineData("CCDs Average (Tdie)", 50)]
        [InlineData("Unknown sensor", 0)]
        [InlineData("", 0)]
        public void GetPriority_ReturnsExpectedPriority(
            string sensorName,
            int expectedPriority)
        {
            int result =
                CpuTemperatureSelector.GetPriority(sensorName);

            Assert.Equal(expectedPriority, result);
        }

        [Fact]
        public void GetPriority_IgnoresCase()
        {
            int result =
                CpuTemperatureSelector.GetPriority(
                    "cpu package");

            Assert.Equal(90, result);
        }

        [Fact]
        public void GetPriority_IgnoresWhitespace()
        {
            int result =
                CpuTemperatureSelector.GetPriority(
                    "  CPU Package  ");

            Assert.Equal(90, result);
        }
    }
}