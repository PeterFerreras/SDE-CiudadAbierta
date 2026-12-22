using System;
using Xamarin.Forms;

namespace SDE.CiudadAbierta
{
    public interface IAudioMunicipal
    {
        bool Reproducir(Action alFinalizar, Action alFallar);
        void Detener();
    }

    public partial class AudioPage : ContentPage
    {
        private readonly IAudioMunicipal audio = DependencyService.Get<IAudioMunicipal>();

        public AudioPage()
        {
            InitializeComponent();
        }

        private void Reproducir(object sender, EventArgs e)
        {
            if (audio == null || !audio.Reproducir(
                () => Device.BeginInvokeOnMainThread(() => CambiarEstado("Audio finalizado.", false)),
                () => Device.BeginInvokeOnMainThread(() => CambiarEstado("No se pudo reproducir el audio.", false))))
            {
                CambiarEstado("No se pudo reproducir el audio.", false);
                return;
            }

            CambiarEstado("Reproduciendo sintonía…", true);
        }

        private void Detener(object sender, EventArgs e)
        {
            audio?.Detener();
            CambiarEstado("Audio detenido.", false);
        }

        protected override void OnDisappearing()
        {
            audio?.Detener();
            CambiarEstado("Listo para reproducir.", false);
            base.OnDisappearing();
        }

        private void CambiarEstado(string mensaje, bool reproduciendo)
        {
            Estado.Text = mensaje;
            BotonReproducir.IsEnabled = !reproduciendo;
            BotonDetener.IsEnabled = reproduciendo;
        }
    }
}
