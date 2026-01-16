namespace HolaMundo.DisplayAlert
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            //await DisplayAlert("Hola Mundo", "¡Bienvenido a .NET MAUI!", "Cancelar");

            bool respuesta = await DisplayAlert("Borrar", "¿Desea borrar el elemento?", "Aceptar", "Cancelar");
            Console.WriteLine(respuesta);
        }

        private async void Button_Clicked(object? sender, EventArgs e)
        {
            string[] frutas = { "Manzana", "Banana", "Cereza", "Dátil" };
            var data = await DisplayActionSheet("Título", "Cancelar", "Aceptar", frutas);
        }
    }
}
