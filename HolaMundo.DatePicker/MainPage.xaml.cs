namespace HolaMundo.DatePicker
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            DateTime? date;
            date = DatePickerControl.Date;
            LabelFecha.Text = date?.ToString("D");

        }
    }
}
