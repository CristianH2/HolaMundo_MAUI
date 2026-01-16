namespace HolaMundo.Navegacion.Pages;

public partial class NewPage2 : ContentPage
{
	public NewPage2()
	{
		InitializeComponent();
	}

    // Carga los datos cuando la página aparece
    protected override void OnAppearing()
	{ 
		base.OnAppearing(); 
		string nombre = BindingContext as string;
		if (!string.IsNullOrEmpty(nombre))
		{
			LabelNombre.Text = $"Hola, {nombre}!";
        }
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
		Navigation.PopModalAsync();
    }
}