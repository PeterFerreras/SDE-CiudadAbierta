using System;
using System.Linq;
using Xamarin.Forms;
namespace SDE.CiudadAbierta
{
    public partial class CasesPage : ContentPage
    {
        bool opening;
        public CasesPage() { InitializeComponent(); }
        protected override void OnAppearing() { base.OnAppearing();Header.Refresh();Load(); }
        void SearchChanged(object sender, TextChangedEventArgs e) { if (Cases != null) Load(); }
        void RefreshRequested(object sender, EventArgs e) { Load();Refresh.IsRefreshing = false; }
        void Load()
        {
            try { var data = MunicipalService.Current.GetCases(Search.Text);Cases.ItemsSource = data;Count.Text = data.Count + " reporte(s)"; }
            catch (Exception) { Count.Text = "No se pudo consultar. Desliza hacia abajo para reintentar."; }
        }
        async void CaseSelected(object sender, SelectionChangedEventArgs e)
        {
            var item = e.CurrentSelection.FirstOrDefault() as CitizenCase;
            if (item == null || opening) return;
            opening = true; Cases.SelectedItem = null;
            try { await Navigation.PushAsync(new CaseDetailPage(item)); }
            finally { opening = false; }
        }
    }
}