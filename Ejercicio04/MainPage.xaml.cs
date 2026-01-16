using Ejercicio04.Pages;
using HolaMundo.InicioDeSesion.Services;
using System.Threading.Tasks;

namespace Ejercicio04
{
    public partial class MainPage : ContentPage
    {
        IncioDeSesionService _service;

        public MainPage(IncioDeSesionService incioDeSesionService)
        {
            InitializeComponent();
            _service = incioDeSesionService;
        }


        private async void Button_Clicked(object sender, EventArgs e)
        {
            string usuario;
            string contrasena;
            bool resultado;

            usuario = EntryUsuario.Text;
            contrasena = EntryContrasena.Text;
            ActivityIndicatorControl.IsRunning = true;

            resultado = await _service.IniciarSesion(usuario, contrasena);
            if (resultado)
            {
                NewPage1 newPage1 = new NewPage1() { BindingContext = usuario };
                ActivityIndicatorControl.IsRunning = false;
                Navigation.PushAsync(newPage1);
            }
            else
            {
                ActivityIndicatorControl.IsRunning = false;
                DisplayAlert("Error", "Usuario o contraseña incorrectos", "Aceptar");
            }
        }
    }
}
