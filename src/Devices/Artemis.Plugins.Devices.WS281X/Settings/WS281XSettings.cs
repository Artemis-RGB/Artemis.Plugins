using System.Collections.Generic;
using Artemis.Core;
using RGB.NET.Devices.WS281X.Arduino;

namespace Artemis.Plugins.Devices.WS281X.Settings
{
    internal static class WS281XSettings
    {
        private const int LegacyArduinoBaudRate = 115200;

        /// <summary>
        ///     Gets the device definitions setting, migrated to the current version of the plugin the first time.
        /// </summary>
        public static PluginSetting<List<DeviceDefinition>> GetDefinitions(PluginSettings settings)
        {
            PluginSetting<List<DeviceDefinition>> definitions = settings.GetSetting("DeviceDefinitions", new List<DeviceDefinition>());

            // The setting may be loaded with a null list
            if (definitions.Value == null)
            {
                definitions.Value = [];
                definitions.Save();
            }

            PluginSetting<int> version = settings.GetSetting("DefinitionsVersion", 0);
            if (version.Value < 1)
            {
                // The sketch of RGB.NET 3 ran at 115200 baud, the sketch of RGB.NET 4 at 500000. Every Arduino needs the new sketch,
                // so the old default moves to the new one. Other speeds were chosen on purpose and are kept
                foreach (DeviceDefinition definition in definitions.Value)
                    if (definition is {Type: DeviceDefinitionType.Arduino, Speed: LegacyArduinoBaudRate})
                        definition.Speed = ArduinoWS281XDeviceDefinition.DEFAULT_BAUD_RATE;

                definitions.Save();
                version.Value = 1;
                version.Save();
            }

            return definitions;
        }
    }
}
