using Artemis.Core;
using Artemis.UI.Shared.Services.NodeEditor;

namespace Artemis.Plugins.Nodes.General.Nodes.ProfileSettings.Commands;

public class UpdateProfileSettingNodeSetting : INodeEditorCommand
{
    private readonly NodeConnectionStore _connections;
    private readonly ProfileSettingNode _node;
    private readonly ConfigurationInputItem? _oldValue;
    private readonly ConfigurationInputItem? _value;

    public UpdateProfileSettingNodeSetting(ProfileSettingNode node, ConfigurationInputItem? value)
    {
        _node = node;
        _connections = new NodeConnectionStore(_node);

        _value = value;
        _oldValue = _node.Setting;
    }

    /// <inheritdoc />
    public string DisplayName => "Update node profile setting";

    /// <inheritdoc />
    public void Execute()
    {
        // Store connections as they currently are, changing the setting may change the type of the output
        _connections.Store();
        _node.ChangeSetting(_value);
    }

    /// <inheritdoc />
    public void Undo()
    {
        _node.ChangeSetting(_oldValue);
        _connections.Restore();
    }
}
