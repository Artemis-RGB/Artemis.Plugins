using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using Artemis.Plugins.Devices.OpenRGB.Settings;
using RGB.NET.Core;
using RGB.NET.Devices.OpenRGB;
using RGBDeviceProvider = RGB.NET.Devices.OpenRGB.OpenRGBDeviceProvider;

namespace Artemis.Plugins.Devices.OpenRGB
{
    [PluginFeature(Name = "OpenRGB Device Provider")]
    public partial class OpenRGBDeviceProvider : DeviceProvider
    {
        private readonly PluginSettings _settings;

        public OpenRGBDeviceProvider(PluginSettings settings)
        {
            _settings = settings;
            CreateMissingLedsSupported = false;
            RemoveExcessiveLedsSupported = true;
        }

        public override void Enable()
        {
        }

        public override void Disable()
        {
        }

        /// <summary>
        ///     Applies the saved servers and options by restarting the RGB.NET provider, does nothing while the feature is disabled.
        /// </summary>
        public Task ApplySettingsAsync()
        {
            return RestartAsync();
        }

        /// <inheritdoc />
        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            OpenRGBDeviceProviderOptions options = new()
            {
                ClientName = "Artemis",
                IncludeDevicesWithoutDirectMode = _settings.GetSetting("ForceAddAllDevices", false).Value
            };

            // Without servers RGB.NET connects to OpenRGB on this computer. Servers that aren't running yet are connected to
            // as soon as they are, RGB.NET keeps trying
            foreach (OpenRGBServerSetting server in OpenRGBSettings.GetServers(_settings).Value)
                options.Servers.Add(new OpenRGBServerDefinition(server.Host, server.Port, server.Key));

            return new RGBDeviceProvider(context.Configure(options), context.LoggerFactory);
        }

        /// <inheritdoc />
        public override IEnumerable<string> GetLegacyIdentifiers(IRGBDevice device)
        {
            if (device.DeviceInfo is not OpenRGBDeviceInfo info)
                yield break;

            // RGB.NET 3 didn't know game controllers and the types newer OpenRGB servers report
            RGBDeviceType legacyType = info.DeviceType is RGBDeviceType.GameController or RGBDeviceType.Chassis or RGBDeviceType.Keypad or RGBDeviceType.Monitor
                ? RGBDeviceType.Unknown
                : info.DeviceType;

            if (info.Zone == null)
            {
                // Otherwise the default legacy identifier already matches
                if (legacyType != info.DeviceType)
                    yield return $"{info.DeviceName}-{info.Manufacturer}-{info.Model}-{legacyType}";
                yield break;
            }

            // RGB.NET 3 gave the devices of all zones and segments of a controller the controller's model and numbered their
            // names in zone and segment order: "Vendor Model", "Vendor Model (2)", ... RGB.NET 4 adds the zone or segment name to
            // the model instead
            if (RgbDeviceProvider == null || !TryGetZonePosition(device, out string controllerKey, out _))
                yield break;

            string model = GetControllerModel(info);
            List<IRGBDevice> zones = [];
            foreach (IRGBDevice other in RgbDeviceProvider.Devices)
            {
                if (other.DeviceInfo is not OpenRGBDeviceInfo otherInfo || otherInfo.Manufacturer != info.Manufacturer || GetControllerModel(otherInfo) != model)
                    continue;

                // RGB.NET 3 numbered the zones of identical controllers in the order of the controllers on the server, which
                // RGB.NET 4 doesn't keep. Rather start with new settings than take those of the other controller
                if (!TryGetZonePosition(other, out string otherControllerKey, out _) || otherControllerKey != controllerKey)
                    yield break;

                zones.Add(other);
            }

            int ordinal = zones.OrderBy(z => GetZonePosition(z).Zone).ThenBy(z => GetZonePosition(z).Segment).ToList().IndexOf(device) + 1;
            if (ordinal == 0)
                yield break;

            string deviceName = ordinal == 1 ? $"{info.Manufacturer} {model}" : $"{info.Manufacturer} {model} ({ordinal})";
            yield return $"{deviceName}-{info.Manufacturer}-{model}-{legacyType}";
        }

        private static string GetControllerModel(OpenRGBDeviceInfo info)
        {
            string name = (info.Segment ?? info.Zone)?.Trim();
            if (string.IsNullOrEmpty(name) || !info.Model.EndsWith(" " + name))
                return info.Model;
            return info.Model[..^(name.Length + 1)];
        }

        private static (int Zone, int Segment) GetZonePosition(IRGBDevice device)
        {
            TryGetZonePosition(device, out _, out (int Zone, int Segment) position);
            return position;
        }

        // The hardware key of zone and segment devices is "server:<key>/<controller>/zone:<index>[/segment:<index>]"
        private static bool TryGetZonePosition(IRGBDevice device, out string controllerKey, out (int Zone, int Segment) position)
        {
            Match match = ZoneKeyRegex().Match(device.Id.HardwareKey);
            if (!match.Success)
            {
                controllerKey = null;
                position = default;
                return false;
            }

            controllerKey = device.Id.HardwareKey[..match.Index];
            position = (int.Parse(match.Groups[1].Value), match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : -1);
            return true;
        }

        [GeneratedRegex(@"/zone:(\d+)(?:/segment:(\d+))?$")]
        private static partial Regex ZoneKeyRegex();
    }
}
