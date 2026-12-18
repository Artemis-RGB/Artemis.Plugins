using System;
using System.Collections.Generic;
using System.Linq;
using Artemis.Core;
using RGB.NET.Core;
using RGB.NET.Devices.Wooting;

namespace Artemis.Plugins.Devices.Wooting.Services.ProfileService;

public sealed class WootingProfileService : ReusableService
{
    private static readonly TimeSpan UpdateInterval = TimeSpan.FromSeconds(2);

    private readonly Plugin _plugin;
    private List<WootingProfileDevice> _devices = [];
    private DateTime _lastUpdate;

    public WootingProfileService(Plugin plugin)
    {
        _plugin = plugin;
    }

    public IList<WootingProfileDevice> Devices => IsActivated ? _devices : Array.Empty<WootingProfileDevice>();

    public void Update()
    {
        if (!IsActivated)
            return;

        DateTime now = DateTime.Now;
        if (now - _lastUpdate < UpdateInterval)
            return;

        _lastUpdate = now;

        // The devices are read through the device provider, so profiles are only known while it is enabled.
        // The indexes stay the ones the SDK gives the connected devices, RGB.NET adds the devices in that order
        List<WootingProfileDevice> devices = [];
        IRGBDeviceProvider provider = _plugin.GetFeature<WootingDeviceProvider>()?.RgbDeviceProvider;
        if (provider != null)
        {
            foreach (WootingRGBDevice device in provider.Devices.OfType<WootingRGBDevice>().Where(d => d.ConnectionState == DeviceConnectionState.Connected))
                devices.Add(new WootingProfileDevice(device.DeviceInfo.Model, device.TryGetActiveProfile(out int profile) ? profile : -1));
        }

        _devices = devices;
    }

    protected override void Activate()
    {
        // Read the profiles with the next update
        _lastUpdate = DateTime.MinValue;
    }

    protected override void Deactivate()
    {
        _devices = [];
    }
}
