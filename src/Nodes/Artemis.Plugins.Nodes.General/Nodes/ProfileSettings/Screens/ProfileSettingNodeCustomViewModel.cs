using System.Collections.ObjectModel;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Artemis.Core;
using Artemis.Plugins.Nodes.General.Nodes.ProfileSettings.Commands;
using Artemis.UI.Shared.Services.NodeEditor;
using Artemis.UI.Shared.VisualScripting;
using ReactiveUI;

namespace Artemis.Plugins.Nodes.General.Nodes.ProfileSettings.Screens;

public class ProfileSettingNodeCustomViewModel : CustomNodeViewModel
{
    private readonly ProfileSettingNode _node;
    private readonly INodeEditorService _nodeEditorService;

    public ProfileSettingNodeCustomViewModel(ProfileSettingNode node, INodeScript script, INodeEditorService nodeEditorService) : base(node, script)
    {
        _node = node;
        _nodeEditorService = nodeEditorService;

        this.WhenActivated(d =>
        {
            ProfileConfiguration? profileConfiguration = _node.ProfileConfiguration;
            if (profileConfiguration == null)
                return;

            Observable.FromEventPattern(x => profileConfiguration.ConfigurationChanged += x, x => profileConfiguration.ConfigurationChanged -= x)
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(_ => GetSettings())
                .DisposeWith(d);
            GetSettings();
        });

        NodeModified += (_, _) => this.RaisePropertyChanged(nameof(SelectedSetting));
    }

    public ObservableCollection<ConfigurationInputItem> Settings { get; } = new();

    public bool OutsideProfileContext => _node.ProfileConfiguration == null;
    public bool HasNoSettings => !OutsideProfileContext && Settings.Count == 0;

    public ConfigurationInputItem? SelectedSetting
    {
        get => _node.Setting;
        set
        {
            if (value != null && !Equals(_node.Setting, value))
                _nodeEditorService.ExecuteCommand(Script, new UpdateProfileSettingNodeSetting(_node, value));
        }
    }

    private void GetSettings()
    {
        List<ConfigurationInputItem> settings = _node.ProfileConfiguration?.ConfigurationInputItems.ToList() ?? [];

        // Values change far more often than the settings themselves, only rebuild when the list actually changed
        if (!settings.SequenceEqual(Settings))
        {
            Settings.Clear();
            foreach (ConfigurationInputItem setting in settings)
                Settings.Add(setting);
            this.RaisePropertyChanged(nameof(HasNoSettings));
        }

        this.RaisePropertyChanged(nameof(SelectedSetting));
    }
}
