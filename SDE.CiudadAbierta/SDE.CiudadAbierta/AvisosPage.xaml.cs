using System;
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
            Avisos.ItemsSource = null;
            Estado.Text = "Consultando…";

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
            catch (HttpRequestException)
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
            }
        }
    }
}


