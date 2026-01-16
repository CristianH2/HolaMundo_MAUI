using Ejercicio.RFC.Services;

namespace Ejercicio.RFC
{
    public partial class MainPage : ContentPage
    {
        GenerarRFCService _service;

        public MainPage(GenerarRFCService generarRFCService)
        {
            InitializeComponent();
            _service = generarRFCService;
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                string nombre = EntryNombre.Text;
                string apellidoPaterno = EntryApellidoPaterno.Text;
                string apellidoMaterno = EntryApellidoMaterno.Text;
                DateTime? fechaNacimiento = DatePickerFechaNacimiento.Date;

                string rfc = _service.GenerarRfc(nombre, apellidoPaterno, apellidoMaterno, fechaNacimiento.Value);

                LabelRFC.Text = "RFC: " + rfc;
            }
            catch (Exception ex)
            {
                LabelRFC.Text = "Error: " + ex.Message;
            }
        }
    }
}
