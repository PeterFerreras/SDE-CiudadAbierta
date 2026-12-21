using System;
using Xamarin.Forms;
namespace SDE.CiudadAbierta {
 public partial class MainPage : ContentPage {
 public MainPage() { InitializeComponent(); }
 private async void OpenAvisos(object sender, EventArgs e) { await Navigation.PushAsync(new AvisosPage()); }
 private async void OpenModule(object sender, EventArgs e) { await Navigation.PushAsync(new ModulePage((string)((Button)sender).CommandParameter)); }
 }
}

