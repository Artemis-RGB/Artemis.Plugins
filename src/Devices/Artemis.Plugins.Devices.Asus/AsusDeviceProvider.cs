using System.Collections.Generic;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.Asus;
using RGBDeviceProvider = RGB.NET.Devices.Asus.AsusDeviceProvider;

namespace Artemis.Plugins.Devices.Asus
{
    // ReSharper disable once UnusedMember.Global
    [PluginFeature(Name = "ASUS Device Provider")]
    public class AsusDeviceProvider : DeviceProvider
    {
        public AsusDeviceProvider()
        {
            // The ASUS SDK does not handle extra LEDs very well at all (stack corruption and all that!)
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
            return new RGBDeviceProvider(context.Configure(new AsusDeviceProviderOptions()), context.LoggerFactory);
        }

        /// <inheritdoc />
        public override IEnumerable<string> GetLegacyIdentifiers(IRGBDevice device)
        {
            // RGB.NET 3 named mainboards "Asus Motherboard" and notebook keyboards "Asus Keyboard", RGB.NET 4 leaves out the
            // manufacturer. The number RGB.NET adds to the names of identical devices is the same in both
            IRGBDeviceInfo info = device.DeviceInfo;
            string legacyModel = info switch
            {
                {DeviceType: RGBDeviceType.Mainboard, Model: "Motherboard"} => "Asus Motherboard",
                {DeviceType: RGBDeviceType.Keyboard, Model: "Keyboard"} => "Asus Keyboard",
                _ => null
            };
            if (legacyModel == null)
                yield break;

            string baseName = $"{info.Manufacturer} {info.Model}";
            string number = info.DeviceName.StartsWith(baseName) ? info.DeviceName[baseName.Length..] : "";
            yield return $"{info.Manufacturer} {legacyModel}{number}-{info.Manufacturer}-{legacyModel}-{info.DeviceType}";
        }
    }
}
