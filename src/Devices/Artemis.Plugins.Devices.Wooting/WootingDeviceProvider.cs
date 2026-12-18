using System;
using System.Collections.Generic;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.Wooting;
using RGBDeviceProvider = RGB.NET.Devices.Wooting.WootingDeviceProvider;

namespace Artemis.Plugins.Devices.Wooting
{
    // ReSharper disable once UnusedMember.Global
    public class WootingDeviceProvider : DeviceProvider
    {
        private const string HardwareKeyPrefix = "model:";

        public WootingDeviceProvider()
        {
            CanDetectPhysicalLayout = true;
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
            // The plugin folder is searched first, RGB.NET finds x64/wooting-rgb-sdk64.dll (and the Linux and macOS libraries) in it
            return new RGBDeviceProvider(context.Configure(new WootingDeviceProviderOptions()), context.LoggerFactory);
        }

        /// <inheritdoc />
        public override IEnumerable<string> GetLegacyIdentifiers(IRGBDevice device)
        {
            // RGB.NET 3 put "Wooting" in front of the model, which already starts with "Wooting" ("Wooting Wooting Two HE"), and
            // numbered identical models in SDK order: "Wooting Wooting Two HE (2)". RGB.NET 4 keeps that order as the number in
            // the hardware key ("model:Wooting Two HE/1"), counting from 0
            IRGBDeviceInfo info = device.DeviceInfo;
            string hardwareKey = device.Id.HardwareKey;
            if (!hardwareKey.StartsWith(HardwareKeyPrefix))
                yield break;

            int separator = hardwareKey.LastIndexOf('/');
            if (separator < 0 || !int.TryParse(hardwareKey.AsSpan(separator + 1), out int ordinal))
                yield break;

            string number = ordinal == 0 ? "" : $" ({ordinal + 1})";
            yield return $"{info.Manufacturer} {info.Model}{number}-{info.Manufacturer}-{info.Model}-{info.DeviceType}";
        }
    }
}
