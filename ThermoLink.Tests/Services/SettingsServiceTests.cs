using System.Text.Json;
using Xunit;
using ThermoLink.Models;
using ThermoLink.Services;

namespace ThermoLink.Tests.Services
{
    public class SettingsServiceTests : IDisposable
    {
        private readonly string _testDirectory;
        private readonly SettingsService _service;

        public SettingsServiceTests()
        {
            _testDirectory = Path.Combine(
                Path.GetTempPath(),
                "ThermoLink.Tests",
                Guid.NewGuid().ToString());

            _service = new SettingsService(_testDirectory);
        }

        [Fact]
        public void Load_MissingFile_ReturnsDefaultSettings()
        {
            var settings = _service.Load();

            Assert.Null(settings.SelectedModel);
            Assert.Equal(1000, settings.UpdateIntervalMs);
            Assert.Equal(3000, settings.ReconnectIntervalMs);
        }

        [Fact]
        public void Save_CreatesConfigurationFile()
        {
            _service.Save(new AppSettings());

            Assert.True(File.Exists(_service.SettingsPath));
        }

        [Fact]
        public void SaveAndLoad_PreservesSettings()
        {
            var expected = new AppSettings
            {
                SelectedModel = "husky-glacier",
                UpdateIntervalMs = 750,
                ReconnectIntervalMs = 5000
            };

            _service.Save(expected);

            var actual = _service.Load();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Save_OverwritesPreviousSettings()
        {
            _service.Save(new AppSettings());

            var updated = new AppSettings
            {
                SelectedModel = "husky-glacier"
            };

            _service.Save(updated);

            Assert.Equal(updated, _service.Load());
        }

        [Fact]
        public void Validate_DefaultSettings_AreAccepted()
        {
            SettingsService.Validate(new AppSettings());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(499)]
        [InlineData(1001)]
        public void Validate_InvalidUpdateInterval_ThrowsException(
            int interval)
        {
            var settings = new AppSettings
            {
                UpdateIntervalMs = interval
            };

            Assert.Throws<InvalidDataException>(
                () => SettingsService.Validate(settings));
        }

        [Theory]
        [InlineData(999)]
        [InlineData(60001)]
        [InlineData(-1)]
        public void Validate_InvalidReconnectInterval_ThrowsException(
            int interval)
        {
            var settings = new AppSettings
            {
                ReconnectIntervalMs = interval
            };

            Assert.Throws<InvalidDataException>(
                () => SettingsService.Validate(settings));
        }

        [Fact]
        public void Validate_UnknownCoolerProfile_ThrowsException()
        {
            var settings = new AppSettings
            {
                SelectedModel = "invalid-model"
            };

            Assert.Throws<InvalidDataException>(
                () => SettingsService.Validate(settings));
        }

        [Fact]
        public void Load_InvalidJson_ThrowsException()
        {
            Directory.CreateDirectory(_testDirectory);

            File.WriteAllText(
                _service.SettingsPath,
                "{ invalid json");

            Assert.Throws<JsonException>(
                () => _service.Load());
        }

        [Fact]
        public void Save_InvalidSettings_DoesNotOverwriteValidFile()
        {
            var valid = new AppSettings
            {
                SelectedModel = "husky-glacier"
            };

            _service.Save(valid);

            var invalid = new AppSettings
            {
                UpdateIntervalMs = -1
            };

            Assert.Throws<InvalidDataException>(
                () => _service.Save(invalid));

            Assert.Equal(valid, _service.Load());
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(
                    _testDirectory,
                    recursive: true);
            }
        }
    }
}