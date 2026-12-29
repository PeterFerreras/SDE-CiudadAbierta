using System;
using Xamarin.Forms;
namespace SDE.CiudadAbierta
{
    public partial class PaymentsPage : ContentPage
    {
        readonly string[][] bills = { new[] { "DEMO-101", "Aseo urbano", "350.00" }, new[] { "DEMO-102", "Uso de espacio público", "500.00" } };
        public PaymentsPage() { InitializeComponent(); }
        protected override void OnAppearing() { base.OnAppearing();Header.Refresh();Render(); }
        void Render()
        {
            Bills.Children.Clear();decimal balance = 0;
            foreach (var bill in bills)
            {
                bool paid = MunicipalService.Current.State.Paid.Contains(bill[0]);
                if (!paid) balance += decimal.Parse(bill[2], System.Globalization.CultureInfo.InvariantCulture);
                var stack = new StackLayout { Spacing = 10 };
                stack.Children.Add(new Label { Text = bill[0], FontSize = 11, TextColor = Color.FromHex("#6A8397") });
                stack.Children.Add(new Label { Text = bill[1], FontSize = 19, FontAttributes = FontAttributes.Bold });
                stack.Children.Add(new Label { Text = "RD$ " + bill[2], FontSize = 24, TextColor = Color.FromHex("#064B83"), FontAttributes = FontAttributes.Bold });
                stack.Children.Add(new Label { Text = paid ? "Movimiento registrado" : "Pendiente", FontSize = 12, TextColor = Color.FromHex(paid ? "#52892D" : "#B36B17") });
                var button = new Button { Text = paid ? "Ver comprobante" : "Registrar pago de prueba" };
                button.Clicked += async (s,e) => {
                    button.IsEnabled = false;
                    try
                    {
                        if (!MunicipalService.Current.State.Paid.Contains(bill[0]))
                        {
                            if (!await DisplayAlert("Confirmar movimiento", "Registrar RD$ " + bill[2] + " en tu cuenta local. No se cobrará dinero.", "Registrar", "Cancelar")) return;
                            MunicipalService.Current.Pay(bill[0]);Render();
                        }
                        await DisplayAlert("Comprobante local", "REC-" + bill[0] + "\n" + bill[1] + "\nRD$ " + bill[2] + "\nPago de prueba registrado. Sin validez fiscal.", "Cerrar");
                    }
                    catch (Exception) { await DisplayAlert("No se pudo guardar", "Intenta nuevamente. El movimiento no fue confirmado.", "Cerrar"); }
                    finally { button.IsEnabled = true; }
                };
                stack.Children.Add(button);Bills.Children.Add(new Frame { Content = stack });
            }
            Balance.Text = "RD$ " + balance.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-DO"));
        }
    }
}