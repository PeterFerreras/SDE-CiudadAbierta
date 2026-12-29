using System;
using System.IO;
using Xamarin.Forms;

namespace SDE.CiudadAbierta
{
    public sealed class CitizenHeader : ContentView
    {
        readonly Frame avatar;
        readonly Label greeting;
        readonly Label sector;
        public CitizenHeader()
        {
            BackgroundColor = Color.White;
            var grid = new Grid { Padding = new Thickness(18,14), ColumnSpacing = 12 };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = 46 });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = 44 });
            avatar = new Frame { Padding = 0, CornerRadius = 23, WidthRequest = 46, HeightRequest = 46,
                IsClippedToBounds = true, BackgroundColor = Color.FromHex("#EAF5FC"), BorderColor = Color.FromHex("#D6EAF5") };
            AutomationProperties.SetName(avatar, "Abrir perfil");
            var profile = new TapGestureRecognizer(); profile.Tapped += (s,e) => AppTabs.Select("Perfil"); avatar.GestureRecognizers.Add(profile);
            greeting = new Label { FontSize = 19, FontAttributes = FontAttributes.Bold, MaxLines = 1, LineBreakMode = LineBreakMode.TailTruncation };
            sector = new Label { FontSize = 11, TextColor = Color.FromHex("#688198"), MaxLines = 1 };
            var text = new StackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center, Children = { greeting, sector } };
            var bell = new Frame { Padding = 10, CornerRadius = 15, WidthRequest = 44, HeightRequest = 44,
                BackgroundColor = Color.FromHex("#EFF6FB"), BorderColor = Color.FromHex("#EFF6FB"), Content = new GlyphView { Kind = "bell" } };
            AutomationProperties.SetName(bell, "Abrir avisos");
            var notify = new TapGestureRecognizer(); notify.Tapped += async (s,e) => {
                if (Navigation.NavigationStack.Count == 0 || !(Navigation.NavigationStack[Navigation.NavigationStack.Count-1] is AvisosPage))
                    await Navigation.PushAsync(new AvisosPage());
            }; bell.GestureRecognizers.Add(notify);
            grid.Children.Add(avatar,0,0);grid.Children.Add(text,1,0);grid.Children.Add(bell,2,0);
            Content = grid; Refresh();
        }
        public void Refresh()
        {
            greeting.Text = "Hola, " + LocalProfile.FirstName;
            sector.Text = LocalProfile.Sector;
            avatar.Content = File.Exists(LocalProfile.Photo)
                ? (View)new Image { Source = LocalProfile.Photo, Aspect = Aspect.AspectFill }
                : new GlyphView { Kind = "person", Margin = 11 };
        }
    }
}
