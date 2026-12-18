using System.Collections.Generic;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.Novation;
using RGBDeviceProvider = RGB.NET.Devices.Novation.NovationDeviceProvider;

namespace Artemis.Plugins.Devices.Novation
{
    // ReSharper disable once UnusedMember.Global
    public class NovationDeviceProvider : DeviceProvider
    {
        public override void Enable()
        {
        }

        public override void Disable()
        {
        }

        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            return new RGBDeviceProvider(context.Configure(new NovationDeviceProviderOptions()), context.LoggerFactory);
        }

        /// <inheritdoc />
        public override IEnumerable<string> GetLegacyIdentifiers(IRGBDevice device)
        {
            // RGB.NET 3 used the MIDI port name as the model, RGB.NET 4 the name of the Launchpad. Where they're the same the
            // default legacy identifier already matches. Windows numbers the ports of identical Launchpads ("2- Launchpad MK2"),
            // so RGB.NET 3 never had to number their names
            if (device.DeviceInfo is not NovationRGBDeviceInfo info || (info.PortName == info.Model))
                yield break;

            yield return $"{info.Manufacturer} {info.PortName}-{info.Manufacturer}-{info.PortName}-{info.DeviceType}";
        }
    }
}
