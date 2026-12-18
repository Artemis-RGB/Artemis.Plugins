using Artemis.Core;

namespace Artemis.Plugins.Nodes.General.Nodes.Mathematics;

[Node("Clamp", "Clamps the value to be in between min and max", "Mathematics", InputType = typeof(Numeric), OutputType = typeof(Numeric))]
public class ClampNode : Node
{
    #region Properties & Fields

    public InputPin<Numeric> Value { get; }
    public InputPin<Numeric> Min { get; }
    public InputPin<Numeric> Max { get; }

    public OutputPin<Numeric> Result { get; }

    #endregion

    #region Constructors

    public ClampNode()
    {
        Value = CreateInputPin<Numeric>("Value");
        Min = CreateInputPin<Numeric>("Min");
        Max = CreateInputPin<Numeric>("Max");

        Result = CreateOutputPin<Numeric>();
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    public override void Evaluate()
    {
        // Not Math.Clamp, it throws if Min is greater than Max
        float value = Value.Value;
        float min = Min.Value;
        float max = Max.Value;
        Result.Value = value < min ? min : value > max ? max : value;
    }

    #endregion
}