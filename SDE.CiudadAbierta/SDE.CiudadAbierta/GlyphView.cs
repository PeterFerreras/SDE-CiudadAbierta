using Xamarin.Forms;
using Xamarin.Forms.Shapes;

namespace SDE.CiudadAbierta
{
    public class GlyphView : ContentView
    {
        public static readonly BindableProperty KindProperty = BindableProperty.Create(
            nameof(Kind), typeof(string), typeof(GlyphView), "home", propertyChanged: (b,o,n) => ((GlyphView)b).Render());
        public static readonly BindableProperty TintProperty = BindableProperty.Create(
            nameof(Tint), typeof(Color), typeof(GlyphView), Color.FromHex("#064B83"), propertyChanged: (b,o,n) => ((GlyphView)b).Render());
        public string Kind { get => (string)GetValue(KindProperty); set => SetValue(KindProperty,value); }
        public Color Tint { get => (Color)GetValue(TintProperty); set => SetValue(TintProperty,value); }
        public GlyphView() { WidthRequest = 24; HeightRequest = 24; Render(); }
        public static string Data(string kind)
        {
            switch (kind)
            {
                case "bell": return "M12,3 C8,3 6,6 6,10 L6,15 L3,18 L21,18 L18,15 L18,10 C18,6 16,3 12,3 M9,21 L15,21";
                case "person": return "M8,7 A4,4 0 1 0 16,7 A4,4 0 1 0 8,7 M3,22 L3,19 C3,12 21,12 21,19 L21,22";
                case "report": return "M12,3 L12,21 M3,12 L21,12";
                case "cases": return "M5,3 L19,3 L19,21 L5,21 Z M8,8 L16,8 M8,12 L16,12 M8,16 L13,16";
                case "wallet": return "M3,5 L20,5 L20,21 L3,21 Z M3,5 L3,2 L18,2 M15,10 L22,10 L22,16 L15,16 Z";
                case "photo": return "M3,4 L21,4 L21,21 L3,21 Z M3,18 L9,11 L14,16 L17,13 L21,17 M15,8 L17,8";
                case "pin": return "M12,23 C9,18 4,14 4,9 A8,8 0 0 1 20,9 C20,14 15,18 12,23 M9,9 A3,3 0 1 0 15,9 A3,3 0 1 0 9,9";
                case "truck": return "M2,5 L15,5 L15,17 L2,17 Z M15,10 L20,10 L23,14 L23,17 L15,17 M5,17 L5,21 M19,17 L19,21";
                case "chart": return "M3,2 L3,22 L23,22 M7,18 L7,12 M12,18 L12,8 M18,18 L18,3";
                case "arrow": return "M8,3 L17,12 L8,21";
                default: return "M2,11 L12,2 L22,11 M5,9 L5,22 L10,22 L10,15 L14,15 L14,22 L19,22 L19,9";
            }
        }
        void Render()
        {
            Content = new Xamarin.Forms.Shapes.Path {
                Data = (Geometry)new PathGeometryConverter().ConvertFromInvariantString(Data(Kind)),
                Stroke = new SolidColorBrush(Tint), StrokeThickness = 1.8,
                StrokeLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
                Aspect = Stretch.Uniform, WidthRequest = 24, HeightRequest = 24,
                HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center
            };
        }
    }
}
