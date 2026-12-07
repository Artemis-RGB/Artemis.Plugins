using Artemis.Core;
using Artemis.Plugins.Nodes.General.Nodes.ProfileSettings.Screens;

namespace Artemis.Plugins.Nodes.General.Nodes.ProfileSettings;

[Node("Profile setting", "Outputs the value of one of the profile's settings", "Profile")]
public class ProfileSettingNode : Node<ProfileSettingNodeEntity, ProfileSettingNodeCustomViewModel>, IDisposable
{
    private readonly object _settingLock = new();
    private ConfigurationInputItem? _setting;

    public ProfileSettingNode() : base("Profile setting", "Outputs the value of one of the profile's settings")
    {
        Output = CreateOutputPin(typeof(object));
    }

    public OutputPin Output { get; }

    /// <summary>
    ///     Gets the profile whose settings the node can read, <see langword="null" /> outside profile scripts.
    /// </summary>
    public ProfileConfiguration? ProfileConfiguration { get; private set; }

    /// <summary>
    ///     Gets the setting the node outputs the value of.
    /// </summary>
    public ConfigurationInputItem? Setting
    {
        get => _setting;
        private set => SetAndNotify(ref _setting, value);
    }

    public override void Initialize(INodeScript script)
    {
        ProfileConfiguration = script.Context switch
        {
            Profile profile => profile.Configuration,
            ProfileConfiguration profileConfiguration => profileConfiguration,
            _ => null
        };

        if (ProfileConfiguration != null)
            ProfileConfiguration.ConfigurationChanged += ProfileConfigurationOnConfigurationChanged;

        LoadSetting();
    }

    public override void Evaluate()
    {
        lock (_settingLock)
        {
            Output.Value = Setting?.BaseValue;
        }
    }

    public void ChangeSetting(ConfigurationInputItem? setting)
    {
        Storage = new ProfileSettingNodeEntity {SettingId = setting?.Id ?? Guid.Empty};
        LoadSetting();
    }

    public void Dispose()
    {
        if (ProfileConfiguration != null)
            ProfileConfiguration.ConfigurationChanged -= ProfileConfigurationOnConfigurationChanged;
    }

    private void LoadSetting()
    {
        lock (_settingLock)
        {
            Setting = Storage == null ? null : ProfileConfiguration?.ConfigurationInputItems.FirstOrDefault(i => i.Id == Storage.SettingId);
            if (Setting == null)
                return;

            Output.ChangeType(Setting.ValueType);
        }
    }

    // Settings are added and removed while the profile is being designed
    private void ProfileConfigurationOnConfigurationChanged(object? sender, EventArgs e)
    {
        LoadSetting();
    }
}

public class ProfileSettingNodeEntity
{
    public Guid SettingId { get; set; }
}
