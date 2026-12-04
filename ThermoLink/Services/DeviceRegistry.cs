using ThermoLink.Models;

namespace ThermoLink.Services
{
    internal static class DeviceRegistry
    {
        private static readonly DeviceProfile[] Profiles =
        {
            new DeviceProfile(
                Id: "husky-glacier",
                Brand: "Husky",
                Model: "Glacier",
                VendorId: 0xAA88,
                ProductId: 0x8666,
                OutputReportLength: 11,
                IsValidated: true
            ),

            new DeviceProfile(
                Id: "rise-mode-aura-ice",
                Brand: "Rise Mode",
                Model: "Aura Ice",
                VendorId: 0xAA88,
                ProductId: 0x8666,
                OutputReportLength: 11,
                IsValidated: false
            )
        };

        public static DeviceProfile? FindById(string id)
        {
            return Profiles.FirstOrDefault(profile =>
                profile.Id.Equals(
                    id,
                    StringComparison.OrdinalIgnoreCase));
        }

        public static DeviceProfile? FindByProductName(
            DeviceInfo device)
        {
            return Profiles.FirstOrDefault(profile =>
                profile.Matches(device) &&
                string.Equals(
                    profile.DisplayName,
                    device.ProductName?.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public static IReadOnlyList<DeviceProfile>
            GetCompatibleProfiles(DeviceInfo device)
        {
            return Profiles
                .Where(profile => profile.Matches(device))
                .ToList();
        }
    }
}