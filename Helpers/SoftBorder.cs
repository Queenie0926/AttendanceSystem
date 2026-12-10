using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Attendance_System.Helpers
{
    public enum SoftMode { Flat, Raised, Inset }

    /// <summary>Which surface the shadows belong to; each has its own pair of shadow brushes.</summary>
    public enum SoftTone { Surface, Shell, Primary }

    /// <summary>
    /// A Border with the neumorphic pair of soft shadows: dark to the bottom right and light to the
    /// top left when Raised, the reverse inside the edge when Inset. The shadows are drawn as vector
    /// layers rather than with DropShadowEffect, so text stays sharp and data grids stay fast.
    /// Corners are assumed uniform (CornerRadius.TopLeft is used for all four).
    /// </summary>
    public class SoftBorder : Border
    {
        private const int Layers = 10;

        public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
            nameof(Mode), typeof(SoftMode), typeof(SoftBorder),
            new FrameworkPropertyMetadata(SoftMode.Raised, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ToneProperty = DependencyProperty.Register(
            nameof(Tone), typeof(SoftTone), typeof(SoftBorder),
            new FrameworkPropertyMetadata(SoftTone.Surface, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Shadow offset in pixels; the blur grows with it.</summary>
        public static readonly DependencyProperty ElevationProperty = DependencyProperty.Register(
            nameof(Elevation), typeof(double), typeof(SoftBorder),
            new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.AffectsRender));

        private static readonly DependencyProperty SurfaceDarkProperty = Shadow("SurfaceDark");
        private static readonly DependencyProperty SurfaceLightProperty = Shadow("SurfaceLight");
        private static readonly DependencyProperty ShellDarkProperty = Shadow("ShellDark");
        private static readonly DependencyProperty ShellLightProperty = Shadow("ShellLight");
        private static readonly DependencyProperty PrimaryDarkProperty = Shadow("PrimaryDark");
        private static readonly DependencyProperty PrimaryLightProperty = Shadow("PrimaryLight");

        private static DependencyProperty Shadow(string name) => DependencyProperty.Register(
            name, typeof(Brush), typeof(SoftBorder),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public SoftBorder()
        {
            // Resource references, so High Contrast can swap the shadows out while the app runs.
            SetResourceReference(SurfaceDarkProperty, "ShadowDarkBrush");
            SetResourceReference(SurfaceLightProperty, "ShadowLightBrush");
            SetResourceReference(ShellDarkProperty, "ShellShadowDarkBrush");
            SetResourceReference(ShellLightProperty, "ShellShadowLightBrush");
            SetResourceReference(PrimaryDarkProperty, "PrimaryShadowDarkBrush");
            SetResourceReference(PrimaryLightProperty, "PrimaryShadowLightBrush");
        }

        public SoftMode Mode
        {
            get => (SoftMode)GetValue(ModeProperty);
            set => SetValue(ModeProperty, value);
        }

        public SoftTone Tone
        {
            get => (SoftTone)GetValue(ToneProperty);
            set => SetValue(ToneProperty, value);
        }

        public double Elevation
        {
            get => (double)GetValue(ElevationProperty);
            set => SetValue(ElevationProperty, value);
        }

        protected override void OnRender(DrawingContext dc)
        {
            var bounds = new Rect(RenderSize);
            bool visible = Elevation > 0 && bounds.Width > 0 && bounds.Height > 0;
            double radius = Math.Min(CornerRadius.TopLeft, Math.Min(bounds.Width, bounds.Height) / 2);

            if (visible && Mode == SoftMode.Raised)
                DrawRaised(dc, bounds, radius);

            base.OnRender(dc);

            // Drawn over the background and under the child.
            if (visible && Mode == SoftMode.Inset)
                DrawInset(dc, bounds, radius);
        }

        private (Brush? Dark, Brush? Light) ShadowBrushes()
        {
            var (dark, light) = Tone switch
            {
                SoftTone.Shell => (ShellDarkProperty, ShellLightProperty),
                SoftTone.Primary => (PrimaryDarkProperty, PrimaryLightProperty),
                _ => (SurfaceDarkProperty, SurfaceLightProperty),
            };
            return ((Brush?)GetValue(dark), (Brush?)GetValue(light));
        }

        // Every layer is cut to its exact outline with geometry rather than PushClip: on screen the
        // hardware renderer lets a rounded clip spill into the square corners.

        private void DrawRaised(DrawingContext dc, Rect bounds, double radius)
        {
            var (dark, light) = ShadowBrushes();
            var shape = new RectangleGeometry(bounds, radius, radius);
            DrawSoftShape(dc, shape, bounds, radius, light, -Elevation, Elevation * 2);
            DrawSoftShape(dc, shape, bounds, radius, dark, Elevation, Elevation * 2);
        }

        /// <summary>A drop shadow, painted only outside the shape so a see-through background is not muddied.</summary>
        private static void DrawSoftShape(DrawingContext dc, Geometry shape, Rect bounds, double radius, Brush? brush, double offset, double blur)
        {
            if (brush is not SolidColorBrush solid || solid.Color.A == 0) return;
            var layer = LayerBrush(solid);

            for (int i = 0; i < Layers; i++)
                dc.DrawGeometry(layer, null, new CombinedGeometry(GeometryCombineMode.Exclude,
                    Layer(bounds, radius, offset, blur, i), shape));
        }

        private void DrawInset(DrawingContext dc, Rect bounds, double radius)
        {
            var (dark, light) = ShadowBrushes();
            var shape = new RectangleGeometry(bounds, radius, radius);
            DrawSoftHole(dc, shape, bounds, radius, dark, Elevation, Elevation * 2);
            DrawSoftHole(dc, shape, bounds, radius, light, -Elevation, Elevation * 2);
        }

        /// <summary>An inner shadow: the part of the shape that an offset copy of it leaves uncovered.</summary>
        private static void DrawSoftHole(DrawingContext dc, Geometry shape, Rect bounds, double radius, Brush? brush, double offset, double blur)
        {
            if (brush is not SolidColorBrush solid || solid.Color.A == 0) return;
            var layer = LayerBrush(solid);

            for (int i = 0; i < Layers; i++)
                dc.DrawGeometry(layer, null, new CombinedGeometry(GeometryCombineMode.Exclude,
                    shape, Layer(bounds, radius, offset, blur, i)));
        }

        /// <summary>One step of the blur: the shape moved by the offset, grown or shrunk a little.</summary>
        private static RectangleGeometry Layer(Rect bounds, double radius, double offset, double blur, int i)
        {
            double grow = blur * (0.5 - (i + 0.5) / Layers);
            var rect = Inflate(bounds, grow);
            rect.Offset(offset, offset);
            double r = Math.Max(0, radius + grow);
            return new RectangleGeometry(rect, r, r);
        }

        /// <summary>The faint brush that, stacked <see cref="Layers"/> times, adds up to the shadow's opacity.</summary>
        private static Brush LayerBrush(SolidColorBrush shadow)
        {
            double total = Math.Min(0.99, shadow.Color.A / 255.0 * shadow.Opacity);
            var brush = new SolidColorBrush(Color.FromRgb(shadow.Color.R, shadow.Color.G, shadow.Color.B))
            {
                Opacity = 1 - Math.Pow(1 - total, 1.0 / Layers),
            };
            brush.Freeze();
            return brush;
        }

        private static Rect Inflate(Rect rect, double by) => new(
            rect.X - by, rect.Y - by, Math.Max(0, rect.Width + 2 * by), Math.Max(0, rect.Height + 2 * by));
    }
}
