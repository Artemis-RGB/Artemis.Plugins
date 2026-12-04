using System;
using Artemis.Core;
using Artemis.Core.LayerBrushes;
using SkiaSharp;
using static Artemis.Plugins.LayerBrushes.Noise.FractalProperties;
using static FastNoiseLite;

namespace Artemis.Plugins.LayerBrushes.Noise
{
    public class NoiseBrush : PerLedLayerBrush<NoiseBrushProperties>
    {
        private static readonly Random RAND = new();
        private readonly FastNoiseLite _noise;
        private readonly SKColor[] _colorMap;

        // Position in noise space, kept in doubles so the animation doesn't stall after days of uptime
        private double _x;
        private double _y;
        private double _z;

        public NoiseBrush()
        {
            _x = RAND.Next(0, 4096);
            _y = RAND.Next(0, 4096);
            _z = RAND.Next(0, 4096);
            _noise = new FastNoiseLite(RAND.Next(0, 4096));
            _colorMap = new SKColor[100];
        }

        public override void EnableLayerBrush()
        {
            Properties.LayerPropertyOnCurrentValueSet += PropertiesOnLayerPropertyOnCurrentValueSet;
        }

        public override void DisableLayerBrush()
        {
            Properties.LayerPropertyOnCurrentValueSet -= PropertiesOnLayerPropertyOnCurrentValueSet;
        }

        public override void Update(double deltaTime)
        {
            if (Properties.Colors.GradientColor.CurrentValue == null)
                return;

            // Scroll in noise space at the current scale, so the scroll looks equally fast at any scale
            (double scaleX, double scaleY) = GetScaleFactors();
            _x += Properties.ScrollSpeed.CurrentValue.X * 10 * deltaTime * scaleX;
            _y += Properties.ScrollSpeed.CurrentValue.Y * 10 * deltaTime * scaleY;
            _z += Properties.AnimationSpeed.CurrentValue * 2 * deltaTime;

            // A data binding can feed in NaN or infinity
            if (!double.IsFinite(_x))
                _x = 0;
            if (!double.IsFinite(_y))
                _y = 0;
            if (!double.IsFinite(_z))
                _z = 0;

            _noise.SetNoiseType(Properties.NoiseType);
            _noise.SetFractalType((FractalType) Properties.Fractal.FractalType.CurrentValue);

            // Fractal settings
            if (Properties.Fractal.FractalType.CurrentValue != PropertiesFractalType.None)
            {
                _noise.SetFractalOctaves(Properties.Fractal.Octaves);
                _noise.SetFractalLacunarity(Properties.Fractal.Lacunarity);
                _noise.SetFractalGain(Properties.Fractal.Gain);
                _noise.SetFractalWeightedStrength(Properties.Fractal.WeightedStrength);
            }

            if (Properties.Fractal.FractalType.CurrentValue == PropertiesFractalType.PingPong)
                _noise.SetFractalPingPongStrength(Properties.Fractal.PingPongStrength);

            // Cellular settings
            if (Properties.NoiseType.CurrentValue == NoiseType.Cellular)
            {
                _noise.SetCellularDistanceFunction(Properties.Cellular.DistanceFunction);
                _noise.SetCellularReturnType(Properties.Cellular.ReturnType);
                _noise.SetCellularJitter(Properties.Cellular.Jitter);
            }

            // If assigned to a small amount of LEDs updating the color map is not worth it
            if (Layer.Leds.Count <= 99)
                return;
            for (int i = 0; i < 100; i++)
                _colorMap[i] = Properties.Colors.GradientColor.CurrentValue.GetColor(i / 99f);
        }

        public override SKColor GetColor(ArtemisLed led, SKPoint renderPoint)
        {
            if (Properties.Colors.GradientColor.CurrentValue == null)
                return SKColor.Empty;

            // Scale around the middle of the layer, so changing the scale zooms the pattern in place
            (double scaleX, double scaleY) = GetScaleFactors();
            double evalX = (renderPoint.X - Layer.Bounds.Width / 2) * scaleX + _x;
            double evalY = (renderPoint.Y - Layer.Bounds.Height / 2) * scaleY + _y;

            // v should be between -1 and 1, normalize it to between 0 and 1
            float v = Math.Clamp(_noise.GetNoise(evalX, evalY, _z), -1f, 1f);
            float amount = (v + 1f) / 2f;

            // Split the range into equally sized segments, each getting one color of the gradient
            int segments = Properties.Colors.Segments.CurrentValue;
            if (Properties.Colors.SegmentColors && segments > 1)
                amount = (float) Math.Min((int) (amount * segments), segments - 1) / (segments - 1);

            // If assigned to a small amount of LEDs the color map is not updated
            if (Layer.Leds.Count > 99)
                return _colorMap[Math.Clamp((int) (amount * 100), 0, 99)];
            return Properties.Colors.GradientColor.CurrentValue.GetColor(amount);
        }

        private (double X, double Y) GetScaleFactors()
        {
            SKSize scale = Properties.Scale.CurrentValue;
            return (50.0 / Math.Max(scale.Width, 0.001f), 50.0 / Math.Max(scale.Height, 0.001f));
        }

        private void PropertiesOnLayerPropertyOnCurrentValueSet(object sender, LayerPropertyEventArgs e)
        {
            // Keeps the colors and noise settings current while the editor is paused
            Update(0);
        }
    }
}
