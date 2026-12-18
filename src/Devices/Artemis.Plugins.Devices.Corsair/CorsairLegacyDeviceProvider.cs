using System;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using Artemis.Plugins.Devices.Corsair.Extensions;
using RGB.NET.Core;
using RGB.NET.Devices.CorsairLegacy;
using Serilog;
using RGBDeviceProvider = RGB.NET.Devices.CorsairLegacy.CorsairLegacyDeviceProvider;

namespace Artemis.Plugins.Devices.Corsair
{
    // ReSharper disable once UnusedMember.Global
    public class CorsairLegacyDeviceProvider : DeviceProvider
    {
        private readonly ILogger _logger;
        private readonly Plugin _plugin;

        public CorsairLegacyDeviceProvider(ILogger logger, Plugin plugin)
        {
            _logger = logger;
            _plugin = plugin;

            CanDetectLogicalLayout = true;
            CanDetectPhysicalLayout = true;
            CreateMissingLedsSupported = false;
        }

        public override void Enable()
        {
            if (_plugin.GetFeature<CorsairDeviceProvider>()!.IsEnabled)
                throw new ArtemisPluginException("The legacy Corsair device provider cannot be enabled while the new Corsair device provider is enabled");
        }

        public override void Disable()
        {
        }

        /// <inheritdoc />
        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            // The plugin folder is searched first, RGB.NET finds x64/CUESDK.x64_2019.dll in it. RGB.NET connects again
            // when iCUE restarts or the system wakes up, so the provider doesn't have to be restarted for that
            RGBDeviceProvider rgbDeviceProvider = new(context.Configure(new CorsairLegacyDeviceProviderOptions()), context.LoggerFactory);
            rgbDeviceProvider.StateChanged += RgbDeviceProviderOnStateChanged;
            return rgbDeviceProvider;
        }

        public override string GetLogicalLayout(IRGBDevice keyboard)
        {
            if (keyboard.DeviceInfo is CorsairKeyboardRGBDeviceInfo keyboardInfo)
            {
                // Simply use two-letter country code
                if (keyboardInfo.LogicalLayout == CorsairLogicalKeyboardLayout.US_Int)
                    return "US";
                return keyboardInfo.LogicalLayout.ToString();
            }

            return null;
        }

        public override string GetDeviceLayoutName(ArtemisDevice device)
        {
            // Pumps can have different amounts of LEDs but share the model name "PUMP", by including the LED count in the layout name
            // we can still have different layouts of each type of pump
            if (device.RgbDevice.DeviceInfo.Model.Equals("pump", StringComparison.InvariantCultureIgnoreCase))
                return $"PUMP-{device.RgbDevice.Leds.Count}-ZONE";

            // Early K95 Platinum models used the first key of columns of 3, use alternative layout. The physical layout is
            // added when the layout is looked for
            if (device.IsEarlyK95Platinum())
                return "K95 RGB PLATINUM-ALT";

            return base.GetDeviceLayoutName(device);
        }

        private void RgbDeviceProviderOnStateChanged(object? sender, ProviderStateChangedEventArgs e)
        {
            if (e.NewState != ProviderState.Ready || sender is not RGBDeviceProvider { ProtocolDetails: { } details })
                return;

            _logger.Debug("Corsair SDK details");
            _logger.Debug(" - SDK version: {detail}", details.SdkVersion);
            _logger.Debug(" - SDK protocol version: {detail}", details.SdkProtocolVersion);
            _logger.Debug(" - Server version: {detail}", details.ServerVersion);
            _logger.Debug(" - Server protocol version: {detail}", details.ServerProtocolVersion);
        }
    }
}
