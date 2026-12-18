using System.Collections.Generic;
using System.Linq;
using Artemis.Core;

namespace Artemis.Plugins.Devices.OpenRGB.Settings
{
    internal static class OpenRGBSettings
    {
        private const string DefaultHost = "127.0.0.1";
        private const int DefaultPort = 6742;

        /// <summary>
        ///     Gets the servers setting, migrated from the one the plugin stored with RGB.NET 3 the first time.
        /// </summary>
        public static PluginSetting<List<OpenRGBServerSetting>> GetServers(PluginSettings settings)
        {
            PluginSetting<List<OpenRGBServerSetting>> servers = settings.GetSetting<List<OpenRGBServerSetting>>("Servers");
            if (servers.Value != null)
                return servers;

            // RGB.NET 3 stored its own server type, RGB.NET 4's type can't read it. The old setting is left as it is
            PluginSetting<List<LegacyServerDefinition>> legacyServers = settings.GetSetting<List<LegacyServerDefinition>>("DeviceDefinitions");
            servers.Value = legacyServers.Value == null
                ? [CreateServer(DefaultHost, DefaultPort)]
                : legacyServers.Value.Where(s => !string.IsNullOrWhiteSpace(s?.Ip)).Select(s => CreateServer(s.Ip.Trim(), s.Port)).ToList();
            servers.Save();

            return servers;
        }

        /// <summary>
        ///     Sets the key of servers that don't have one yet to their host and port, the key RGB.NET would use for them.
        /// </summary>
        public static void AssignKeys(IEnumerable<OpenRGBServerSetting> servers)
        {
            foreach (OpenRGBServerSetting server in servers)
                if (string.IsNullOrWhiteSpace(server.Key))
                    server.Key = $"{server.Host}:{server.Port}";
        }

        private static OpenRGBServerSetting CreateServer(string host, int port) => new() {Host = host, Port = port, Key = $"{host}:{port}"};

        // The part of RGB.NET 3's OpenRGBServerDefinition that's still used. The client name was set per server, RGB.NET 4 uses
        // one for all of them
        private sealed class LegacyServerDefinition
        {
            public string Ip { get; set; }
            public int Port { get; set; }
        }
    }
}
