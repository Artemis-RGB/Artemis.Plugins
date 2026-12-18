using System;
using Artemis.Core;
using RGB.NET.Core;

namespace Artemis.Plugins.Devices.Corsair.Extensions;

public static class DeviceExtensions
{
    public static bool IsEarlyK95Platinum(this ArtemisDevice device)
    {
        // The model name must match and the G6 key should be above the G1 key
        return device.RgbDevice.DeviceInfo.Model.Equals("K95 RGB PLATINUM", StringComparison.InvariantCultureIgnoreCase) &&
               device.RgbDevice.Leds.TryGet(LedId.Keyboard_Programmable6, out Led? g6) &&
               device.RgbDevice.Leds.TryGet(LedId.Keyboard_Programmable1, out Led? g1) &&
               g6.Location.Y < g1.Location.Y;
    }
}