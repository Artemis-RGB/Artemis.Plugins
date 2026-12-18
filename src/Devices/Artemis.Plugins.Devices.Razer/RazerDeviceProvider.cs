using System;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.Razer;
using RGB.NET.HID;
using RGBDeviceProvider = RGB.NET.Devices.Razer.RazerDeviceProvider;

namespace Artemis.Plugins.Devices.Razer
{
    // ReSharper disable once UnusedMember.Global
    public class RazerDeviceProvider : DeviceProvider
    {
        private readonly PluginSetting<bool> _loadEmulatorDevices;

        public RazerDeviceProvider(PluginSettings pluginSettings)
        {
            _loadEmulatorDevices = pluginSettings.GetSetting("LoadEmulatorDevices", false);
            _loadEmulatorDevices.SettingChanged += LoadEmulatorDevicesOnSettingChanged;

            // Razer layouts are based on a key map that cannot add LEDs not present in the map
            CreateMissingLedsSupported = false;
        }

        public override void Enable()
        {
        }

        public override void Disable()
        {
        }

        /// <inheritdoc />
        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            RazerDeviceProviderOptions options = new()
            {
                LoadEmulatorDevices = _loadEmulatorDevices.Value ? RazerEndpointType.All : RazerEndpointType.None,
                // Only the known devices, as before. RGB.NET logs the product ids of Razer devices it doesn't know
                Detection = HidDetectionModes.None
            };

            return new RGBDeviceProvider(context.Configure(options), context.LoggerFactory);
        }

        private void LoadEmulatorDevicesOnSettingChanged(object sender, EventArgs e)
        {
            // Fire & forget restarting the provider, if that fails the feature is disabled and shows why
            RestartAsync();
        }
    }
}
