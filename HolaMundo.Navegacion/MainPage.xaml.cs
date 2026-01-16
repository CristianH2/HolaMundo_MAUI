using HolaMundo.Navegacion.Pages;

namespace HolaMundo.Navegacion
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            NewPage1 newPage1 = new NewPage1("Pedro");
            Navigation.PushAsync(newPage1);
        }

        private void Button_Clicked_Pop(object sender, EventArgs e)
        {
            NewPage2 newPage2 = new NewPage2() { BindingContext = "Hugo" };
            Navigation.PushModalAsync(newPage2);

        }
    }
}
