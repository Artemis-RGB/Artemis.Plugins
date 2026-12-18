using System.Collections.Generic;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.PicoPi;
using RGBDeviceProvider = RGB.NET.Devices.PicoPi.PicoPiDeviceProvider;

namespace Artemis.Plugins.Devices.PicoPi
{
    // ReSharper disable once UnusedMember.Global
    [PluginFeature(Name = "PicoPi Device Provider")]
    public class PicoPiDeviceProvider : DeviceProvider
    {
        public override void Enable()
        {
        }

        public override void Disable()
        {
        }

        /// <inheritdoc />
        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            // Bulk updates need libusb, which isn't shipped with the plugin yet. Without it RGB.NET logs that and uses HID
            return new RGBDeviceProvider(context.Configure(new PicoPiDeviceProviderOptions()), context.LoggerFactory);
        }

        /// <inheritdoc />
        public override IEnumerable<string> GetLegacyIdentifiers(IRGBDevice device)
        {
            // RGB.NET 3 put the board id and the channel into the name, RGB.NET 4 only into the device id
            if (device.DeviceInfo is not PicoPiRGBDeviceInfo info)
                yield break;

            yield return $"{info.Manufacturer} {info.Model} {info.Id} (Channel {info.Channel})-{info.Manufacturer}-{info.Model}-{info.DeviceType}";
        }
    }
}
