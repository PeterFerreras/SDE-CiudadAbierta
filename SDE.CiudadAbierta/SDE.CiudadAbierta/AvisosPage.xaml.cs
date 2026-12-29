using System;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace SDE.CiudadAbierta
{
    public partial class AvisosPage : ContentPage
    {
        private static readonly Uri Endpoint = new Uri("https://sdeciudadabierta-a0f8dxftb3aaakcq.westus3-01.azurewebsites.net/api/avisos");

        public AvisosPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (Avisos.ItemsSource == null && Consultar.IsEnabled)
                await CargarAvisosAsync();
        }

        private async void ConsultarAvisos(object sender, EventArgs e)
        {
            await CargarAvisosAsync();
        }

        private async Task CargarAvisosAsync()
        {
            Consultar.IsEnabled = false;
            Estado.Text = "Consultando…";
            Loading.IsVisible = Loading.IsRunning = true;

            try
            {
                var avisos = await AvisosApi.ConsultarAsync(Endpoint);
                Avisos.ItemsSource = avisos;
                Estado.Text = avisos.Count == 0 ? "No hay avisos disponibles." : $"Avisos recibidos: {avisos.Count}";
            }
            catch (OperationCanceledException)
            {
                Estado.Text = "La consulta tardó demasiado. Intenta de nuevo.";
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is WebException)
            {
                Estado.Text = "Los avisos no están disponibles. Pulsa Actualizar avisos para reintentar.";
            }
            catch (SerializationException)
            {
                Estado.Text = "La API devolvió datos en un formato inesperado.";
            }
            finally
            {
                Consultar.IsEnabled = true;
                Loading.IsVisible = Loading.IsRunning = false;
            }
        }

        private async void AvisoSeleccionado(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0) return;
            var aviso = e.CurrentSelection[0] as AvisoMunicipal;
            Avisos.SelectedItem = null;
            if (aviso == null) return;
            await Navigation.PushAsync(new ContentPage {
                Title = "Detalle del aviso",
                Content = new ScrollView { Content = new StackLayout { Padding = 24, Spacing = 18, Children = {
                    new GlyphView { Kind = "bell", Tint = Color.FromHex("#008BC1"), HorizontalOptions = LayoutOptions.Start },
                    new Label { Text = "AVISO MUNICIPAL", FontSize = 11, TextColor = Color.FromHex("#008BC1"), FontAttributes = FontAttributes.Bold },
                    new Label { Text = aviso.Titulo, FontSize = 29, FontAttributes = FontAttributes.Bold },
                    new Label { Text = aviso.Detalle, FontSize = 17, LineHeight = 1.3 }
                } } }
            });
        }
    }
}


