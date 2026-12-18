using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Artemis.Core;
using Artemis.Core.Services;
using Artemis.Plugins.Devices.OpenRGB.Settings;
using Artemis.UI.Shared;
using Artemis.UI.Shared.Services;
using ReactiveUI;

namespace Artemis.Plugins.Devices.OpenRGB.ViewModels
{
    public class OpenRGBConfigurationDialogViewModel : PluginConfigurationViewModel
    {
        private readonly PluginSetting<List<OpenRGBServerSetting>> _definitions;
        private readonly PluginSetting<bool> _forceAddAllDevicesSetting;
        private readonly IPluginManagementService _pluginManagementService;
        private readonly IWindowService _windowService;
        private bool _forceAddAllDevices;

        public OpenRGBConfigurationDialogViewModel(Plugin plugin, PluginSettings settings, IPluginManagementService pluginManagementService, IWindowService windowService) : base(plugin)
        {
            _pluginManagementService = pluginManagementService;
            _windowService = windowService;
            _definitions = OpenRGBSettings.GetServers(settings);
            _forceAddAllDevicesSetting = settings.GetSetting("ForceAddAllDevices", false);

            Definitions = new ObservableCollection<OpenRGBServerSetting>(_definitions.Value);
            ForceAddAllDevices = _forceAddAllDevicesSetting.Value;
            DeleteDefinition = ReactiveCommand.Create<OpenRGBServerSetting>(ExecuteDeleteDefinition);
        }

        public ReactiveCommand<OpenRGBServerSetting, Unit> DeleteDefinition { get; }

        public ObservableCollection<OpenRGBServerSetting> Definitions { get; }

        public bool ForceAddAllDevices
        {
            get => _forceAddAllDevices;
            set => this.RaiseAndSetIfChanged(ref _forceAddAllDevices, value);
        }

        public void AddDefinition()
        {
            Definitions.Add(new OpenRGBServerSetting());
        }

        private void ExecuteDeleteDefinition(OpenRGBServerSetting def)
        {
            Definitions.Remove(def);
        }

        public void SaveChanges()
        {
            // Ignore empty definitions
            _definitions.Value.Clear();
            _definitions.Value.AddRange(Definitions.Where(d => !string.IsNullOrWhiteSpace(d.Host)));
            OpenRGBSettings.AssignKeys(_definitions.Value);
            _definitions.Save();

            _forceAddAllDevicesSetting.Value = ForceAddAllDevices;
            _forceAddAllDevicesSetting.Save();

            // Fire & forget re-enabling the plugin
            Task.Run(() =>
            {
                OpenRGBDeviceProvider deviceProvider = Plugin.GetFeature<OpenRGBDeviceProvider>();
                if (deviceProvider == null || !deviceProvider.IsEnabled) return;
                _pluginManagementService.DisablePluginFeature(deviceProvider, false);
                _pluginManagementService.EnablePluginFeature(deviceProvider, false);
            });
            Close();
        }

        public async Task Cancel()
        {
            if (!await _windowService.ShowConfirmContentDialog("Discard changes", "Do you want to discard any changes you made?"))
                return;

            _definitions.RejectChanges();
            _forceAddAllDevicesSetting.RejectChanges();
            Close();
        }
    }
}