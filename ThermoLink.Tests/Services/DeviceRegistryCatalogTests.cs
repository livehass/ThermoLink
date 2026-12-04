using ThermoLink.Services;
using Xunit;

namespace ThermoLink.Tests.Services
{
    public class DeviceRegistryCatalogTests
    {
        [Fact]
        public void GetProfiles_ContainsRegisteredCoolerModels()
        {
            var profiles = DeviceRegistry.GetProfiles();
            Assert.Contains(profiles, p => p.Id == "husky-glacier" && p.IsValidated);
            Assert.Contains(profiles, p => p.Id == "rise-mode-aura-ice" && !p.IsValidated);
        }

        [Fact]
        public void GetProfiles_HasUniqueIds()
        {
            var profiles = DeviceRegistry.GetProfiles();
            Assert.Equal(profiles.Count, profiles.Select(p => p.Id)
                .Distinct(StringComparer.OrdinalIgnoreCase).Count());
        }
    }
}
