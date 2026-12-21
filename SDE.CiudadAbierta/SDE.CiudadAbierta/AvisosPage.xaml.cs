using System;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace SDE.CiudadAbierta
{
    public partial class AvisosPage : ContentPage
    {
        private static readonly Uri Endpoint = new Uri("http://10.0.2.2:5096/api/avisos");

        public AvisosPage()
        {
            InitializeComponent();
        }

        private async void ConsultarAvisos(object sender, EventArgs e)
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
            catch (TaskCanceledException)
            {
                Estado.Text = "La consulta tardó demasiado. Intenta de nuevo.";
            }
            catch (HttpRequestException)
            {
                Estado.Text = "No se pudo consultar la API. Comprueba que el servicio esté iniciado.";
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
