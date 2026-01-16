using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using HolaMundo.InicioDeSesion.Services;

namespace HolaMundo.InicioDeSesion
{
    public partial class MainPage : ContentPage
    {
        IncioDeSesionService _service;

        public MainPage(IncioDeSesionService incioDeSesionService)
        {
            InitializeComponent();
            _service = incioDeSesionService;
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            string usuario;
            string contrasena;
            bool resultado;

            usuario = EntryUsuario.Text;
            contrasena = EntryContrasena.Text;
            resultado = _service.IniciarSesion(usuario, contrasena);
            if (resultado)
            {
                Toast.Make("Bienvenido " + usuario, ToastDuration.Long, 14).Show();
            }
            else
            {
                Toast.Make("Usuario y/o contraseña incorrectos", ToastDuration.Long, 14).Show();

            }
        }
    }
}
