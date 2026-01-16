using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using System.Threading.Tasks;

namespace Ejercicio01
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            string restult = await DisplayPromptAsync("Nombre", "¿Cuál es tu nombre?", "Ok", "Cancelar");
            await Toast.Make($"¡Hola, {restult}!", ToastDuration.Short).Show();

        }
    }
}
