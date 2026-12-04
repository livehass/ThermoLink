using ThermoLink.Models;

namespace ThermoLink.Services
{
    internal static class DeviceIdentifier
    {
        public static (DeviceProfile? Profile, string Source)
            Identify(
                DeviceInfo device,
                string? selectedModel = null)
        {
            if (!string.IsNullOrWhiteSpace(selectedModel))
            {
                var profile =
                    DeviceRegistry.FindById(selectedModel);

                if (profile != null && profile.Matches(device))
                {
                    return (profile, "User selected");
                }

                return (null, "Selected profile does not match");
            }

            var detectedProfile =
                DeviceRegistry.FindByProductName(device);

            if (detectedProfile != null)
            {
                return (detectedProfile, "USB product name");
            }

            return (null, "Commercial model unknown");
        }

        public static string GetManufacturerName(
            DeviceInfo device)
        {
            return device.Manufacturer?.Trim() switch
            {
                "\u94ED\u7814\u79D1\u6280"
                    => "Mingyan Technology",

                null or "" => "Unknown manufacturer",

                var manufacturer => manufacturer
            };
        }

        public static string GetProductName(DeviceInfo device)
        {
            return device.ProductName?.Trim() switch
            {
                "\u6E29\u5EA6\u663E\u793A" +
                "HID\u8BBE\u5907"
                    => "Temperature Display HID Device",

                null or "" => "Unknown USB product",

                var product => product
            };
        }
    }
}