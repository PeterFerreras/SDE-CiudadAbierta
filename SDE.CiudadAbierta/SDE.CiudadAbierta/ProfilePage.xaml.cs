using System;
using System.IO;
using Xamarin.Forms;
namespace SDE.CiudadAbierta
{
    public partial class ProfilePage : ContentPage
    {
        string photo;
        bool loaded;
        public ProfilePage() { InitializeComponent(); }
        protected override void OnAppearing()
        {
            base.OnAppearing();Header.Refresh();
            if (!loaded) { NameEntry.Text = LocalProfile.Name;SectorEntry.Text = LocalProfile.Sector;photo = LocalProfile.Photo;loaded = true;Render(); }
        }
        void Render() { Avatar.Content = File.Exists(photo) ? (View)new Image { Source = photo, Aspect = Aspect.AspectFill } : new GlyphView { Kind = "person", Margin = 25 }; }
        async void ChangePhotoClicked(object sender, EventArgs e)
        {
            ChangePhoto.IsEnabled = false;
            try
            {
                var path = await LocalPhotos.PickAsync();
                if (path != null) { if (photo != LocalProfile.Photo) LocalPhotos.Delete(photo);photo = path;Render();Saved.IsVisible = false; }
            }
            catch (Exception ex) { await DisplayAlert("No se pudo agregar la foto", ex is InvalidOperationException ? ex.Message : "Selecciona otra imagen e intenta nuevamente.", "Entendido"); }
            finally { ChangePhoto.IsEnabled = true; }
        }
        async void SaveProfile(object sender, EventArgs e)
        {
            if ((NameEntry.Text ?? "").Trim().Length < 2 || (SectorEntry.Text ?? "").Trim().Length < 2)
            { await DisplayAlert("Revisa tu perfil", "Escribe tu nombre y tu sector.", "Entendido");return; }
            var previous = LocalProfile.Photo;
            LocalProfile.Save(NameEntry.Text, SectorEntry.Text, photo);Header.Refresh();Saved.IsVisible = true;
            if (previous != photo) LocalPhotos.Delete(previous);
        }
    }
}