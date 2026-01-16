using CommunityToolkit.Maui.Alerts;

namespace HolaMundo.Toast01
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            CommunityToolkit.Maui.Alerts.Toast.MakeText("Hola Mundo desde .NET MAUI").Show();
        }
    }
}
