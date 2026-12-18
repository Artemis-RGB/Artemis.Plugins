using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.CoolerMaster;
using RGBDeviceProvider = RGB.NET.Devices.CoolerMaster.CoolerMasterDeviceProvider;

namespace Artemis.Plugins.Devices.CoolerMaster
{
    // ReSharper disable once UnusedMember.Global
    [PluginFeature(Name = "CoolerMaster Device Provider")]
    public class CoolerMasterDeviceProvider : DeviceProvider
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
            // The plugin folder is searched first, RGB.NET finds x64/CMSDK.dll in it
            return new RGBDeviceProvider(context.Configure(new CoolerMasterDeviceProviderOptions()), context.LoggerFactory);
        }
    }
}
