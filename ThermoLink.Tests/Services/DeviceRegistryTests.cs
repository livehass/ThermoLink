using Xunit;
using ThermoLink.Models;
using ThermoLink.Services;

namespace ThermoLink.Tests.Services
{
    public class DeviceRegistryTests
    {
        [Fact]
        public void FindById_HuskyGlacier_ReturnsValidatedProfile()
        {
            var profile =
                DeviceRegistry.FindById("husky-glacier");

            Assert.NotNull(profile);
            Assert.True(profile.IsValidated);
            Assert.Equal(0xAA88, profile.VendorId);
            Assert.Equal(0x8666, profile.ProductId);
            Assert.Equal(11, profile.OutputReportLength);
        }

        [Fact]
        public void FindById_RiseMode_ReturnsUnverifiedProfile()
        {
            var profile =
                DeviceRegistry.FindById("rise-mode-aura-ice");

            Assert.NotNull(profile);
            Assert.False(profile.IsValidated);
        }

        [Fact]
        public void FindById_UnknownModel_ReturnsNull()
        {
            Assert.Null(
                DeviceRegistry.FindById("unknown-cooler"));
        }

        [Fact]
        public void FindById_IgnoresCase()
        {
            Assert.NotNull(
                DeviceRegistry.FindById("HUSKY-GLACIER"));
        }

        [Fact]
        public void GetCompatibleProfiles_SharedUsbId_ReturnsCandidates()
        {
            var device = new DeviceInfo(
                0xAA88,
                0x8666,
                "1.0",
                11,
                null,
                null);

            var profiles =
                DeviceRegistry.GetCompatibleProfiles(device);

            Assert.Contains(
                profiles,
                p => p.Id == "husky-glacier");

            Assert.Contains(
                profiles,
                p => p.Id == "rise-mode-aura-ice");
        }

        [Fact]
        public void GetCompatibleProfiles_InvalidReportLength_ReturnsEmpty()
        {
            var device = new DeviceInfo(
                0xAA88,
                0x8666,
                "1.0",
                64,
                null,
                null);

            var profiles =
                DeviceRegistry.GetCompatibleProfiles(device);

            Assert.Empty(profiles);
        }
    }
}