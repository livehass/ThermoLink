using Xunit;
using ThermoLink.Models;
using ThermoLink.Services;

namespace ThermoLink.Tests.Services
{
    public class DeviceIdentifierTests
    {
        private static DeviceInfo CreateMingyanDevice()
        {
            return new DeviceInfo(
                VendorId: 0xAA88,
                ProductId: 0x8666,
                ReleaseNumber: "1.0",
                OutputReportLength: 11,
                Manufacturer: "\u94ED\u7814\u79D1\u6280",
                ProductName:
                    "\u6E29\u5EA6\u663E\u793A" +
                    "HID\u8BBE\u5907"
            );
        }

        [Fact]
        public void Identify_GenericUsbDevice_ReturnsUnknownModel()
        {
            var device = CreateMingyanDevice();

            var result = DeviceIdentifier.Identify(device);

            Assert.Null(result.Profile);

            Assert.Equal(
                "Commercial model unknown",
                result.Source);
        }

        [Fact]
        public void Identify_ManualSelection_ReturnsHuskyGlacier()
        {
            var device = CreateMingyanDevice();

            var result = DeviceIdentifier.Identify(
                device,
                "husky-glacier");

            Assert.NotNull(result.Profile);

            Assert.Equal(
                "Husky Glacier",
                result.Profile.DisplayName);

            Assert.Equal("User selected", result.Source);
        }

        [Fact]
        public void Identify_InvalidProfile_ReturnsNull()
        {
            var device = CreateMingyanDevice();

            var result = DeviceIdentifier.Identify(
                device,
                "invalid-model");

            Assert.Null(result.Profile);
        }

        [Fact]
        public void Identify_IncompatibleProductId_ReturnsNull()
        {
            var device = CreateMingyanDevice() with
            {
                ProductId = 0x9999
            };

            var result = DeviceIdentifier.Identify(
                device,
                "husky-glacier");

            Assert.Null(result.Profile);
        }

        [Fact]
        public void Identify_KnownProductName_ReturnsProfile()
        {
            var device = CreateMingyanDevice() with
            {
                ProductName = "Husky Glacier"
            };

            var result = DeviceIdentifier.Identify(device);

            Assert.NotNull(result.Profile);

            Assert.Equal(
                "husky-glacier",
                result.Profile.Id);

            Assert.Equal(
                "USB product name",
                result.Source);
        }

        [Fact]
        public void GetManufacturerName_TranslatesChineseDescriptor()
        {
            var device = CreateMingyanDevice();

            string result =
                DeviceIdentifier.GetManufacturerName(device);

            Assert.Equal("Mingyan Technology", result);
        }

        [Fact]
        public void GetProductName_TranslatesChineseDescriptor()
        {
            var device = CreateMingyanDevice();

            string result =
                DeviceIdentifier.GetProductName(device);

            Assert.Equal(
                "Temperature Display HID Device",
                result);
        }

        [Fact]
        public void GetManufacturerName_MissingDescriptor_ReturnsUnknown()
        {
            var device = CreateMingyanDevice() with
            {
                Manufacturer = null
            };

            Assert.Equal(
                "Unknown manufacturer",
                DeviceIdentifier.GetManufacturerName(device));
        }
    }
}