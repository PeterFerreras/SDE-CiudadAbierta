using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace SDE.CiudadAbierta
{
    public partial class ReportPage : ContentPage
    {
        readonly List<string> photos = new List<string>();
        double? latitude, longitude;
        public ReportPage()
        {
            InitializeComponent();
            foreach (var item in new[] { "Residuos acumulados", "Alumbrado público", "Vía deteriorada", "Retiro de residuos", "Uso de espacios públicos", "Planeamiento urbano" }) Category.Items.Add(item);
        }
        protected override void OnAppearing() { base.OnAppearing();Header.Refresh(); }
        void DescriptionChanged(object sender, TextChangedEventArgs e) { if (Counter != null) Counter.Text = (e.NewTextValue?.Length ?? 0) + " / 1000"; }
        async void AddPhotoClicked(object sender, EventArgs e)
        {
            if (photos.Count >= 3) return;
            AddPhoto.IsEnabled = false;
            try { var photo = await LocalPhotos.PickAsync(); if (photo != null) { photos.Add(photo); RenderPhotos(); } }
            catch (Exception ex) { await DisplayAlert("No se pudo agregar la foto", ex is InvalidOperationException ? ex.Message : "Intenta con otra imagen o revisa el permiso del selector de archivos.", "Entendido"); }
            finally { AddPhoto.IsEnabled = photos.Count < 3; }
        }
        void RenderPhotos()
        {
            Previews.Children.Clear(); PhotoCount.Text = photos.Count + " / 3";
            foreach (var path in photos)
            {
                var image = new Image { Source = path, Aspect = Aspect.AspectFill, WidthRequest = 87, HeightRequest = 78 };
                var remove = new Button { Text = "Quitar", FontSize = 10, HeightRequest = 34, BackgroundColor = Color.FromHex("#F0F6FA"), TextColor = Color.FromHex("#064B83") };
                remove.Clicked += (s,e) => { photos.Remove(path);LocalPhotos.Delete(path);RenderPhotos();AddPhoto.IsEnabled = true; };
                Previews.Children.Add(new Frame { Padding = 4, Margin = new Thickness(0,0,7,5), CornerRadius = 12,
                    Content = new StackLayout { Spacing = 2, Children = { image, remove } } });
            }
        }
        async void LocateClicked(object sender, EventArgs e)
        {
            Locate.IsEnabled = false; LocationState.Text = "Buscando tu ubicación…";
            try
            {
                var location = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
                if (location == null) throw new InvalidOperationException();
                latitude = location.Latitude; longitude = location.Longitude;
                LocationState.Text = "Ubicación obtenida: " + string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:F6}, {1:F6}", latitude, longitude);
                ClearLocation.IsVisible = true;
            }
            catch (PermissionException) { LocationState.Text = "Sin permiso de ubicación. Puedes escribir la dirección."; }
            catch (FeatureNotEnabledException) { LocationState.Text = "Activa la ubicación del teléfono o escribe la dirección."; }
            catch (Exception) { LocationState.Text = "No se pudo obtener el GPS. Puedes intentar otra vez o escribir la dirección."; }
            finally { Locate.IsEnabled = true; }
        }
        void ClearLocationClicked(object sender, EventArgs e)
        {
            latitude = longitude = null; ClearLocation.IsVisible = false;LocationState.Text = "Puedes usar el GPS o escribir una dirección.";
        }
        async void SaveClicked(object sender, EventArgs e)
        {
            Error.IsVisible = false;
            if (Category.SelectedIndex < 0 || (Description.Text ?? "").Trim().Length < 10 ||
                (!latitude.HasValue && (Address.Text ?? "").Trim().Length < 5) || !Consent.IsToggled)
            {
                Error.Text = "Selecciona el tipo, describe la situación (mínimo 10 caracteres), indica una dirección o el GPS y acepta el guardado.";
                Error.IsVisible = true;return;
            }
            Save.IsEnabled = false;AddPhoto.IsEnabled = false;
            CitizenCase item;
            try
            {
                item = MunicipalService.Current.Create(Category.SelectedItem.ToString(),
                    string.IsNullOrWhiteSpace(Address.Text) ? "Ubicación GPS" : Address.Text.Trim(), Description.Text.Trim(), photos, latitude, longitude);
            }
            catch (Exception)
            {
                Error.Text = "No se pudo guardar. Tus datos siguen aquí para reintentar.";Error.IsVisible = true;return;
            }
            finally { Save.IsEnabled = true;AddPhoto.IsEnabled = photos.Count < 3; }
            photos.Clear();RenderPhotos();Category.SelectedIndex = -1;Address.Text = Description.Text = "";Consent.IsToggled = false;
            ClearLocationClicked(this, EventArgs.Empty);AddPhoto.IsEnabled = true;
            await Navigation.PushAsync(new CaseDetailPage(item));
        }
    }
}