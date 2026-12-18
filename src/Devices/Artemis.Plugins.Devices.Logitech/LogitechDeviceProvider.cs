using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;
using RGB.NET.Devices.Logitech;
using Serilog;
using RGBDeviceProvider = RGB.NET.Devices.Logitech.LogitechDeviceProvider;

namespace Artemis.Plugins.Devices.Logitech
{
    public class LogitechDeviceProvider : DeviceProvider
    {
        private static readonly string[] LogitechProcesses = ["lghub_agent", "lghub_system_tray", "lghub", "LCore"];

        private readonly ILogger _logger;

        public LogitechDeviceProvider(ILogger logger)
        {
            _logger = logger;
        }

        public override void Enable()
        {
            SdkHelper.EnsureSdkAvailable(_logger);
        }

        public override void Disable()
        {
        }

        /// <inheritdoc />
        protected override IRGBDeviceProvider CreateRgbDeviceProvider(DeviceProviderContext context)
        {
            // The plugin folder is searched first, RGB.NET finds x64/LogitechLedEnginesWrapper.dll in it. RGB.NET also logs
            // Logitech USB devices it has no definition for
            return new RGBDeviceProvider(context.Configure(new LogitechDeviceProviderOptions()), context.LoggerFactory);
        }

        /// <inheritdoc />
        public override Task OnControlReleasedAsync()
        {
            // The SDK can't hand the devices back, kill the Logitech software instead. It's started again when Artemis takes
            // the devices back
            foreach (Process process in Process.GetProcesses().Where(p => LogitechProcesses.Contains(p.ProcessName)))
            {
                try
                {
                    process.Kill();
                }
                catch (Exception e)
                {
                    _logger.Warning(e, "Failed to stop Logitech process {name}", process.ProcessName);
                }
            }

            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public override Task OnControlResumingAsync()
        {
            try
            {
                SdkHelper.EnsureSdkAvailable(_logger);
            }
            catch (Exception e)
            {
                _logger.Warning(e, "Failed to start the Logitech software");
            }

            return Task.CompletedTask;
        }
    }
}
