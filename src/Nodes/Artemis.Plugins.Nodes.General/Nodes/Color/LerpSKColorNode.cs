using Artemis.Core;
using SkiaSharp;

namespace Artemis.Plugins.Nodes.General.Nodes.Color;

[Node("Lerp (Color)", "Interpolates linear between the two colors A and B", "Color", InputType = typeof(SKColor), OutputType = typeof(SKColor))]
public class LerpSKColorNode : Node
{
    #region Properties & Fields

    public InputPin<SKColor> A { get; }
    public InputPin<SKColor> B { get; }
    public InputPin<Numeric> T { get; }

    public OutputPin<SKColor> Result { get; }

    #endregion

    #region Constructors

    public LerpSKColorNode()
    {
        Name = "Lerp";
        A = CreateInputPin<SKColor>("A");
        B = CreateInputPin<SKColor>("B");
        T = CreateInputPin<Numeric>("T");

        Result = CreateOutputPin<SKColor>();
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    public override void Evaluate()
    {
        SKColor a = A.Value;
        SKColor b = B.Value;
        float t = Math.Clamp((float)T.Value, 0f, 1f);

        Result.Value = new SKColor(Lerp(a.Red, b.Red, t), Lerp(a.Green, b.Green, t), Lerp(a.Blue, b.Blue, t), Lerp(a.Alpha, b.Alpha, t));
    }

    private static byte Lerp(byte a, byte b, float t) => (byte)MathF.Round(a + ((b - a) * t));

    #endregion
}