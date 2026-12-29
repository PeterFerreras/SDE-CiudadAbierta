using System;
using System.IO;
using Xamarin.Essentials;
using Xamarin.Forms;
namespace SDE.CiudadAbierta
{
    public sealed class CaseDetailPage : ContentPage
    {
        public CaseDetailPage(CitizenCase item)
        {
            Title = "Detalle de incidencia";
            var body = new StackLayout { Padding = 20, Spacing = 16 };
            body.Children.Add(new Label { Text = item.Id, TextColor = Color.FromHex("#008BC1"), FontSize = 13, FontAttributes = FontAttributes.Bold });
            body.Children.Add(new Label { Text = item.Category, FontSize = 28, FontAttributes = FontAttributes.Bold });
            body.Children.Add(new Label { Text = "Registrado el " + item.Created, FontSize = 12, TextColor = Color.FromHex("#6C8497") });
            Card(body, "Descripción", item.Description);
            Card(body, "Ubicación", item.Address + (item.HasLocation ? "\nGPS: " + item.CoordinatesText : ""));
            if (item.HasLocation)
            {
                var map = new Button { Text = "Ver ubicación en el mapa", BackgroundColor = Color.FromHex("#EAF5FC"), TextColor = Color.FromHex("#064B83") };
                map.Clicked += async (s,e) => {
                    try { await Map.OpenAsync(item.Latitude.Value, item.Longitude.Value, new MapLaunchOptions { Name = item.Category }); }
                    catch (Exception) { await DisplayAlert("Mapa no disponible", "No se pudo abrir una aplicación de mapas. Las coordenadas permanecen en el reporte.", "Cerrar"); }
                };body.Children.Add(map);
            }
            body.Children.Add(new Label { Text = "Fotografías", FontSize = 20, FontAttributes = FontAttributes.Bold });
            if (!item.HasPhotos) body.Children.Add(new Label { Text = "Este reporte no tiene fotografías adjuntas.", FontSize = 13, TextColor = Color.FromHex("#6C8497") });
            else foreach (var path in item.PhotoPaths)
            {
                if (!File.Exists(path)) { body.Children.Add(new Label { Text = "La fotografía ya no está disponible en el dispositivo." });continue; }
                var image = new Image { Source = path, Aspect = Aspect.AspectFill, HeightRequest = 185 };
                var tap = new TapGestureRecognizer();tap.Tapped += async (s,e) => await Navigation.PushAsync(new PhotoPage(path));image.GestureRecognizers.Add(tap);
                body.Children.Add(new Frame { Padding = 0, CornerRadius = 16, IsClippedToBounds = true, Content = image });
            }
            var timeline = new StackLayout { Spacing = 16 };
            timeline.Children.Add(Step("Reporte registrado", "Guardado localmente el " + item.Created, true));
            timeline.Children.Add(Step("Validación municipal", "Pendiente de envío al ayuntamiento", false));
            timeline.Children.Add(Step("Asignación y atención", "Pendiente de validación", false));
            timeline.Children.Add(Step("Resolución", "Todavía no registrada", false));
            body.Children.Add(new Label { Text = "Seguimiento", FontSize = 20, FontAttributes = FontAttributes.Bold });
            body.Children.Add(new Frame { Content = timeline });
            body.Children.Add(new Label { Text = "El reporte, las fotos y el GPS se guardan en este dispositivo. El envío al ayuntamiento aún no está conectado.", FontSize = 11, TextColor = Color.FromHex("#6C8497") });
            Content = new ScrollView { Content = body };
        }
        static void Card(StackLayout body, string title, string value)
        {
            body.Children.Add(new Frame { Content = new StackLayout { Spacing = 7, Children = {
                new Label { Text = title, FontAttributes = FontAttributes.Bold, FontSize = 14 },new Label { Text = value, FontSize = 15 } } } });
        }
        static View Step(string title, string detail, bool done)
        {
            var grid = new Grid { ColumnSpacing = 12 };grid.ColumnDefinitions.Add(new ColumnDefinition { Width = 20 });grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            grid.Children.Add(new Frame { WidthRequest = 16, HeightRequest = 16, Padding = 0, CornerRadius = 8, VerticalOptions = LayoutOptions.Start,
                BackgroundColor = Color.FromHex(done ? "#62A735" : "#E5EDF3"), BorderColor = Color.Transparent },0,0);
            grid.Children.Add(new StackLayout { Spacing = 4, Children = { new Label { Text = title, FontSize = 14, FontAttributes = FontAttributes.Bold }, new Label { Text = detail, FontSize = 12, TextColor = Color.FromHex("#6C8497") } } },1,0);return grid;
        }
    }
    public sealed class PhotoPage : ContentPage
    {
        public PhotoPage(string path) { Title = "Fotografía del reporte";BackgroundColor = Color.Black;Content = new Image { Source = path, Aspect = Aspect.AspectFit }; }
    }
}