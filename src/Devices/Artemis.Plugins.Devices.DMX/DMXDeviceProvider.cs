using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using Artemis.Plugins.Devices.DMX.Settings;
using RGB.NET.Core;
using RGB.NET.Devices.DMX;
using RGB.NET.Devices.DMX.E131;
using Serilog;
using RGBDeviceProvider = RGB.NET.Devices.DMX.DMXDeviceProvider;

namespace Artemis.Plugins.Devices.DMX
{
    // ReSharper disable once UnusedMember.Global
    [PluginFeature(Name = "DMX Device Provider")]
    public class DMXDeviceProvider : DeviceProvider
    {
        private readonly ILogger _logger;
        private readonly PluginSettings _settings;

        public DMXDeviceProvider(ILogger logger, PluginSettings settings)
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
            DMXDeviceProviderOptions options = new();
            foreach (DeviceDefinition deviceDefinition in _settings.GetSetting("DeviceDefinitions", new List<DeviceDefinition>()).Value)
            {
                E131DMXDeviceDefinition definition = new(deviceDefinition.Hostname)
                {
                    Port = deviceDefinition.Port,
                    Manufacturer = deviceDefinition.Manufacturer ?? "Artemis",
                    Model = deviceDefinition.Model ?? "DMX Device",
                    Universe = deviceDefinition.Universe
                };

                try
                {
                    for (int i = 0; i < deviceDefinition.LedDefinitions.Count; i++)
                    {
                        LedDefinition ledDefinition = deviceDefinition.LedDefinitions[i];
                        definition.AddLed(LedId.LedStripe1 + i, ledDefinition.R, ledDefinition.G, ledDefinition.B);
                    }
                }
                catch (ArgumentException e)
                {
                    // A channel outside of the universe, skip the device like RGB.NET skips other invalid definitions
                    _logger.Warning(e, "Skipping DMX device {name} at {hostname}: {message}", deviceDefinition.Name, deviceDefinition.Hostname, e.Message);
                    continue;
                }

                options.DeviceDefinitions.Add(definition);
            }

            // RGB.NET skips definitions it can't use, logs them and reports them as problems of the provider
            return new RGBDeviceProvider(context.Configure(options), context.LoggerFactory);
        }
    }
}
