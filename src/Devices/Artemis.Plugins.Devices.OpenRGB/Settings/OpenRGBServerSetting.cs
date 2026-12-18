namespace Artemis.Plugins.Devices.OpenRGB.Settings
{
    /// <summary>
    ///     An OpenRGB SDK server Artemis connects to.
    /// </summary>
    public class OpenRGBServerSetting
    {
        public string Host { get; set; } = "127.0.0.1";

        public int Port { get; set; } = 6742;

        /// <summary>
        ///     Gets or sets the key the ids of the server's devices start with. It's set to the host and port when the server
        ///     is first saved and kept after that, so changing the address of a server keeps the settings of its devices.
        /// </summary>
        public string Key { get; set; }
    }
}
