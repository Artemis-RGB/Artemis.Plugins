using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.SteelSeries;
using RGBDeviceProvider = RGB.NET.Devices.SteelSeries.SteelSeriesDeviceProvider;

namespace Artemis.Plugins.Devices.SteelSeries
{
    // ReSharper disable once UnusedMember.Global
    [PluginFeature(Name = "SteelSeries Device Provider")]
    public class SteelSeriesDeviceProvider : DeviceProvider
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
            // RGB.NET logs the product ids of SteelSeries devices it doesn't know
            return new RGBDeviceProvider(context.Configure(new SteelSeriesDeviceProviderOptions()), context.LoggerFactory);
        }
    }
}
