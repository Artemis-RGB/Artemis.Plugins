using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Artemis.Core;
using Artemis.Core.DeviceProviders;
using Artemis.Plugins.Devices.Debug.Settings;
using RGB.NET.Core;
using RGB.NET.Devices.Debug;
using Serilog;
using RGBDeviceProvider = RGB.NET.Devices.Debug.DebugDeviceProvider;

namespace Artemis.Plugins.Devices.Debug
{
    // ReSharper disable once UnusedMember.Global
    public class DebugDeviceProvider : DeviceProvider
    {
        // The layouts of the simulated devices by their hardware key, the layout path
        private readonly ConcurrentDictionary<string, ArtemisLayout> _deviceLayouts = new();
        private readonly ILogger _logger;
        private readonly PluginSettings _settings;

        public DebugDeviceProvider(PluginSettings settings, ILogger logger)
        {
            _settings = settings;
            _logger = logger;
        }

        /// <inheritdoc />
        public override bool TurnOffLedsOnStop => _settings.GetSetting("TurnOffLedsOnDisable", true).Value;

        public override void Enable()
        {
        }

        public override void Disable()
        {
        }

        /// <summary>
        ///     Applies the saved device definitions while the provider runs: devices of new definitions arrive, devices of
        ///     removed definitions are unplugged and devices whose layout has other LEDs now are replaced
        /// </summary>
        public void ApplyDefinitions()
        {
            if (RgbDeviceProvider is RGBDeviceProvider rgbDeviceProvider)
                SimulateDevices(rgbDeviceProvider);
        }

        /// <inheritdoc />
        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            _deviceLayouts.Clear();
            RGBDeviceProvider rgbDeviceProvider = new(context.Configure(new DebugDeviceProviderOptions()), context.LoggerFactory);
            SimulateDevices(rgbDeviceProvider);
            return rgbDeviceProvider;
        }

        public override ArtemisLayout LoadLayout(ArtemisDevice rgbDevice)
        {
            return _deviceLayouts.TryGetValue(rgbDevice.RgbDevice.Id.HardwareKey, out ArtemisLayout layout) ? layout : base.LoadLayout(rgbDevice);
        }

        // Every definition is a device identified by its layout path, so it keeps its settings across restarts
        private void SimulateDevices(RGBDeviceProvider rgbDeviceProvider)
        {
            PluginSetting<List<DeviceDefinition>> definitions = _settings.GetSetting("DeviceDefinitions", new List<DeviceDefinition>());
            HashSet<string> layoutPaths = (definitions.Value ?? new List<DeviceDefinition>())
                .Where(d => !string.IsNullOrWhiteSpace(d.Layout))
                .Select(d => d.Layout.Trim())
                .ToHashSet();

            foreach (string layoutPath in _deviceLayouts.Keys.Where(k => !layoutPaths.Contains(k)).ToList())
            {
                _deviceLayouts.TryRemove(layoutPath, out _);
                rgbDeviceProvider.SimulateDepart(new DeviceId(rgbDeviceProvider.Name, layoutPath));
            }

            foreach (string layoutPath in layoutPaths)
            {
                ArtemisLayout layout = new(layoutPath);
                if (!layout.IsValid)
                {
                    _logger.Warning("Debug device layout {LayoutPath} couldn't be loaded: {Error}", layoutPath, layout.LoadError);
                    continue;
                }

                // The layout first, a device that is replaced loads it again
                _deviceLayouts[layoutPath] = layout;
                rgbDeviceProvider.SimulateArrive(layout.RgbLayout, layoutPath);
            }
        }
    }
}
