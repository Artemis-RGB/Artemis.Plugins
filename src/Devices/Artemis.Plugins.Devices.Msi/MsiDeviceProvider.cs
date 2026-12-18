using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.Msi;
using RGBDeviceProvider = RGB.NET.Devices.Msi.MsiDeviceProvider;

namespace Artemis.Plugins.Devices.Msi
{
    // ReSharper disable once UnusedMember.Global
    [PluginFeature(Name = "MSI Device Provider")]
    public class MsiDeviceProvider : DeviceProvider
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
            // The plugin folder is searched first, RGB.NET finds x64/MysticLight_SDK.dll in it
            return new RGBDeviceProvider(context.Configure(new MsiDeviceProviderOptions()), context.LoggerFactory);
        }
    }
}
