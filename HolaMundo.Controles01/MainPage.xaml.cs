namespace HolaMundo.Controles01
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            string nombre = EntryNombre.Text;
            LabelNombre.Text = nombre;

            //int edad = Convert.ToInt32(EntryEdad.Text);
            if(int.TryParse(EntryEdad.Text, out int edad))
            {
                LabelEdad.Text = edad.ToString();
            }
            else
            {
                DisplayAlert("Error", "Edad no válida", "OK");
            }

        }
    }
}
