using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;

namespace SDE.CiudadAbierta
{
    public sealed class AppTabs : Xamarin.Forms.TabbedPage
    {
        public AppTabs()
        {
            BarBackgroundColor = Color.White;
            SelectedTabColor = Color.FromHex("#064B83");
            UnselectedTabColor = Color.FromHex("#7C91A2");
            On<Android>().SetToolbarPlacement(ToolbarPlacement.Bottom);
            Add(new MainPage(), "Inicio", "nav_home");
            Add(new ReportPage(), "Reportar", "nav_report");
            Add(new CasesPage(), "Seguimiento", "nav_cases");
            Add(new PaymentsPage(), "Pagos", "nav_wallet");
            Add(new ProfilePage(), "Perfil", "nav_person");
        }
        void Add(Page page, string title, string icon)
        {
            Children.Add(new NavigationPage(page) { Title = title, IconImageSource = icon,
                BarBackgroundColor = Color.FromHex("#064B83"), BarTextColor = Color.White });
        }
        public static void Select(string title)
        {
            if (Xamarin.Forms.Application.Current.MainPage is AppTabs tabs)
                foreach (var page in tabs.Children)
                    if (page.Title == title) { tabs.CurrentPage = page; break; }
        }
    }
}
