using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive;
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
    private List<(string Section, ConfigurationInputItem Setting)> _shown = [];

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

            // Storage changes before the node loads the setting it points at, so follow the setting itself
            Observable.FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(x => _node.PropertyChanged += x, x => _node.PropertyChanged -= x)
                .Where(e => e.EventArgs.PropertyName == nameof(ProfileSettingNode.Setting))
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(_ => this.RaisePropertyChanged(nameof(SelectedPath)))
                .DisposeWith(d);
        });
    }

    /// <summary>
    ///     Gets the sections of the profile that have settings a script can read, with those settings.
    /// </summary>
    public ObservableCollection<ProfileSettingSectionViewModel> Sections { get; } = [];

    public bool OutsideProfileContext => _node.ProfileConfiguration == null;
    public bool HasNoSettings => !OutsideProfileContext && Sections.Count == 0;

    /// <summary>
    ///     Gets the section and name of the setting the node reads, <see langword="null" /> when it reads none.
    /// </summary>
    public string? SelectedPath
    {
        get
        {
            (string Section, ConfigurationInputItem? Setting) selected = _shown.FirstOrDefault(s => s.Setting == _node.Setting);
            return selected.Setting == null ? null : $"{selected.Section} › {selected.Setting.Name}";
        }
    }

    private void Select(ConfigurationInputItem setting)
    {
        if (!Equals(_node.Setting, setting))
            _nodeEditorService.ExecuteCommand(Script, new UpdateProfileSettingNodeSetting(_node, setting));
    }

    private void GetSettings()
    {
        // Zones pick LEDs, their value means nothing in a script
        List<(string Section, ConfigurationInputItem Setting)> shown = _node.ProfileConfiguration?.ConfigurationSections
            .SelectMany(section => section.Items.OfType<ConfigurationInputItem>().Where(i => i is not ConfigurationZoneItem).Select(i => (section.Name, i)))
            .ToList() ?? [];

        // Values change far more often than the settings themselves, only rebuild when the settings or their names changed
        if (!shown.Select(s => (s.Section, s.Setting, s.Setting.Name)).SequenceEqual(_shown.Select(s => (s.Section, s.Setting, s.Setting.Name))))
        {
            _shown = shown;
            Sections.Clear();
            foreach (IGrouping<string, (string Section, ConfigurationInputItem Setting)> section in shown.GroupBy(s => s.Section))
            {
                Sections.Add(new ProfileSettingSectionViewModel(
                    section.Key,
                    section.Select(s => new ProfileSettingOptionViewModel(s.Setting.Name, ReactiveCommand.Create(() => Select(s.Setting)))).ToList()
                ));
            }

            this.RaisePropertyChanged(nameof(HasNoSettings));
        }

        this.RaisePropertyChanged(nameof(SelectedPath));
    }
}

/// <summary>
///     A section of the profile's settings in the menu of the node.
/// </summary>
public record ProfileSettingSectionViewModel(string Name, IReadOnlyList<ProfileSettingOptionViewModel> Settings);

/// <summary>
///     A setting in the menu of the node.
/// </summary>
public record ProfileSettingOptionViewModel(string Name, ReactiveCommand<Unit, Unit> Select);
