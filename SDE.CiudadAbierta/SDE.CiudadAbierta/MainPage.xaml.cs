using System;
using Xamarin.Forms;
namespace SDE.CiudadAbierta
{
    public partial class MainPage : ContentPage
    {
        public MainPage() { InitializeComponent(); }
        protected override void OnAppearing()
        {
            base.OnAppearing();Header.Refresh();
            try { ReportSummary.Text = MunicipalService.Current.GetCases().Count + " reporte(s) guardados"; }
            catch (Exception) { ReportSummary.Text = "Consulta tus incidencias"; }
        }
        void OpenReport(object sender, EventArgs e) { AppTabs.Select("Reportar"); }
        void OpenCases(object sender, EventArgs e) { AppTabs.Select("Seguimiento"); }
        async void OpenAvisos(object sender, EventArgs e) { await Navigation.PushAsync(new AvisosPage()); }
        async void OpenAudio(object sender, EventArgs e) { await Navigation.PushAsync(new AudioPage()); }
        async void OpenCard(object sender, EventArgs e)
        {
            if (!(e is TappedEventArgs tap) || !(tap.Parameter is string module)) return;
            if (module == "Incidencias") { AppTabs.Select("Seguimiento"); return; }
            await Navigation.PushAsync(new ModulePage(module));
        }
    }
}