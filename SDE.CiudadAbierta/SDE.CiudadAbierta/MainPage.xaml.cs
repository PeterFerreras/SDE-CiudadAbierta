using System;
using Xamarin.Forms;

namespace SDE.CiudadAbierta
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OpenAvisos(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AvisosPage());
        }

        private async void OpenAudio(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AudioPage());
        }

        private async void OpenCard(object sender, EventArgs e)
        {
            if (e is TappedEventArgs tap && tap.Parameter is string module)
                await Navigation.PushAsync(new ModulePage(module));
        }
    }
}

