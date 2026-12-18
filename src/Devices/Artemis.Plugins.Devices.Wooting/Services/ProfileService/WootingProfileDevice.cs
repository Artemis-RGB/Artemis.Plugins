namespace Artemis.Plugins.Devices.Wooting.Services.ProfileService;

public class WootingProfileDevice
{
    public WootingProfileDevice(string model, int profile)
    {
        Model = model;
        Profile = profile;
    }

    public string Model { get; }

    /// <summary>
    ///     Gets the active profile of the device, or -1 if it couldn't be read.
    /// </summary>
    public int Profile { get; }
}
