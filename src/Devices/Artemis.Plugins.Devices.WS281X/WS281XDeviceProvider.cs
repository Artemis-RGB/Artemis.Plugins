using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using Artemis.Plugins.Devices.WS281X.Settings;
using RGB.NET.Core;
using RGB.NET.Devices.WS281X;
using RGB.NET.Devices.WS281X.Arduino;
using Serilog;
using RGBDeviceProvider = RGB.NET.Devices.WS281X.WS281XDeviceProvider;

namespace Artemis.Plugins.Devices.WS281X
{
    // ReSharper disable once UnusedMember.Global
    [PluginFeature(Name = "WS281X Device Provider")]
    public class WS281XDeviceProvider : DeviceProvider
    {
        private readonly ILogger _logger;
        private readonly PluginSettings _settings;

        public WS281XDeviceProvider(ILogger logger, PluginSettings settings)
        {
            _logger = logger;
            _settings = settings;
        }

        /// <inheritdoc />
        public override bool TurnOffLedsOnStop => _settings.GetSetting("TurnOffLedsOnShutdown", false).Value;

        public override void Enable()
        {
        }

        public override void Disable()
        {
        }

        /// <summary>
        ///     Applies the saved device definitions by restarting the RGB.NET provider, does nothing while the feature is disabled.
        /// </summary>
        public Task ApplyDefinitionsAsync()
        {
            return RestartAsync();
        }

        /// <inheritdoc />
        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            WS281XDeviceProviderOptions options = new();
            foreach (DeviceDefinition deviceDefinition in _settings.GetSetting("DeviceDefinitions", new List<DeviceDefinition>()).Value ?? [])
            {
                // Ports that aren't there (yet) are watched by RGB.NET, the device appears once the port does
                if (deviceDefinition.Type == DeviceDefinitionType.Arduino)
                    options.DeviceDefinitions.Add(new ArduinoWS281XDeviceDefinition(deviceDefinition.Port, deviceDefinition.Speed));
                else
                    _logger.Warning("Skipping WS281X device {name}, {type} devices are no longer supported", deviceDefinition.Name, deviceDefinition.Type);
            }

            // RGB.NET skips definitions it can't use, logs them and reports them as problems of the provider
            return new RGBDeviceProvider(context.Configure(options), context.LoggerFactory);
        }

        /// <inheritdoc />
        public override IEnumerable<string> GetLegacyIdentifiers(IRGBDevice device)
        {
            if (device.DeviceInfo is not WS281XRGBDeviceInfo info || RgbDeviceProvider == null)
                yield break;

            // RGB.NET 3 named the channels of an Arduino "Arduino WS2812 USB (COM3) [n]", numbering the channels that have LEDs from 1.
            // RGB.NET 4 keeps the port and channel in the device id instead
            int ordinal = RgbDeviceProvider.Devices
                                           .Select(d => d.DeviceInfo)
                                           .OfType<WS281XRGBDeviceInfo>()
                                           .Count(i => i.Address == info.Address && i.Channel <= info.Channel);
            if (ordinal == 0)
                yield break;

            yield return $"Arduino WS2812 USB ({info.Address}) [{ordinal}]-Arduino-WS2812 USB-{RGBDeviceType.LedStripe}";
        }
    }
}
